export const statusLabels = {
  Created: "Создан",
  Shipped: "Отправлен",
  Delivered: "Доставлен",
  Cancelled: "Отменён",
};
export type OrderStatus = keyof typeof statusLabels;
export interface Order {
  id: number;
  orderNumber: string;
  description: string;
  status: OrderStatus;
  createdAt: string;
  updatedAt: string;
}
export const formatDate = (value: string) =>
  new Date(value).toLocaleString("ru-RU", {
    dateStyle: "short",
    timeStyle: "short",
  });
export function version(timestamp: string) {
  const [seconds, fraction = ""] = timestamp.slice(0, -1).split(".");
  return seconds + fraction.padEnd(7, "0");
}
