# Examiner's Answer Key & Rubric

---

## Defect Table

### Backend Defects (B1–B8)

| ID | File | Visibility | Symptom | Correct Fix | Maps to |
|----|------|------------|---------|-------------|---------|
| **B1** | `Program.cs` | **Visible** — blocks all requests | No `AddCors` or `UseCors` at all. Every fetch from the frontend fails with an opaque network error (CORS). | Add `builder.Services.AddCors(...)` and `app.UseCors(...)` **before** `app.MapTicketEndpoints()`. | Part A |
| **B2** | `Program.cs` | **Visible** (trap) | A commented-out `// app.UseCors("web")` sits *after* endpoint mapping. Uncommenting it alone still fails because (a) the policy is never registered and (b) middleware order is wrong — `UseCors` must precede endpoint mapping. | Register the policy first, then call `app.UseCors()` before `app.MapTicketEndpoints()`. | Part A |
| **B3** | `Program.cs` | **Visible** after B1 fixed | Enums serialise as integers (0, 1, 2…). The frontend types expect strings (`'New'`, `'Open'`…). Status and priority values are integers in every API response, causing type mismatches and broken rendering. | Add `builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()))` in `Program.cs`. No migration needed. | Part A / Part D q4 |
| **B4** | `Endpoints/TicketEndpoints.cs` | **Working** (design smell) | `PUT /status` returns the full `Ticket` entity including `Notes` (200 OK with body) instead of 204 No Content. Exposes internal entity structure, over-fetches. | Return `Results.NoContent()` after saving; the client should infer success. | Part D q4 |
| **B5** | `Endpoints/TicketEndpoints.cs` | **Silent** — only visible in SQL logs | The list endpoint materialises all tickets with `ToListAsync()`, then issues a separate `CountAsync` per ticket to fetch `noteCount`. With 24 tickets that is 25 queries. SQL logging (`LogTo`) shows this. | Replace with a single projected query: `db.Tickets.Select(t => new TicketListDto(..., NoteCount = t.Notes.Count))` — EF Core translates `t.Notes.Count` to a correlated subquery. | Part C / Part D q5 |
| **B6** | `Endpoints/TicketEndpoints.cs` | **Silent** — works but scales terribly | `status` and `assignee` filters are applied *after* `ToListAsync()` on an `IEnumerable<Ticket>`, so they run in C# memory. Every request loads all 24 (or N) rows regardless of filter. | Move the `Where` clauses before materialisation so they translate to SQL: `db.Tickets.Where(t => ...).Select(...)`. | Part D q5 / Part A (strong candidates notice in Part A) |
| **B7** | `Endpoints/TicketEndpoints.cs` | **Silent** — no visible impact | No `AsNoTracking()` on any read-only query. EF Core tracks all returned entities unnecessarily, wasting memory and change-tracker overhead. | Add `.AsNoTracking()` on all GET queries that don't need change tracking. | Part D q4/q5 (unprompted mention = bonus) |
| **B8** | `Data/AppDbContext.cs` | **Silent** (compounded with B3) | Enums are stored as integers in the database (no `HasConversion<string>()`). Combined with B3, the full chain is: DB int → int JSON → TS string type mismatch. The fix at the serialiser layer (B3 fix) is cheaper; the EF fix would change the schema and require a new migration. | Either: add `JsonStringEnumConverter` (B3 fix, no migration) or add `.HasConversion<string>()` in `OnModelCreating` and generate a new migration (schema change). The rubric rewards articulating the trade-off, not just picking one. | Part D q4 |

---

### Frontend Defects (F1–F13)

