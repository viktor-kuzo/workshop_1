# Employee API client caches the employee list

2026-10-27 · dev-b

`EmployeeApiClient.GetAllAsync` returns the whole employee list. With the `EmployeeDataCache` feature flag on, it caches it in `IMemoryCache`:

- key `employee-api:all`, lifetime `EmployeeApi:CacheExpirationMinutes` (default 60), refreshed in the background by `EmployeeCacheRefresher` at half that interval;
- a second copy under `employee-api:all:stale`, kept **12 hours**. If a fetch fails and the stale copy exists, it is served with a warning in the log. With no copy at all, the exception goes to the caller of `GetAllAsync`;
- a static semaphore stops concurrent refreshes; `GetByIdAsync` reads from the same list, and returns `null` (with a warning) instead of throwing when the list can't be loaded.
- With the flag off there is no cache: the list is fetched once per request (per client instance) and reused within it. The flag is `true` in `appsettings.json` (Production inherits it) and `false` in `appsettings.Development.json` and `appsettings.Test.json`.

So in production an Employee API outage shorter than 12 hours doesn't cause errors (pages may be slow: each request retries the fetch, up to the 30 s timeout) (on Development and Test any outage does); a longer one shows up as errors, or as "not found" for id lookups. Calling `GetAllAsync` several times in one request is cheap: don't pass an already fetched list through services just to save a call. `OnboardingFlowData.LoadWarningContext` catches a directory failure and shows flows without warnings.
