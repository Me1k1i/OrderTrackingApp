import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import {
  BrowserRouter,
  Link,
  NavLink,
  Route,
  Routes,
  useParams,
} from "react-router";
import { OrderList } from "./OrderList";
import { OrderDetails } from "./OrderDetails";
import { NewOrder } from "./NewOrder";
import "./styles.css";

function DetailsRoute() {
  const { id = "" } = useParams();
  return <OrderDetails key={id} id={id} />;
}
createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <BrowserRouter>
      <header>
        <Link to="/">OrderTracking</Link>
      </header>
      <div className="workspace">
        <nav aria-label="Заказы">
          <NavLink end to="/">
            Все заказы
          </NavLink>
          <NavLink to="/tracked">Отслеживаемые</NavLink>
        </nav>
        <main>
          <Routes>
            <Route index element={<OrderList />} />
            <Route path="tracked" element={<OrderList tracked />} />
            <Route path="new" element={<NewOrder />} />
            <Route path="orders/:id" element={<DetailsRoute />} />
            <Route
              path="*"
              element={
                <section className="panel">
                  <h1>Страница не найдена</h1>
                  <Link to="/">Все заказы</Link>
                </section>
              }
            />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  </StrictMode>,
);
