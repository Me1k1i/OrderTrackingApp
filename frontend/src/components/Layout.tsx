import { Link, NavLink, Outlet } from "react-router";

export function Layout() {
  return (
    <>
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
          <Outlet />
        </main>
      </div>
    </>
  );
}
