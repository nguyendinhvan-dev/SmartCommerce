# SmartCommerce Frontend

Ứng dụng Frontend cho nền tảng thương mại điện tử SmartCommerce được xây dựng với React, Vite và TailwindCSS.

## Công nghệ sử dụng

- **React 18** - Thư viện UI
- **Vite** - Công cụ build và dev server
- **React Router** - Routing phía client
- **TailwindCSS** - Framework CSS utility-first
- **Axios** - HTTP client
- **Lucide React** - Thư viện icon

## Yêu cầu

- Node.js 18+ và npm

## Cài đặt

1. Điều hướng đến thư mục frontend:
```bash
cd SmartCommerce.Frontend
```

2. Cài đặt dependencies:
```bash
npm install
```

## Phát triển

Chạy development server:
```bash
npm run dev
```

Ứng dụng sẽ có sẵn tại `http://localhost:3000`

## Build cho Production

Build ứng dụng cho production:
```bash
npm run build
```

Xem trước bản build production:
```bash
npm run preview
```

## Cấu trúc dự án

```
SmartCommerce.Frontend/
├── src/
│   ├── components/      # Các component tái sử dụng
│   │   └── Layout.jsx   # Layout chính với header/footer
│   ├── contexts/        # React Context providers
│   │   ├── AuthContext.jsx    # Trạng thái xác thực
│   │   └── CartContext.jsx    # Trạng thái giỏ hàng
│   ├── pages/           # Các component trang
│   │   ├── Home.jsx           # Trang chủ với danh sách sản phẩm
│   │   ├── ProductDetail.jsx  # Trang chi tiết sản phẩm
│   │   ├── Cart.jsx           # Giỏ hàng
│   │   ├── Checkout.jsx      # Thanh toán với VNPay
│   │   ├── Login.jsx         # Trang đăng nhập
│   │   ├── Register.jsx      # Trang đăng ký
│   │   ├── Profile.jsx       # Hồ sơ người dùng
│   │   └── AdminDashboard.jsx # Dashboard admin
│   ├── services/        # API services
│   │   ├── api.js            # Cấu hình Axios
│   │   ├── authService.js    # API xác thực
│   │   ├── productService.js # API sản phẩm
│   │   ├── categoryService.js # API danh mục
│   │   └── cartService.js    # API giỏ hàng
│   ├── App.jsx          # Component chính với routing
│   ├── main.jsx         # Entry point
│   └── index.css        # Styles toàn cục với Tailwind
├── public/              # Tài sản tĩnh
├── index.html           # Template HTML
├── vite.config.js       # Cấu hình Vite
├── tailwind.config.js   # Cấu hình TailwindCSS
└── package.json         # Dependencies và scripts
```

## Tính năng

- **Danh mục sản phẩm**: Duyệt và tìm kiếm sản phẩm
- **Chi tiết sản phẩm**: Xem thông tin chi tiết sản phẩm
- **Giỏ hàng**: Thêm, cập nhật và xóa sản phẩm
- **Thanh toán**: Hoàn tất đơn hàng với tích hợp VNPay
- **Xác thực**: Đăng nhập và đăng ký
- **Hồ sơ người dùng**: Xem và quản lý thông tin người dùng
- **Dashboard Admin**: Xem thống kê bán hàng và quản lý đơn hàng

## Cấu hình API

Frontend được cấu hình để proxy các request API đến backend tại `https://localhost:7038`. Điều này được thiết lập trong `vite.config.js`.

## Biến môi trường

Không cần biến môi trường cho development. URL cơ sở API được cấu hình trong `src/services/api.js`.

## Xác thực

Ứng dụng sử dụng JWT tokens để xác thực. Tokens được lưu trong localStorage và tự động được bao gồm trong các request API.

## Truy cập Admin

Để truy cập dashboard admin:
1. Đăng nhập với tài khoản admin
2. Điều hướng đến `/admin/dashboard`

Thông tin đăng nhập admin mặc định (từ backend):
- Email: `admin@smartcommerce.com`
- Password: `Admin@123`

## Hỗ trợ trình duyệt

- Chrome (mới nhất)
- Firefox (mới nhất)
- Safari (mới nhất)
- Edge (mới nhất)
