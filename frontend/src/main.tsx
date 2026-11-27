import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { BrowserRouter, Route, Routes } from "react-router";
import "./styles.css";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <BrowserRouter>
      <header>OrderTracking</header>
      <main>
        <Routes>
          <Route index element={<h1>Заказы</h1>} />
        </Routes>
      </main>
    </BrowserRouter>
  </StrictMode>,
);
