# Managers are found by Employee API id, not by name

2026-11-05 · dev-c · IPR-4126

The Employee API returns `managerId` and `hrManagerId`. It matches the manager's name to an employee itself, and leaves the id empty when the name is ambiguous (a namesake). LeoHR works with ids only and has no "exactly one match" check of its own:

- `ManagerId` / `HrManagerId` go `EmployeeJson` → `ApiEmployee` → `EmployeeRef`.
- `EmailService` resolves the HR manager and the project manager with `IEmployeeLookup.GetByIdAsync` (through `FindActive`). **`GetByIdAsync` returns active people only.** No id, or a manager who has left → that role is dropped with a warning (`Email {TemplateId} for employee {EmployeeId} is sent without {Role}: no active person found`).
- If no To recipient is left, nothing is sent and the call fails with a `BusinessRuleError` (400).
- Callers that need leavers too (history screens and the leaver cleanup) use `GetNamesByIdsAsync` or `GetActiveFlagsByIdAsync`, which don't filter on `Active`.
- The name lookups `GetEmailsByFullNamesAsync`, `GetActiveByFullNameAsync` and `FindSingleEmailByName` are removed. Names are kept only for display, filters and the promotion's `HrManager` snapshot.

Why: with name matching, a namesake made emails go out without the manager or to the wrong person. Ids remove that.

Known gap: a renamed manager is still missed, because the HR spreadsheet keeps the old name and the Employee API can't match it to an id. Accepted for now.
