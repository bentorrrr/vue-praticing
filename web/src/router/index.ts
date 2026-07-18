import { createRouter, createWebHistory } from 'vue-router'
import TicketListView from '../views/TicketListView.vue'
import TicketDetailView from '../views/TicketDetailView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: TicketListView },
    { path: '/tickets/:id', component: TicketDetailView },
  ],
})

export default router
