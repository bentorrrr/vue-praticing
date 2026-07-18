<script setup lang="ts">
import type { Ticket, TicketStatus } from '../types/ticket'
import StatusBadge from './StatusBadge.vue'

const props = defineProps<{ ticket: Ticket }>()
const emit = defineEmits<{ (e: 'update-status', status: TicketStatus): void }>()

const ALL_STATUSES: TicketStatus[] = ['New', 'Open', 'Pending', 'Resolved', 'Closed']

const priorityLabels: Record<string, string> = {
  Low: '↓ Low',
  Normal: '→ Normal',
  High: '↑ High',
  Urgent: '⚡ Urgent',
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('en-GB', { day: 'numeric', month: 'short' })
}

function onStatusChange(e: Event) {
  const value = (e.target as HTMLSelectElement).value as TicketStatus
  emit('update-status', value)
}
</script>

<template>
  <tr>
    <td class="id-col">
      <RouterLink :to="`/tickets/${props.ticket.id}`">#{{ props.ticket.id }}</RouterLink>
    </td>
    <td class="subject-col">
      <RouterLink :to="`/tickets/${props.ticket.id}`">{{ props.ticket.subject }}</RouterLink>
    </td>
    <td>{{ props.ticket.requester }}</td>
    <td>{{ props.ticket.assignee ?? '—' }}</td>
    <td>
      <select :value="props.ticket.status" @change="onStatusChange" class="status-select">
        <option v-for="s in ALL_STATUSES" :key="s" :value="s">{{ s }}</option>
      </select>
    </td>
    <td>{{ priorityLabels[props.ticket.priority] ?? props.ticket.priority }}</td>
    <td>{{ props.ticket.noteCount }}</td>
    <td>{{ formatDate(props.ticket.createdAt) }}</td>
  </tr>
</template>

<style scoped>
.id-col { width: 48px; color: #888; font-size: 12px; }
.subject-col { max-width: 320px; }
a { color: inherit; text-decoration: none; }
a:hover { text-decoration: underline; color: #0070f3; }
.status-select { border: 1px solid #ddd; border-radius: 4px; padding: 2px 4px; font-size: 13px; cursor: pointer; }
</style>
