# Hướng dẫn HTTP Request với định dạng .http

## 1. Cú pháp cơ bản

### Định dạng chung:
```http
[METHOD] [URL]
[Headers]

[Request Body]
```

### Ví dụ đơn giản:
```http
GET http://localhost:5187/weatherforecast/
Accept: application/json
```

## 2. Biến (Variables)

### Định nghĩa biến:
```http
@baseUrl = http://localhost:5187
@apiKey = your-api-key-here
@userId = 123

### Sử dụng biến:
GET {{baseUrl}}/users/{{userId}}
Authorization: Bearer {{apiKey}}
```

## 3. Các loại HTTP Methods

### GET Request:
```http
GET {{baseUrl}}/api/products
Accept: application/json
```

### POST Request:
```http
POST {{baseUrl}}/api/products
Content-Type: application/json

{
    "name": "Product Name",
    "price": 29.99,
    "description": "Product description"
}
```

### PUT Request:
```http
PUT {{baseUrl}}/api/products/1
Content-Type: application/json

{
    "id": 1,
    "name": "Updated Product Name",
    "price": 39.99
}
```

### DELETE Request:
```http
DELETE {{baseUrl}}/api/products/1
Authorization: Bearer {{apiKey}}
```

### PATCH Request:
```http
PATCH {{baseUrl}}/api/products/1
Content-Type: application/json

{
    "price": 49.99
}
```

## 4. Headers phổ biến

```http
# Authentication
Authorization: Bearer your-token-here
Authorization: Basic dXNlcm5hbWU6cGFzc3dvcmQ=

# Content Types
Content-Type: application/json
Content-Type: application/x-www-form-urlencoded
Content-Type: multipart/form-data

# Accept Types
Accept: application/json
Accept: text/html
Accept: */*

# Custom Headers
X-API-Key: your-api-key
User-Agent: MyApp/1.0
```

## 5. Request Body Examples

### JSON Body:
```http
POST {{baseUrl}}/api/users
Content-Type: application/json

{
    "name": "John Doe",
    "email": "john@example.com",
    "age": 30
}
```

### Form Data:
```http
POST {{baseUrl}}/api/login
Content-Type: application/x-www-form-urlencoded

username=john&password=secret123
```

### Raw Text:
```http
POST {{baseUrl}}/api/notes
Content-Type: text/plain

This is a plain text note.
```

## 6. Tách biệt các Request

Sử dụng `###` để tách biệt các request:

```http
### Get all users
GET {{baseUrl}}/api/users
Accept: application/json

### Create new user
POST {{baseUrl}}/api/users
Content-Type: application/json

{
    "name": "Jane Smith",
    "email": "jane@example.com"
}

### Update user
PUT {{baseUrl}}/api/users/1
Content-Type: application/json

{
    "name": "Jane Smith Updated"
}
```

## 7. Environments

### Development Environment:
```http
@baseUrl = http://localhost:5187
@apiKey = dev-api-key
```

### Production Environment:
```http
@baseUrl = https://api.myapp.com
@apiKey = prod-api-key
```

## 8. Query Parameters

### Trực tiếp trong URL:
```http
GET {{baseUrl}}/api/products?page=1&limit=10&sort=name
```

### Với biến:
```http
@page = 1
@limit = 10

GET {{baseUrl}}/api/products?page={{page}}&limit={{limit}}
```

## 9. Ví dụ thực tế với Authentication

```http
### Variables
@baseUrl = http://localhost:5187
@username = admin
@password = secret123

### Login để lấy token
POST {{baseUrl}}/api/auth/login
Content-Type: application/json

{
    "username": "{{username}}",
    "password": "{{password}}"
}

### Sử dụng token (cần copy token từ response trên)
@authToken = eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...

### Get protected resource
GET {{baseUrl}}/api/dashboard
Authorization: Bearer {{authToken}}
```

## 10. Testing với Status Codes

```http
### Test successful response
GET {{baseUrl}}/api/health
Accept: application/json

### Test not found
GET {{baseUrl}}/api/nonexistent
Accept: application/json

### Test server error
POST {{baseUrl}}/api/error-test
Content-Type: application/json

{
    "trigger": "server-error"
}
```

## 11. Comments

```http
// This is a comment
# This is also a comment

### Get user profile
// First authenticate, then get profile
GET {{baseUrl}}/api/profile
Authorization: Bearer {{token}}
Accept: application/json
```

## 12. Cách chạy file .http

### Trong VS Code:
1. Cài đặt extension "REST Client"
2. Mở file `.http`
3. Click "Send Request" phía trên mỗi request

### Với CLI tools:
```bash
# Sử dụng curl (convert manual)
curl -X GET "http://localhost:5187/weatherforecast/" -H "Accept: application/json"

# Sử dụng httpie (nếu có cài)
http GET localhost:5187/weatherforecast/ Accept:application/json
```

## 13. Best Practices

1. **Sử dụng biến** cho base URL và các giá trị lặp lại
2. **Tách biệt requests** bằng `###`
3. **Nhóm related requests** trong cùng file
4. **Sử dụng comments** để giải thích
5. **Kiểm tra response** trước khi commit
6. **Tạo separate files** cho các environments khác nhau

## 14. Ví dụ file hoàn chỉnh

```http
### Variables
@baseUrl = http://localhost:5187
@contentType = application/json

### Health Check
GET {{baseUrl}}/health

### Get Weather Forecast
GET {{baseUrl}}/weatherforecast/
Accept: {{contentType}}

### Create Weather Data (nếu có endpoint)
POST {{baseUrl}}/weatherforecast/
Content-Type: {{contentType}}

{
    "date": "2025-07-18",
    "temperatureC": 25,
    "summary": "Sunny"
}

### Update Weather Data
PUT {{baseUrl}}/weatherforecast/1
Content-Type: {{contentType}}

{
    "id": 1,
    "date": "2025-07-18",
    "temperatureC": 28,
    "summary": "Hot"
}

### Delete Weather Data
DELETE {{baseUrl}}/weatherforecast/1
```

---

**Lưu ý:** File `.http` này rất tiện để test API trong quá trình development và có thể commit vào git để team cùng sử dụng!
