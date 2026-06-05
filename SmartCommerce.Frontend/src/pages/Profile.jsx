import { useAuth } from '../contexts/AuthContext'
import { useNavigate } from 'react-router-dom'

const Profile = () => {
  const { user, isAuthenticated } = useAuth()
  const navigate = useNavigate()

  if (!isAuthenticated) {
    navigate('/login')
    return null
  }

  return (
    <div className="container mx-auto px-4 py-8">
      <h1 className="text-3xl font-bold mb-8">Hồ sơ của tôi</h1>

      <div className="bg-white rounded-lg shadow-md p-6">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div>
            <label className="block text-gray-700 mb-2">Họ</label>
            <p className="text-gray-900">{user?.firstName}</p>
          </div>
          <div>
            <label className="block text-gray-700 mb-2">Tên</label>
            <p className="text-gray-900">{user?.lastName}</p>
          </div>
          <div>
            <label className="block text-gray-700 mb-2">Email</label>
            <p className="text-gray-900">{user?.email}</p>
          </div>
          <div>
            <label className="block text-gray-700 mb-2">Số điện thoại</label>
            <p className="text-gray-900">{user?.phoneNumber || 'Chưa cập nhật'}</p>
          </div>
          <div className="md:col-span-2">
            <label className="block text-gray-700 mb-2">Địa chỉ</label>
            <p className="text-gray-900">{user?.address || 'Chưa cập nhật'}</p>
          </div>
          <div>
            <label className="block text-gray-700 mb-2">Vai trò</label>
            <p className="text-gray-900">{user?.role}</p>
          </div>
          <div>
            <label className="block text-gray-700 mb-2">Trạng thái</label>
            <p className={user?.isActive ? 'text-green-600' : 'text-red-600'}>
              {user?.isActive ? 'Hoạt động' : 'Không hoạt động'}
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}

export default Profile
