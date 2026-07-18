# Service Desk Console — Product Requirements

> **Note:** The existing implementation is partial and known to contain defects.

---

## Purpose

Support agents use this console to triage inbound tickets. The team processes high volumes during business hours — speed and responsiveness matter far more than visual polish. Agents need to see the full queue at a glance, act on tickets without unnecessary round trips, and navigate to individual tickets for context.

---

## The Queue View

The default view shows all tickets, **newest first**. Agents need to narrow the list quickly, so the queue supports three filters that work together (AND logic):

- **Status filter** — select one status to see only tickets in that state.
- **Assignee filter** — select an agent name to see only their tickets.
- **Free-text search** — matches against the ticket subject and the requester name. Case-insensitive.

These filters must **survive navigation**. If an agent opens a ticket to read the detail and then presses back, the queue should still show the same filtered result they left. Reloading the filter from scratch on every return is not acceptable.

---

## Status Changes

Agents change a ticket's status directly from the queue row — they should not need to open the detail view just to move a ticket from Open to Pending. The status selector is inline.

The UI must reflect the change **immediately**, before the server confirms it. Agents work fast and will not wait for a network round trip on every row. If the server rejects the change (for any reason — validation error, network failure), the row must **revert** to the previous status and display a brief error message.

### Business Rules

- A ticket **cannot move from `New` directly to `Resolved`**. It must pass through `Open` first. Attempting this transition should be rejected with a clear message.
- A ticket that is `Closed` **cannot change status at all**. The selector should be disabled or the change should be silently rejected without error.

---

## Ticket Detail View

Navigating to a ticket shows the full record: subject, requester, assignee, status, priority, created date, and a chronological list of notes left by agents.

Agents can add a new note from the detail view. The note is submitted with the agent's name and free-text body. After saving, the note appears in the list immediately — without reloading the entire page.

---

## Stats View

A separate `/stats` route shows queue health at a glance. Required aggregates:

- Count of tickets in each status.
- Count of tickets in each priority.
- Number of unassigned tickets (no assignee).
- Average age in days of all **unresolved** tickets (i.e. everything that is not `Resolved` or `Closed`).

These numbers must be computed on the server, not in the browser — the client should receive aggregate values, not a list of tickets to count itself.

---

## API Contract

- All responses are JSON with **camelCase** property names.
- Enum values (status, priority) are serialised as **strings**, not integers.
- Dates are ISO 8601 strings.

---

## Non-Goals

This version has no authentication, no pagination, and no real-time updates. Do not design for them.
