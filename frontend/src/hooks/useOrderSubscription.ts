import { useCallback, useEffect, useState } from "react";
import { getOrder } from "../api/orders";
import type { Order } from "../types/order";
import { newestOrder } from "../utils/orders";
import { errorText } from "../utils/errorText";

export function useOrderSubscription(orderId: string) {
  const [order, setOrder] = useState<Order | null>(null);
  const [error, setError] = useState("");
  const [offline, setOffline] = useState(false);

  const applyOrder = useCallback((incoming: Order) => {
    setOrder((current) => newestOrder(current, incoming));
  }, []);
  const refreshOrder = useCallback(
    async (signal?: AbortSignal) => {
      try {
        const latest = await getOrder(orderId, signal);
        applyOrder(latest);
        setError("");
      } catch (requestError) {
        if (!signal?.aborted) {
          setError(errorText(requestError));
        }
      }
    },
    [applyOrder, orderId],
  );

  useEffect(() => {
    const controller = new AbortController();
    const events = new EventSource("/api/orders/" + orderId + "/events");
    const refresh = () => {
      void refreshOrder(controller.signal);
    };
    refresh();
    events.onopen = () => {
      setOffline(false);
      refresh();
    };
    events.onerror = () => setOffline(true);
    events.onmessage = refresh;
    window.addEventListener("online", refresh);
    return () => {
      window.removeEventListener("online", refresh);
      controller.abort();
      events.close();
    };
  }, [orderId, refreshOrder]);

  return { order, error, offline, applyOrder, refreshOrder };
}
