<script setup lang="ts">
import type { TicketStatus } from '../types/ticket'

const props = defineProps<{ status: TicketStatus }>()

const colours: Record<TicketStatus, string> = {
  New: '#6366f1',
  Open: '#0070f3',
  Pending: '#f59e0b',
  Resolved: '#10b981',
  Closed: '#9ca3af',
}
</script>

<template>
  <span class="badge" :style="{ background: colours[props.status] }">{{ props.status }}</span>
</template>

<style scoped>
.badge {
  display: inline-block;
  padding: 2px 8px;
  border-radius: 12px;
  font-size: 11px;
  font-weight: 600;
  color: #fff;
  letter-spacing: 0.02em;
}
</style>
