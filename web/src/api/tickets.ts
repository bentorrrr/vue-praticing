import type { Ticket, TicketDetail, TicketStatus } from '../types/ticket'

const BASE = 'http://localhost:5099/api/tickets'

export async function list(params?: { status?: string; assignee?: string }): Promise<Ticket[]> {
  const url = new URL(BASE)
  if (params?.status) url.searchParams.set('status', params.status)
  if (params?.assignee) url.searchParams.set('assignee', params.assignee)
  const res = await fetch(url.toString())
  return res.json()
}

export async function get(id: number): Promise<TicketDetail> {
  const res = await fetch(`${BASE}/${id}`)
  return res.json()
}

export async function updateStatus(id: number, status: TicketStatus): Promise<void> {
  const res = await fetch(`${BASE}/${id}/status`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ status }),
  })
  if (!res.ok) throw new Error(`Server returned ${res.status}`)
}
