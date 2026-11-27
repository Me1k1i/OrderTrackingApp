import type { Order, OrderStatus } from "../types/order";

export class ApiError extends Error {
  constructor(
    readonly status: number,
    message: string,
    readonly errors: Record<string, string[]> = {},
  ) {
    super(message);
  }
}

async function request(path: string, init?: RequestInit): Promise<Response> {
  const response = await fetch("/api/orders" + path, init);
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    throw new ApiError(
      response.status,
      response.status === 400
        ? "Проверьте введённые данные"
        : (problem?.title ?? "Не удалось выполнить запрос"),
      problem?.errors,
    );
  }
  return response;
}

const jsonRequest = (method: string, data: unknown) => ({
  method,
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(data),
});
async function requestJson<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await request(path, options);
  return response.json();
}
export const deleteOrder = async (id: string) => {
  await request("/" + id, { method: "DELETE" });
};
export const listOrders = (signal: AbortSignal) => requestJson<Order[]>("", { signal });
export const getOrder = (id: string, signal?: AbortSignal) =>
  requestJson<Order>("/" + id, { signal });
export const createOrder = (orderNumber: string, description: string) =>
  requestJson<Order>("", jsonRequest("POST", { orderNumber, description }));
export const changeStatus = (id: string, status: OrderStatus) =>
  requestJson<Order>("/" + id + "/status", jsonRequest("PATCH", { status }));
