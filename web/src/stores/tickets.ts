import { ref, computed } from 'vue'
import { defineStore } from 'pinia'
import * as api from '../api/tickets'
import type { Ticket, TicketStatus } from '../types/ticket'

export const useTicketStore = defineStore('tickets', () => {
  const tickets = ref<Ticket[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  const filtered = computed(() => tickets.value)
  // TODO: apply status, assignee and search filters (see REQUIREMENTS.md)

  async function load() {
    loading.value = true
    error.value = null
    const data = await api.list()
    tickets.value = data
    loading.value = false
  }

  async function updateStatus(id: number, status: TicketStatus) {
    await api.updateStatus(id, status)
    await load()
  }

  return { tickets, loading, error, filtered, load, updateStatus }
})
