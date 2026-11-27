import { useCallback, useEffect, useState } from "react";
import { useTrackedOrders } from "../store/trackedOrders";
import { ApiError, getOrder } from "../api/orders";
import type { Order } from "../types/order";
import { newestOrder } from "../utils/orders";
import { errorText } from "../utils/errorText";

export function useOrderSubscription(orderId: string) {
  const [order, setOrder] = useState<Order | null>(null);
  const [error, setError] = useState("");
  const [offline, setOffline] = useState(false);

  const [deleted, setDeleted] = useState(false);
  const markDeleted = useCallback(() => {
    setDeleted(true);
    useTrackedOrders.getState().remove(Number(orderId));
  }, [orderId]);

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
          if (requestError instanceof ApiError && requestError.status === 404) {
            markDeleted();
          } else {
            setError(errorText(requestError));
          }
        }
      }
    },
    [applyOrder, orderId, markDeleted],
  );

  useEffect(() => {
    if (deleted) return;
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
    events.onerror = () => {
      setOffline(true);
      if (events.readyState === EventSource.CLOSED) refresh();
    };
    events.addEventListener("OrderDeleted", markDeleted);
    events.onmessage = refresh;
    window.addEventListener("online", refresh);
    return () => {
      window.removeEventListener("online", refresh);
      controller.abort();
      events.close();
    };
  }, [deleted, markDeleted, orderId, refreshOrder]);

  return { order, deleted, error, offline, applyOrder, refreshOrder };
}
