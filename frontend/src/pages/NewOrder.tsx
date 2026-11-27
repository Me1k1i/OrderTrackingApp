import { useForm } from "react-hook-form";
import { Link, useNavigate } from "react-router";
import { ApiError, createOrder } from "../api/orders";
import { errorText } from "../utils/errorText";

type OrderFields = { orderNumber: string; description: string };
const trimField = (value: string) => value.replace(/^\p{White_Space}+|\p{White_Space}+$/gu, "");

export function NewOrder() {
  const navigate = useNavigate();
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<OrderFields>();

  async function submit(values: OrderFields) {
    try {
      const order = await createOrder(values.orderNumber, values.description);
      navigate("/orders/" + order.id);
    } catch (error) {
      if (error instanceof ApiError) {
        if (error.status === 409) {
          setError("orderNumber", { message: error.message }, { shouldFocus: true });
          return;
        }
        let hasFieldErrors = false;
        for (const [key, messages] of Object.entries(error.errors)) {
          const field = key.toLowerCase();
          if (field === "ordernumber" || field === "description") {
            setError(
              field === "ordernumber" ? "orderNumber" : "description",
              { message: messages[0] },
              { shouldFocus: !hasFieldErrors },
            );
            hasFieldErrors = true;
          }
        }
        if (hasFieldErrors) return;
      }
      setError("root.server", { message: errorText(error) });
    }
  }

  return (
    <section className="panel">
      <Link className="back" to="/">
        ← Все заказы
      </Link>
      <h1>Новый заказ</h1>
      <form noValidate onSubmit={handleSubmit(submit)}>
        <label>
          Номер заказа
          <input
            required
            aria-invalid={!!errors.orderNumber}
            aria-describedby={errors.orderNumber ? "number-error" : undefined}
            {...register("orderNumber", {
              setValueAs: trimField,
              required: "Введите номер заказа.",
              maxLength: { value: 80, message: "Не более 80 символов." },
              pattern: {
                value: /^[A-Za-zА-Яа-яЁё0-9_-]+$/,
                message: "Используйте русские или латинские буквы, цифры, дефис или подчёркивание.",
              },
            })}
          />
        </label>
        {errors.orderNumber && (
          <span role="alert" id="number-error">
            {errors.orderNumber.message}
          </span>
        )}
        <label>
          Описание
          <textarea
            rows={5}
            required
            aria-invalid={!!errors.description}
            aria-describedby={errors.description ? "description-error" : undefined}
            {...register("description", {
              setValueAs: trimField,
              required: "Введите описание.",
              maxLength: { value: 2000, message: "Не более 2000 символов." },
            })}
          />
        </label>
        {errors.description && (
          <span role="alert" id="description-error">
            {errors.description.message}
          </span>
        )}
        {errors.root?.server && <p role="alert">{errors.root.server.message}</p>}
        <button className="primary" disabled={isSubmitting}>
          {isSubmitting ? "Создание…" : "Создать заказ"}
        </button>
      </form>
    </section>
  );
}
