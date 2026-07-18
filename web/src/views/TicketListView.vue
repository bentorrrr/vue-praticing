<script setup lang="ts">
import { onMounted } from 'vue'
import { useTicketStore } from '../stores/tickets'
import TicketRow from '../components/TicketRow.vue'
import TicketFilters from '../components/TicketFilters.vue'

const store = useTicketStore()
const { tickets, loading, filtered } = store

onMounted(() => {
  store.load()
})
</script>

<template>
  <div class="list-view">
    <h1>Ticket Queue</h1>
    <TicketFilters />

    <div v-if="loading" class="spinner">Loading…</div>

    <table v-else>
      <thead>
        <tr>
          <th>ID</th>
          <th>Subject</th>
          <th>Requester</th>
          <th>Assignee</th>
          <th>Status</th>
          <th>Priority</th>
          <th>Notes</th>
          <th>Created</th>
        </tr>
      </thead>
      <tbody>
        <TicketRow
          v-for="t in filtered"
          v-if="t.status !== 'Closed'"
          :key="t.id"
          :ticket="t"
          @update-status="store.updateStatus(t.id, $event)"
        />
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.list-view h1 { margin-bottom: 16px; font-size: 20px; }
.spinner { padding: 32px; text-align: center; color: #888; }
table { width: 100%; border-collapse: collapse; background: #fff; border-radius: 6px; overflow: hidden; box-shadow: 0 1px 3px rgba(0,0,0,.08); }
th, td { padding: 10px 12px; text-align: left; border-bottom: 1px solid #eee; }
th { background: #fafafa; font-weight: 600; font-size: 12px; text-transform: uppercase; color: #888; }
</style>
