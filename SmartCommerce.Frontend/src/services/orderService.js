import api from './api'

export const orderService = {
  getOrders: async () => {
    const response = await api.get('/Order/my-orders')
    return response.data
  },

  getOrderById: async (id) => {
    const response = await api.get(`/Order/${id}`)
    return response.data
  },

  createOrder: async (orderData) => {
    const response = await api.post('/Order', orderData)
    return response.data
  },
}
