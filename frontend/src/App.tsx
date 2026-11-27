import { BrowserRouter, Link, Route, Routes, useParams } from "react-router";
import { Layout } from "./components/Layout";
import { OrderList } from "./pages/OrderList";
import { OrderDetails } from "./pages/OrderDetails";
import { NewOrder } from "./pages/NewOrder";

function DetailsRoute() {
  const { id = "" } = useParams();
  return <OrderDetails key={id} id={id} />;
}

export function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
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
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
