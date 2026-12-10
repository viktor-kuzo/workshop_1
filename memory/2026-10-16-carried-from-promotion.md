# CarriedFromPromotionId means two different things

2026-10-16 · dev-a · re-verified 2026-12-10

`EmployeeActivityEntity.CarriedFromPromotionId` is set by two writers, and the code comments only describe the first:

- **Carry-over clone.** `PromotionActivitiesService.AddCarryOverAsync` copies surplus points onto the next promotion as a new, always `Approved` row.
- **Adopted pending activity.** `PromotionActivitiesService.AdoptOrphanedAsync` (called from `PromotionCreation`) moves an employee's `SelfReported` activity from no promotion or a finished one to the new promotion. If it came from a promotion, it sets the flag too, so it shows under "carried" on the promotion page (`PromotionMapper` maps `IsCarriedOver` from the flag).

What follows:

- Reads that filter `CarriedFromPromotionId == null` (the employee's own list in `EmployeeActivitiesService`, `EmployeeActivityData`) also hide adopted activities from the employee.
- To exclude clones, check the status: clones are never `SelfReported` or `Planned`. Don't block write paths on the flag; that blocks adopted activities by mistake. `RevertApprovalAsync` is safe: it only touches `Approved` rows, which are clones or already approved.
- If a write turns an adopted activity into an editable one, clear the flag.
- Deleting is by `PromotionId`, not by the flag: `DeleteAllForPromotionsAsync` removes every activity of a leaver's soft-deleted promotion, adopted ones included. The FK on `CarriedFromPromotionId` is `SetNull`, so it never cascades.