| ID | File | Visibility | Symptom | Correct Fix | Maps to |
|----|------|------------|---------|-------------|---------|
| **F1** | `api/tickets.ts` | Silent after B1/B3 fixed | `list()` and `get()` do not check `res.ok`. A 404 or 500 resolves silently; `res.json()` then throws an opaque `SyntaxError` (parsing the error body as JSON fails). | Wrap each response: `if (!res.ok) throw new Error(res.statusText)` before calling `.json()`. | Part A |
| **F2** | `stores/tickets.ts` | **Visible** after any network error | `load()` sets `loading.value = true` at the top and `loading.value = false` at the bottom, but has no `try/finally`. Any thrown error leaves `loading` stuck at `true` and the spinner never disappears. | Wrap the body in `try { ... } finally { loading.value = false }`. | Part A |
| **F3** | `stores/tickets.ts` | **Visible** — filters do nothing | `const filtered = computed(() => tickets.value)` — a stub that ignores all filter state. The `// TODO` comment identifies it. | Implement: filter `tickets.value` by `statusFilter`, `assigneeFilter`, and case-insensitive `search` across subject and requester, all chained with AND logic. | Part B |
| **F4** | `components/TicketFilters.vue` | **Visible** — filters reset on navigation | `statusFilter`, `assigneeFilter` (and conceptually `search`) live as component-local `ref`s inside `TicketFilters`. Navigating to a ticket detail view destroys the component, losing filter state. | Lift filter state into the Pinia store (`useTicketStore`) so it survives the component lifecycle. The `filtered` computed can then read directly from the store. | Part B |
| **F5** | `stores/tickets.ts` | **Visible** — update feels slow | `updateStatus()` awaits the API call, then calls `load()` to refetch the whole list. The row only updates after two round trips. REQUIREMENTS says the change must appear **immediately**. | Implement optimistic update: snapshot the old status, update `tickets.value` in place immediately, call the API, and on failure restore the snapshot and set `error`. | Part B |
| **F6** | `stores/tickets.ts` | **Visible** — business rules absent | No guard prevents `New → Resolved` and no guard blocks changes on `Closed` tickets. | In the store's `updateStatus` action (correct layer — rules belong in the store, not the component): `if (current === 'Closed') return`; `if (current === 'New' && status === 'Resolved') throw new Error('...')`. The endpoint should mirror this as a secondary guard. | Part B / Part D q6 |
| **F7** | `stores/tickets.ts` | **Visible** — queue order wrong | The store returns tickets in API order (oldest to newest from the DB insert order). REQUIREMENTS specifies **newest first**. | After loading, sort: `tickets.value = data.slice().sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())`. | Part B |
| **F8** | `views/TicketListView.vue` | **Visible** — list never reacts | `const { tickets, loading, filtered } = store` destructures refs from a Pinia setup store **without** `storeToRefs`. The destructured values are plain scalars at destruction time; they lose reactivity. The list renders once with the initial value and never updates. **This is the single most important planted bug.** | Replace with `const { tickets, loading, filtered } = storeToRefs(store)` (import `storeToRefs` from `pinia`). | Part A |
| **F9** | `views/TicketListView.vue` | **Visible** — Vue error | `v-if` and `v-for` on the same element: `<TicketRow v-for="t in filtered" v-if="t.status !== 'Closed'" ...>`. In Vue 3, `v-if` takes priority and evaluates before `v-for`, so `t` is undefined inside `v-if`. Vue throws an error. | Move the `v-if` into a `<template v-for>` wrapper with the `v-if` on the inner element, or filter upstream in the `filtered` computed. | Part A |
| **F10** | `components/TicketFilters.vue` | Silent (key warning only) | `:key="index"` on the assignee `<option>` list. When the list reorders (unlikely here, but the principle is wrong), Vue will misattach component state. | Use `:key="a"` (the assignee string) — stable, unique keys. | Part A (console warning visible) |
| **F11** | `views/TicketListView.vue` | **Visible** — poor UX | The `error` ref exists in the store but is never rendered. An empty queue and a loading failure look identical to the user. | Add `<p v-if="error" class="error">{{ error }}</p>` and an empty-state message `<p v-else-if="!loading && filtered.length === 0">No tickets match your filters.</p>`. | Part B |
| **F12** | `views/TicketDetailView.vue` | **Visible** when navigating prev/next | Data is fetched only in `onMounted`. When the route changes from `/tickets/1` to `/tickets/2` using the next/prev buttons, the component is reused and `onMounted` does not re-fire. The detail still shows ticket 1's data. | Add a `watch(() => route.params.id, (id) => { loadTicket(Number(id)) }, { immediate: true })` and remove or keep `onMounted` consistent. | Part B |
| **F13** | `components/TicketFilters.vue` | **Visible** — Vue warning in console | `v-model="props.search"` directly mutates a prop, which Vue prohibits. Vue logs a warning; the value does not persist correctly. | Declare a local `const searchQuery = ref(props.search ?? '')`, use `v-model="searchQuery"`, and emit the updated value to the parent. | Part A |

---

## Rubric (100 points)

### Part A — Found the Defects (25 pts)

3 points per real defect clearly identified AND fixed. Full marks at 8 or more.

| Defect | Points |
|--------|--------|
| B1 CORS not configured | 3 |
| B2 UseCors ordering trap (secondary) | 3 |
| B3 Enum serialisation | 3 |
| F8 Destructure without storeToRefs | 3 + **4 bonus** if named as "reactivity-severing destructure" unprompted |
| F9 v-if/v-for same element | 3 |
| F1 No res.ok check | 3 |
| F2 No try/finally in load() | 3 |
| F13 v-model on prop | 3 |
| F10 :key="index" | 1 (console-only, partial) |

Cap at 25 (exclusive of bonus). Bonus 4 points for F8 named precisely without Googling.

---

### Part B — Filtering & Optimistic Update (25 pts)

