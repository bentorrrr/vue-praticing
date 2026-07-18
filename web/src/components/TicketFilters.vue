<script setup lang="ts">
import { ref, withDefaults } from 'vue'

const props = withDefaults(defineProps<{
  search?: string
}>(), { search: '' })

const emit = defineEmits<{
  (e: 'update', filters: { status: string; assignee: string; search: string }): void
}>()

const statusFilter = ref('')
const assigneeFilter = ref('')

const ASSIGNEES = ['anna', 'kit', 'pom']
const STATUSES = ['New', 'Open', 'Pending', 'Resolved', 'Closed']

function onFilter() {
  emit('update', {
    status: statusFilter.value,
    assignee: assigneeFilter.value,
    search: props.search,
  })
}
</script>

<template>
  <div class="filters">
    <select v-model="statusFilter" @change="onFilter">
      <option value="">All statuses</option>
      <option v-for="s in STATUSES" :key="s" :value="s">{{ s }}</option>
    </select>

    <select v-model="assigneeFilter" @change="onFilter">
      <option value="">All assignees</option>
      <option v-for="(a, index) in ASSIGNEES" :key="index" :value="a">{{ a }}</option>
    </select>

    <input
      v-model="props.search"
      type="text"
      placeholder="Search subject or requester…"
      @input="onFilter"
    />
  </div>
</template>

<style scoped>
.filters { display: flex; gap: 10px; margin-bottom: 16px; }
select, input { padding: 6px 10px; border: 1px solid #ddd; border-radius: 4px; font-size: 13px; }
input { flex: 1; }
</style>
