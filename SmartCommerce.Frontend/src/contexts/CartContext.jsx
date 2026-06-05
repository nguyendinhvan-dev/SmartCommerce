import { createContext, useContext, useState, useEffect } from 'react'
import { cartService } from '../services/cartService'
import { authService } from '../services/authService'

const CartContext = createContext(null)

export const CartProvider = ({ children }) => {
  const [cart, setCart] = useState(null)
  const [loading, setLoading] = useState(false)

  const fetchCart = async () => {
    if (!authService.isAuthenticated()) {
      setCart(null)
      return
    }
    setLoading(true)
    try {
      const result = await cartService.getCart()
      if (result.success) {
        setCart(result.data)
      }
    } catch (error) {
      console.error('Error fetching cart:', error)
      setCart(null)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchCart()
  }, [])

  const addToCart = async (productId, quantity = 1) => {
    try {
      const result = await cartService.addItem(productId, quantity)
      if (result.success) {
        await fetchCart()
      }
      return result
    } catch (error) {
      console.error('Error adding to cart:', error)
      throw error
    }
  }

  const updateCartItem = async (cartItemId, quantity) => {
    try {
      const result = await cartService.updateItem(cartItemId, quantity)
      if (result.success) {
        await fetchCart()
      }
      return result
    } catch (error) {
      console.error('Error updating cart item:', error)
      throw error
    }
  }

  const removeFromCart = async (cartItemId) => {
    try {
      const result = await cartService.removeItem(cartItemId)
      if (result.success) {
        await fetchCart()
      }
      return result
    } catch (error) {
      console.error('Error removing from cart:', error)
      throw error
    }
  }

  const clearCart = async () => {
    try {
      const result = await cartService.clearCart()
      if (result.success) {
        setCart(null)
      }
      return result
    } catch (error) {
      console.error('Error clearing cart:', error)
      throw error
    }
  }

  const value = {
    cart,
    loading,
    fetchCart,
    addToCart,
    updateCartItem,
    removeFromCart,
    clearCart,
    cartItemsCount: cart?.items?.length || 0,
    cartTotal: cart?.totalAmount || 0,
  }

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>
}

export const useCart = () => {
  const context = useContext(CartContext)
  if (!context) {
    throw new Error('useCart must be used within a CartProvider')
  }
  return context
}
