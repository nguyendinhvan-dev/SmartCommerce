import api from './api'

export const cartService = {
  getCart: async () => {
    const response = await api.get('/Cart')
    return response.data
  },

  addItem: async (productId, quantity) => {
    const response = await api.post('/Cart/add', { productId, quantity })
    return response.data
  },

  updateItem: async (cartItemId, quantity) => {
    const response = await api.put(`/Cart/update/${cartItemId}`, { quantity })
    return response.data
  },

  removeItem: async (cartItemId) => {
    const response = await api.delete(`/Cart/remove/${cartItemId}`)
    return response.data
  },

  clearCart: async () => {
    const response = await api.delete('/Cart/clear')
    return response.data
  },
}
