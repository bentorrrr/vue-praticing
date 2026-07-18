<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { get } from '../api/tickets'
import type { TicketDetail } from '../types/ticket'
import StatusBadge from '../components/StatusBadge.vue'

const route = useRoute()
const router = useRouter()
const ticket = ref<TicketDetail | null>(null)
const loading = ref(false)

onMounted(async () => {
  loading.value = true
  ticket.value = await get(Number(route.params.id))
  loading.value = false
})

function prevTicket() {
  if (ticket.value && ticket.value.id > 1) {
    router.push(`/tickets/${ticket.value.id - 1}`)
  }
}

function nextTicket() {
  if (ticket.value) {
    router.push(`/tickets/${ticket.value.id + 1}`)
  }
}
</script>

<template>
  <div v-if="loading" class="spinner">Loading…</div>
  <div v-else-if="ticket" class="detail">
    <div class="detail-header">
      <RouterLink to="/" class="back">← Queue</RouterLink>
      <div class="nav-btns">
        <button @click="prevTicket">← Prev</button>
        <button @click="nextTicket">Next →</button>
      </div>
    </div>

    <h1>{{ ticket.subject }}</h1>
    <div class="meta">
      <StatusBadge :status="ticket.status" />
      <span>Requester: {{ ticket.requester }}</span>
      <span>Assignee: {{ ticket.assignee ?? 'Unassigned' }}</span>
    </div>
  </div>
</template>

<style scoped>
.spinner { padding: 32px; text-align: center; color: #888; }
.detail { background: #fff; padding: 24px; border-radius: 6px; box-shadow: 0 1px 3px rgba(0,0,0,.08); }
.detail-header { display: flex; justify-content: space-between; margin-bottom: 16px; }
.back { color: #0070f3; text-decoration: none; font-size: 13px; }
.nav-btns { display: flex; gap: 8px; }
.nav-btns button { padding: 4px 10px; border: 1px solid #ddd; border-radius: 4px; cursor: pointer; background: #fff; }
h1 { font-size: 18px; margin-bottom: 12px; }
.meta { display: flex; gap: 16px; font-size: 13px; color: #555; align-items: center; }
</style>
