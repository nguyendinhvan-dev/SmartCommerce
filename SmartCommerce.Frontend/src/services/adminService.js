import api from './api'

export const adminService = {
  // Products
  getProducts: async () => {
    const response = await api.get('/Product')
    return response.data
  },

  createProduct: async (productData) => {
    const response = await api.post('/Product', productData)
    return response.data
  },

  updateProduct: async (id, productData) => {
    const response = await api.put(`/Product/${id}`, productData)
    return response.data
  },

  deleteProduct: async (id) => {
    const response = await api.delete(`/Product/${id}`)
    return response.data
  },

  // Categories
  getCategories: async () => {
    const response = await api.get('/Category')
    return response.data
  },

  createCategory: async (categoryData) => {
    const response = await api.post('/Category', categoryData)
    return response.data
  },

  updateCategory: async (id, categoryData) => {
    const response = await api.put(`/Category/${id}`, categoryData)
    return response.data
  },

  deleteCategory: async (id) => {
    const response = await api.delete(`/Category/${id}`)
    return response.data
  },

  // Orders
  getOrders: async () => {
    const response = await api.get('/Order')
    return response.data
  },

  getOrderById: async (id) => {
    const response = await api.get(`/Order/${id}`)
    return response.data
  },

  updateOrderStatus: async (id, status) => {
    const response = await api.put(`/Order/${id}/status`, { status })
    return response.data
  },

  // Users
  getUsers: async () => {
    const response = await api.get('/Auth/users')
    return response.data
  },

  updateUser: async (id, userData) => {
    const response = await api.put(`/Auth/users/${id}`, userData)
    return response.data
  },

  deleteUser: async (id) => {
    const response = await api.delete(`/Auth/users/${id}`)
    return response.data
  },
}
