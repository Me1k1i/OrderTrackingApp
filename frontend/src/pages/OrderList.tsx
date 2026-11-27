import { useEffect, useState } from "react";
import { Link } from "react-router";
import { listOrders } from "../api/orders";
import { errorText } from "../utils/errorText";
import { StatusBadge } from "../components/StatusBadge";
import { formatDate } from "../utils/orders";
import type { Order } from "../types/order";
import { useTrackedOrders } from "../store/trackedOrders";

export function OrderList({ tracked = false }: { tracked?: boolean }) {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const trackedIds = useTrackedOrders((state) => state.ids);
  useEffect(() => {
    const controller = new AbortController();
    listOrders(controller.signal)
      .then(setOrders)
      .catch((requestError) => {
        if (!controller.signal.aborted) setError(errorText(requestError));
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });
    return () => controller.abort();
  }, []);
  const visibleOrders = tracked ? orders.filter((order) => trackedIds.includes(order.id)) : orders;

  function renderOrders() {
    if (loading) return <p role="status">Загрузка заказов…</p>;
    if (error) return <p role="alert">{error}</p>;
    if (!visibleOrders.length) {
      return (
        <p className="empty">{tracked ? "Вы пока не отслеживаете заказы" : "Заказов пока нет"}</p>
      );
    }
    return (
      <div className="table-wrap" tabIndex={0} role="region" aria-label="Список заказов">
        <table>
          <thead>
            <tr>
              {["Номер заказа", "Описание", "Статус", "Обновлён"].map((label) => (
                <th scope="col" key={label}>
                  {label}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {visibleOrders.map((order) => (
              <tr key={order.id}>
                <th scope="row">
                  <Link to={"/orders/" + order.id}>{order.orderNumber}</Link>
                </th>
                <td>{order.description}</td>
                <td>
                  <StatusBadge status={order.status} />
                </td>
                <td>{formatDate(order.updatedAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    );
  }
  return (
    <section className="panel">
      <div className="heading">
        <h1>{tracked ? "Отслеживаемые заказы" : "Все заказы"}</h1>
        <Link className="primary" to="/new">
          Создать заказ
        </Link>
      </div>
      {renderOrders()}
    </section>
  );
}
