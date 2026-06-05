import api from './api'

export const categoryService = {
  getAll: async () => {
    const response = await api.get('/Category')
    return response.data
  },

  getById: async (id) => {
    const response = await api.get(`/Category/${id}`)
    return response.data
  },
}
