import { useState, useEffect } from 'react'
import { useParams, Link } from 'react-router-dom'
import { ShoppingCart, Star, ArrowLeft, Heart } from 'lucide-react'
import { productService } from '../services/productService'
import { useCart } from '../contexts/CartContext'

const ProductDetail = () => {
  const { id } = useParams()
  const [product, setProduct] = useState(null)
  const [loading, setLoading] = useState(true)
  const [quantity, setQuantity] = useState(1)
  const { addToCart } = useCart()

  useEffect(() => {
    fetchProduct()
  }, [id])

  const fetchProduct = async () => {
    try {
      const result = await productService.getById(id)
      if (result.success) {
        setProduct(result.data)
      }
    } catch (error) {
      console.error('Error fetching product:', error)
    } finally {
      setLoading(false)
    }
  }

  const handleAddToCart = async () => {
    try {
      await addToCart(product.id, quantity)
      alert('Đã thêm vào giỏ hàng!')
    } catch (error) {
      alert('Lỗi khi thêm vào giỏ hàng')
    }
  }

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
      </div>
    )
  }

  if (!product) {
    return (
      <div className="container mx-auto px-4 py-12">
        <p className="text-center text-gray-500">Không tìm thấy sản phẩm</p>
      </div>
    )
  }

  return (
    <div className="container mx-auto px-4 py-8">
      <Link to="/" className="inline-flex items-center text-primary-600 hover:text-primary-700 mb-8">
        <ArrowLeft className="w-4 h-4 mr-2" />
        Quay lại trang chủ
      </Link>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
        {/* Product Images */}
        <div>
          <img
            src={product.thumbnailUrl || '/placeholder.jpg'}
            alt={product.name}
            className="w-full rounded-lg shadow-md"
          />
          {product.imageUrl && (
            <div className="mt-4 grid grid-cols-4 gap-2">
              <img src={product.imageUrl} alt="" className="w-full rounded cursor-pointer hover:opacity-75" />
            </div>
          )}
        </div>

        {/* Product Info */}
        <div>
          <h1 className="text-3xl font-bold mb-4">{product.name}</h1>
          
          <div className="flex items-center mb-4">
            <div className="flex items-center">
              {[...Array(5)].map((_, i) => (
                <Star
                  key={i}
                  className={`w-5 h-5 ${
                    i < Math.floor(product.averageRating || 4)
                      ? 'fill-yellow-400 text-yellow-400'
                      : 'text-gray-300'
                  }`}
                />
              ))}
            </div>
            <span className="ml-2 text-gray-600">
              {product.averageRating?.toFixed(1) || '4.0'} ({product.reviewCount || 0} đánh giá)
            </span>
          </div>

          <div className="mb-6">
            {product.discountPrice ? (
              <>
                <span className="text-3xl font-bold text-primary-600">
                  ${product.discountPrice}
                </span>
                <span className="text-xl text-gray-500 line-through ml-3">
                  ${product.price}
                </span>
                <span className="ml-3 bg-red-100 text-red-600 px-2 py-1 rounded text-sm">
                  Giảm {Math.round((1 - product.discountPrice / product.price) * 100)}%
                </span>
              </>
            ) : (
              <span className="text-3xl font-bold text-primary-600">
                ${product.price}
              </span>
            )}
          </div>

          <p className="text-gray-700 mb-6">{product.description}</p>

          <div className="mb-6">
            <span className="text-gray-600">Tình trạng: </span>
            <span className={product.stock > 0 ? 'text-green-600' : 'text-red-600'}>
              {product.stock > 0 ? `Còn ${product.stock} sản phẩm` : 'Hết hàng'}
            </span>
          </div>

          <div className="mb-6">
            <label className="block text-gray-700 mb-2">Số lượng:</label>
            <div className="flex items-center space-x-4">
              <button
                onClick={() => setQuantity(Math.max(1, quantity - 1))}
                className="px-4 py-2 bg-gray-200 rounded hover:bg-gray-300"
              >
                -
              </button>
              <span className="text-xl font-semibold">{quantity}</span>
              <button
                onClick={() => setQuantity(Math.min(product.stock, quantity + 1))}
                className="px-4 py-2 bg-gray-200 rounded hover:bg-gray-300"
                disabled={quantity >= product.stock}
              >
                +
              </button>
            </div>
          </div>

          <div className="flex space-x-4">
            <button
              onClick={handleAddToCart}
              disabled={product.stock === 0}
              className="flex-1 bg-primary-600 text-white py-3 rounded-md hover:bg-primary-700 disabled:bg-gray-400 disabled:cursor-not-allowed flex items-center justify-center space-x-2"
            >
              <ShoppingCart className="w-5 h-5" />
              <span>Thêm vào giỏ hàng</span>
            </button>
            <button className="px-4 py-3 border border-gray-300 rounded-md hover:bg-gray-50">
              <Heart className="w-5 h-5" />
            </button>
          </div>

          {product.isFeatured && (
            <div className="mt-6 bg-yellow-50 border border-yellow-200 rounded-lg p-4">
              <p className="text-yellow-800 font-semibold">⭐ Sản phẩm nổi bật</p>
            </div>
          )}
        </div>
      </div>
    </div>
  )
}

export default ProductDetail
