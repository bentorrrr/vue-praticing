# Exam Tasks

> **If you run out of time, a working subset with clean reasoning beats a broken whole. Commit at the end of each Part.**

Total time: **3 hours.** Phone in another room. Timer visible.

Allowed references: Vue docs, MDN. No Stack Overflow, no ChatGPT.

Talk out loud as you work — or type your reasoning into `NOTES.md` as you go. The debrief scores your explanation as much as your diff.

---

## Part A — Orientation & Triage (30 min)

Get the app running. It does not currently work.

Find and fix every defect that prevents the queue view from **correctly displaying and filtering tickets**. This includes issues in the API, the data contract, and the frontend.

Keep a short list in `NOTES.md` of what you found and why it was wrong — you will be asked to walk through it in the debrief.

---

## Part B — Finish the Queue (60 min)

Complete the half-built features so the queue matches `REQUIREMENTS.md`:

1. **Filtering** — status, assignee, and free-text search must all work together. Filters must survive navigating to a ticket and back.
2. **Status changes** — the change must appear immediately in the row. If the server rejects it, the row must revert and show an error.
3. **Business rules** — enforce the `New → Resolved` restriction and the `Closed` immutability rule. Put the guard in the right layer and be ready to justify the choice.

---

## Part C — Ship a New Feature (60 min)

Implement two features end-to-end:

### Stats endpoint & view

Add `GET /api/tickets/stats` to the API. It must return:
- Count per status
- Count per priority
- Number of unassigned tickets
- Average age in days of all unresolved tickets

**The aggregation must happen in the database** — no `ToListAsync()` followed by LINQ-to-objects.

Wire up the `/stats` route in the frontend and render the numbers.

### Add note

Add `POST /api/tickets/{id}/notes` to the API. Body: `{ "author": "string", "body": "string" }`. Returns the created note.

In the detail view, add a form to submit a new note. After saving, the note must appear in the list without a full page reload.

---

## Part D — Discussion (30 min)

Do not write code. Open `NOTES.md` and write short answers to the following:

1. Why did you put the API calls where you put them? What would change if you needed the same data in three different views?
2. Which state belongs in Pinia and which stayed local to a component? What was your rule? Look at `stores/ui.ts` — does that store earn its place?
3. How would you test the tickets store? Write the first test you would reach for.
4. What would you change about the existing API design if you owned it?
5. Look at the SQL the list endpoint logs to the console. Is it what you'd expect? What would you change and why?
6. Where should the `New → Resolved` business rule live — the store, the endpoint, or both? Defend it.
7. What did you leave undone, and what would you do next if you had another hour?
