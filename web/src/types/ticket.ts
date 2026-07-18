export type TicketStatus = 'New' | 'Open' | 'Pending' | 'Resolved' | 'Closed'
export type TicketPriority = 'Low' | 'Normal' | 'High' | 'Urgent'

export interface Ticket {
  id: number
  subject: string
  requester: string
  assignee: string | null
  status: TicketStatus
  priority: TicketPriority
  createdAt: string
  updatedAt: string
  noteCount: number
}

export interface TicketDetail extends Omit<Ticket, 'noteCount'> {
  notes: TicketNote[]
}

export interface TicketNote {
  id: number
  author: string
  body: string
  createdAt: string
}
