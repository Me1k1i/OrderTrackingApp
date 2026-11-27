import { create } from "zustand";
import { persist } from "zustand/middleware";

export const useTrackedOrders = create<{
  ids: number[];
  toggle: (id: number) => void;
}>()(
  persist(
    (set) => ({
      ids: [],
      toggle: (id) =>
        set(({ ids }) => ({
          ids: ids.includes(id) ? ids.filter((orderId) => orderId !== id) : [...ids, id],
        })),
    }),
    { name: "ordertracking-favorites" },
  ),
);
