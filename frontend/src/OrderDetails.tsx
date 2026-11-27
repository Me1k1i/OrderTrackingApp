import { useEffect, useState } from "react";
import { Link } from "react-router";
import { getOrder, changeStatus, errorText } from "./api";
import {
  formatDate,
  statusLabels,
  version,
  type Order,
  type OrderStatus,
} from "./orders";
import { useTracked } from "./tracked";

function newer(current: Order | null, incoming: Order) {
  return !current || version(incoming.updatedAt) >= version(current.updatedAt)
    ? incoming
    : current;
}

export function OrderDetails({ id }: { id: string }) {
  const [order, setOrder] = useState<Order | null>(null);
  const [error, setError] = useState("");
  const [offline, setOffline] = useState(false);
  const [busy, setBusy] = useState(false);
  const [saveError, setSaveError] = useState("");
  const tracked = useTracked((s) => s.ids.includes(Number(id)));
  const toggle = useTracked((s) => s.toggle);
  useEffect(() => {
    const controller = new AbortController();
    const events = new EventSource("/api/orders/" + id + "/events");
    async function refresh() {
      try {
        const latest = await getOrder(id, controller.signal);
        setOrder((current) => newer(current, latest));
        setError("");
      } catch (e) {
        if (!controller.signal.aborted) setError(errorText(e));
      }
    }
    void refresh();
    events.onopen = () => {
      setOffline(false);
      void refresh();
    };
    events.onerror = () => setOffline(true);
    events.onmessage = () => {
      void refresh();
    };
    window.addEventListener("online", refresh);
    return () => {
      window.removeEventListener("online", refresh);
      controller.abort();
      events.close();
    };
  }, [id]);
  async function update(status: OrderStatus) {
    setBusy(true);
    setSaveError("");
    try {
      const updated = await changeStatus(id, status);
      setOrder((current) => newer(current, updated));
    } catch (e) {
      setSaveError(errorText(e));
      try {
        const latest = await getOrder(id);
        setOrder((current) => newer(current, latest));
      } catch (refreshError) {
        setError(errorText(refreshError));
      }
    } finally {
      setBusy(false);
    }
  }
  return (
    <section className="panel">
      <Link className="back" to="/">
        ← Все заказы
      </Link>
      {error && <p role="alert">{error}</p>}
      {!order ? (
        !error && <p role="status">Загрузка заказа…</p>
      ) : (
        <>
          <div className="heading">
            <h1>Заказ {order.orderNumber}</h1>
            <button
              className="secondary"
              aria-pressed={tracked}
              onClick={() => toggle(order.id)}
            >
              {tracked ? "Прекратить отслеживание" : "Отслеживать заказ"}
            </button>
          </div>
          <span className={"badge " + order.status} aria-live="polite">
            {statusLabels[order.status]}
          </span>
          <dl>
            <dt>Описание</dt>
            <dd>{order.description}</dd>
            <dt>Создан</dt>
            <dd>{formatDate(order.createdAt)}</dd>
            <dt>Обновлён</dt>
            <dd>{formatDate(order.updatedAt)}</dd>
          </dl>
          <label>
            Изменить статус
            <select
              value={order.status}
              disabled={busy}
              onChange={(e) => void update(e.target.value as OrderStatus)}
            >
              {Object.entries(statusLabels).map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>
          {offline && <p role="status">Восстанавливаем соединение…</p>}
          {saveError && <p role="alert">{saveError}</p>}
        </>
      )}
    </section>
  );
}
