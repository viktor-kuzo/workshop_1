# The English app sends no email

2026-10-28 · edited 2026-12-10 · decided in IPR-4091

`leo-english-blazor` has no email code at all. It reports events to LeoHR (`POST api/integrations/events`), and LeoHR sends every English email from a template HR can edit:

- level changed → `EnglishLevelChanged` → template `english_level_changed` (requires `currentLevel`);
- student added to a group → `EnglishGroupAssigned` → template `english_group_assigned` (requires `groupName`, `schedule`, `sessionsPerWeek`).

Details:

- The English app calls LeoHR after its own save, once, with no retry. If LeoHR is down, that email is lost. (This is the English app's behaviour; it isn't in this repo.)
- It sends plain text; LeoHR HTML-escapes it and builds all the HTML. Empty optional values are left out, a cleared level is sent as `"-"`, `teacherId` is optional (no teacher → "TBD").
- A new English email means a new LeoHR event type and template, not code in the English app.
- Release order: LeoHR first, then the English app, or group events fail with 400.
- If a student says the email never came, search the LeoHR log for the send. A failed one looks like `Failed to send email to <recipient> (+1 in CC) with subject Your English level has changed`. The recipient is a real address (`SmtpHttpClient` logs it, a known exception to the no-emails-in-logs rule 12 in `CLAUDE.md`), so keep log excerpts out of tickets and chats.
