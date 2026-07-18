import { ref } from 'vue'
import { defineStore } from 'pinia'

export const useUiStore = defineStore('ui', () => {
  const selectedTicketId = ref<number | null>(null)

  return { selectedTicketId }
})
