import type { Order } from "../types/order";

export const formatDate = (value: string) =>
  new Date(value).toLocaleString("ru-RU", {
    dateStyle: "short",
    timeStyle: "short",
  });
function timestampKey(timestamp: string) {
  const [seconds, fraction = ""] = timestamp.slice(0, -1).split(".");
  return seconds + fraction.padEnd(7, "0");
}

export function newestOrder(current: Order | null, incoming: Order) {
  return !current || timestampKey(incoming.updatedAt) >= timestampKey(current.updatedAt)
    ? incoming
    : current;
}
