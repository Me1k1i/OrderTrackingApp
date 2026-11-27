import { useEffect, useState } from "react";
import { Link } from "react-router";
import { errorText, listOrders } from "./api";
import { formatDate, statusLabels, type Order } from "./orders";
import { useTracked } from "./tracked";

export function OrderList({ tracked = false }: { tracked?: boolean }) {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const ids = useTracked((s) => s.ids);
  useEffect(() => {
    const controller = new AbortController();
    listOrders(controller.signal)
      .then(setOrders)
      .catch((e) => {
        if (!controller.signal.aborted) setError(errorText(e));
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });
    return () => controller.abort();
  }, []);
  const visible = tracked ? orders.filter((o) => ids.includes(o.id)) : orders;
  return (
    <section className="panel">
      <div className="heading">
        <h1>{tracked ? "Отслеживаемые заказы" : "Все заказы"}</h1>
        <Link className="primary" to="/new">
          Создать заказ
        </Link>
      </div>
      {loading ? (
        <p role="status">Загрузка заказов…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : !visible.length ? (
        <p className="empty">
          {tracked ? "Вы пока не отслеживаете заказы" : "Заказов пока нет"}
        </p>
      ) : (
        <div
          className="table-wrap"
          tabIndex={0}
          role="region"
          aria-label="Список заказов"
        >
          <table>
            <thead>
              <tr>
                {["Номер заказа", "Описание", "Статус", "Обновлён"].map(
                  (label) => (
                    <th scope="col" key={label}>
                      {label}
                    </th>
                  ),
                )}
              </tr>
            </thead>
            <tbody>
              {visible.map((o) => (
                <tr key={o.id}>
                  <th scope="row">
                    <Link to={"/orders/" + o.id}>{o.orderNumber}</Link>
                  </th>
                  <td>{o.description}</td>
                  <td>
                    <span className={"badge " + o.status}>
                      {statusLabels[o.status]}
                    </span>
                  </td>
                  <td>{formatDate(o.updatedAt)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}
