import type { Order, OrderStatus } from "../types/order";

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch("/api/orders" + path, init);
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    throw new Error(
      response.status === 400
        ? "Проверьте введённые данные"
        : (problem?.title ?? "Не удалось выполнить запрос"),
    );
  }
  return response.json();
}

const jsonRequest = (method: string, data: unknown) => ({
  method,
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(data),
});
export const listOrders = (signal: AbortSignal) => request<Order[]>("", { signal });
export const getOrder = (id: string, signal?: AbortSignal) => request<Order>("/" + id, { signal });
export const createOrder = (orderNumber: string, description: string) =>
  request<Order>("", jsonRequest("POST", { orderNumber, description }));
export const changeStatus = (id: string, status: OrderStatus) =>
  request<Order>("/" + id + "/status", jsonRequest("PATCH", { status }));
