import { useState } from "react";
import { Link } from "react-router";
import { changeStatus } from "../api/orders";
import { StatusBadge } from "../components/StatusBadge";
import { statusLabels } from "../constants/orderStatus";
import { useOrderSubscription } from "../hooks/useOrderSubscription";
import { useTrackedOrders } from "../store/trackedOrders";
import type { OrderStatus } from "../types/order";
import { errorText } from "../utils/errorText";
import { formatDate } from "../utils/orders";

export function OrderDetails({ id }: { id: string }) {
  const { order, error, offline, applyOrder, refreshOrder } = useOrderSubscription(id);
  const [busy, setBusy] = useState(false);
  const [saveError, setSaveError] = useState("");
  const tracked = useTrackedOrders((state) => state.ids.includes(Number(id)));
  const toggle = useTrackedOrders((state) => state.toggle);
  async function update(status: OrderStatus) {
    setBusy(true);
    setSaveError("");
    try {
      const updated = await changeStatus(id, status);
      applyOrder(updated);
    } catch (requestError) {
      setSaveError(errorText(requestError));
      await refreshOrder();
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
            <button className="secondary" aria-pressed={tracked} onClick={() => toggle(order.id)}>
              {tracked ? "Прекратить отслеживание" : "Отслеживать заказ"}
            </button>
          </div>
          <StatusBadge status={order.status} announce />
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
              onChange={(event) => void update(event.target.value as OrderStatus)}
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
