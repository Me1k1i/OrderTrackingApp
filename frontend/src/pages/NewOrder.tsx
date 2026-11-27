import { useState, type FormEvent } from "react";
import { Link, useNavigate } from "react-router";
import { createOrder } from "../api/orders";
import { errorText } from "../utils/errorText";

export function NewOrder() {
  const navigate = useNavigate();
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      const order = await createOrder(
        String(data.get("number")).trim(),
        String(data.get("description")).trim(),
      );
      navigate("/orders/" + order.id);
    } catch (requestError) {
      setError(errorText(requestError));
      setBusy(false);
    }
  }
  return (
    <section className="panel">
      <Link className="back" to="/">
        ← Все заказы
      </Link>
      <h1>Новый заказ</h1>
      <form onSubmit={submit}>
        <label>
          Номер заказа
          <input name="number" maxLength={80} required />
        </label>
        <label>
          Описание
          <textarea name="description" rows={5} maxLength={2000} required />
        </label>
        {error && <p role="alert">{error}</p>}
        <button className="primary" disabled={busy}>
          {busy ? "Создание…" : "Создать заказ"}
        </button>
      </form>
    </section>
  );
}