| Item | Points |
|------|--------|
| Filter state lifted into Pinia store (F4) | 8 |
| All three filters combine correctly with AND; search is case-insensitive (F3, F7 sort) | 5 |
| Optimistic update with rollback on failure (F5) | 7 |
| Business rules in the right layer — store action, not component only (F6) | 5 |

---

### Part C — New Feature End to End (25 pts)

| Item | Points |
|------|--------|
| `GET /api/tickets/stats` aggregates in SQL (GROUP BY, not ToListAsync) | 8 |
| Stats endpoint returns typed DTO, not anonymous object | 5 |
| Pinia store wired to fetch and expose stats | 5 |
| Stats view renders all required numbers | 4 |
| `POST /api/tickets/{id}/notes` persists a real row and returns it | 3 |
| Detail view appends note without full reload | bonus (covered above in detail view fix) |

---

### Part D — Reasoning (25 pts)

| Question | Points | What to look for |
|----------|--------|-----------------|
| Q1 — API call placement | 4 | Mentions separation of concerns; store vs component; what changes if data is shared |
| Q2 — Store vs local state rule + `ui.ts` | 7 | Clear rule articulated (shared/persisted = store, ephemeral = local); **calls out `ui.ts` as pointless global state** |
| Q3 — First test for tickets store | 4 | Uses `setActivePinia(createPinia())`, mocks `api.list`, asserts `filtered` reactivity |
| Q4 — API design critique | 4 | Mentions at minimum: 204 vs 200 (B4), string enums (B3), missing `Retry-After` analogy |
| Q5 — Reads the SQL log | 6 | **Names B5 (N+1) and B6 (in-memory filter) from the log output**; knows the IQueryable/IEnumerable distinction |
| Q6 — Rule placement defence | 4 | Store is the right answer (single source of truth, testable, enforced regardless of which component triggers it); endpoint as secondary guard is also valid if reasoned |

---

## EF Core Sub-Score (out of 30)

Track this separately across all parts:

| Item | Max pts | Source |
|------|---------|--------|
| Spots B5 N+1 in log | 6 | D q5 |
| Spots B6 in-memory filter | 6 | D q5 / Part A strong |
| Mentions B7 AsNoTracking unprompted | 3 | D q4 |
| Articulates B3/B8 trade-off (serialiser vs HasConversion) | 5 | Part A / D q4 |
| Part C stats aggregated in SQL | 8 | Part C |
| Adds migration for HasConversion if chosen | 2 | Part C |

**Interpretation:** Sub-score < 15 with strong Vue scores means the candidate is weak on the backend half and may underestimate it. Drill: EF Core LINQ translation, IQueryable vs IEnumerable, change tracking.

---

## Timing Benchmarks

| Milestone | Strong | Acceptable | Flag |
|-----------|--------|------------|------|
| CORS + enum + F8 found and fixed | < 20 min | < 30 min | > 40 min: orientation is the bottleneck |
| Part A complete | < 25 min | < 35 min | > 40 min: slow code-reading speed |
| Part B complete | < 85 min total | < 100 min total | Missed optimistic update or business rules |
| Part C complete | < 160 min total | < 175 min total | No SQL aggregation = major EF gap |

---

## Self-Scoring Instructions

After the 3 hours, open this file:

1. Work through the defect table. For each defect you fixed: did you name **why** it was wrong, or just make it work?
2. Score Part A: count unique defects found + fixed (max 25 + 4 bonus).
3. Score Part B: check your store against the rubric items.
4. Score Part C: does the stats query use `GroupBy` / `Select` before materialisation?
5. Score Part D: re-read your `NOTES.md` against each question.
6. Calculate EF Core sub-score independently.

Be honest. The point is to find the gap, not to pass.

---

## What Low Scores Reveal

| Low score in | Study this |
|-------------|-----------|
| Missed F8 (storeToRefs) | Re-read the Pinia docs on setup stores and destructuring. This is the most common Vue state interview question. |
| Missed B1/B2 CORS trap | Learn CORS middleware ordering in ASP.NET Core; understand why order matters in the pipeline. |
| Missed B5/B6 in SQL log | Study EF Core LINQ translation: `IQueryable` vs `IEnumerable`, when `.Where()` translates to SQL vs runs in memory. Practice reading `LogTo` output. |
| Part C stats in memory | Practice EF Core `GroupBy`, `Select` projections, and `Average` — the four aggregation operators that translate to SQL. |
| Part D Q2 — no critique of `ui.ts` | Practice articulating the rule: state belongs in a store when it must outlive a single component OR be shared. `selectedTicketId` failing the first test is the tell. |
| Part D Q6 — "component only" | Study layering: business rules in the store (or server) survive component refactors. Component-only enforcement breaks when the action is triggered from multiple places. |
