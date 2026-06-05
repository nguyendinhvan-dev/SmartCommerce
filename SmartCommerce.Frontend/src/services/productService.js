import api from './api'

export const productService = {
  getAll: async () => {
    const response = await api.get('/Product')
    return response.data
  },

  getById: async (id) => {
    const response = await api.get(`/Product/${id}`)
    return response.data
  },

  search: async (query) => {
    const response = await api.get(`/Product/search?query=${query}`)
    return response.data
  },

  getByCategory: async (categoryId) => {
    const response = await api.get(`/Product/category/${categoryId}`)
    return response.data
  },
}
