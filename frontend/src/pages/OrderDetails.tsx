import { useRef, useState } from "react";
import { Link, useNavigate } from "react-router";
import { changeStatus, deleteOrder } from "../api/orders";
import { StatusBadge } from "../components/StatusBadge";
import { statusLabels } from "../constants/orderStatus";
import { useOrderSubscription } from "../hooks/useOrderSubscription";
import { useTrackedOrders } from "../store/trackedOrders";
import type { OrderStatus } from "../types/order";
import { errorText } from "../utils/errorText";
import { formatDate } from "../utils/orders";

export function OrderDetails({ id }: { id: string }) {
  const { order, deleted, error, offline, applyOrder, refreshOrder } = useOrderSubscription(id);
  const [busy, setBusy] = useState(false);
  const [saveError, setSaveError] = useState("");
  const navigate = useNavigate();
  const deleteDialog = useRef<HTMLDialogElement>(null);
  async function confirmDeletion() {
    setBusy(true);
    setSaveError("");
    deleteDialog.current?.close();
    try {
      await deleteOrder(id);
      useTrackedOrders.getState().remove(Number(id));
      navigate("/", { replace: true });
    } catch (requestError) {
      setSaveError(errorText(requestError));
      await refreshOrder();
    } finally {
      setBusy(false);
    }
  }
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
      {deleted && <p role="status">Заказ удалён</p>}
      {saveError && <p role="alert">{saveError}</p>}
      {!deleted && error && <p role="alert">{error}</p>}
      {!deleted &&
        (!order ? (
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
            <button
              className="secondary delete-action"
              disabled={busy}
              onClick={() => deleteDialog.current?.showModal()}
            >
              Удалить заказ
            </button>
            <dialog
              ref={deleteDialog}
              aria-labelledby="delete-title"
              aria-describedby="delete-warning"
            >
              <h2 id="delete-title">Удалить заказ {order.orderNumber}?</h2>
              <p id="delete-warning">Это действие нельзя отменить.</p>
              <div className="dialog-actions">
                <button
                  className="secondary"
                  autoFocus
                  onClick={() => deleteDialog.current?.close()}
                >
                  Отмена
                </button>
                <button className="primary danger" disabled={busy} onClick={confirmDeletion}>
                  Удалить
                </button>
              </div>
            </dialog>
          </>
        ))}
    </section>
  );
}
