import type { statusLabels } from "../constants/orderStatus";

export type OrderStatus = keyof typeof statusLabels;
export interface Order {
  id: number;
  orderNumber: string;
  description: string;
  status: OrderStatus;
  createdAt: string;
  updatedAt: string;
}
