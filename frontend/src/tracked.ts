import { create } from "zustand";
import { persist } from "zustand/middleware";

export const useTracked = create<{
  ids: number[];
  toggle: (id: number) => void;
}>()(
  persist(
    (set) => ({
      ids: [],
      toggle: (id) =>
        set(({ ids }) => ({
          ids: ids.includes(id)
            ? ids.filter((value) => value !== id)
            : [...ids, id],
        })),
    }),
    { name: "ordertracking-favorites" },
  ),
);
