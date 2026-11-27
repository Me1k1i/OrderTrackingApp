import { statusLabels } from "../constants/orderStatus";
import type { OrderStatus } from "../types/order";

export function StatusBadge({
  status,
  announce = false,
}: {
  status: OrderStatus;
  announce?: boolean;
}) {
  return (
    <span className={"badge " + status} aria-live={announce ? "polite" : undefined}>
      {statusLabels[status]}
    </span>
  );
}
