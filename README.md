# 🎓 HỆ THỐNG QUẢN LÝ TRUNG TÂM DẠY THÊM THIỆN PHÚC

Dự án phát triển phần mềm quản lý trung tâm đào tạo trên nền tảng C# WinForms (.NET 9).

---

## 🚀 Hướng Dẫn Setup Dành Cho Team

Để chạy được dự án trên máy làm theo đúng 3 bước sau:

**Bước 1: Clone dự án về máy**
* Mở Visual Studio 2022.
* Chọn **Clone a repository**.
* Dán đường link URL của repo này vào và bấm Clone.

**Bước 2: Mở Solution**
* Trong thư mục vừa tải về, click đúp vào file `ThienPhuc_EduCenter.sln` để mở toàn bộ dự án.

**Bước 3: Set Startup Project**
Vì dự án có 4 thư mục, setup để chạy phần giao diện để test tính năng
* Nhìn sang cột **Solution Explorer** bên phải.
* Click chuột phải vào Project **`ThienPhuc_EduCenter.GUI`**.
* Chọn **Set as Startup Project** (Tên project sẽ được in đậm). 
* Bây giờ có thể bấm F5 (Nút Play) để chạy phần mềm.

---

## 🧩Kiến Trúc 3 Lớp (Vị Trí Code)

Dự án không code gộp tất cả vào Form mà chia thành 4 Project độc lập

### 1. `ThienPhuc_EduCenter.DTO` (Data Transfer Object)
* **Tác dụng:** Chứa các Class thực thể (`HocVien`, `LopHoc`, `ThoiKhoaBieu`...) với các thuộc tính map 100% với cột trong CSDL.
* **Quy tắc:** Chỉ chứa định nghĩa biến (get, set), tuyệt đối không chứa hàm xử lý tính toán. Dùng để vận chuyển dữ liệu giữa các tầng.

### 2. `ThienPhuc_EduCenter.DAL` (Data Access Layer)
* **Tác dụng:** Nơi **duy nhất** được phép kết nối SQL Server.
* **Quy tắc:** Chứa các câu lệnh truy vấn CSDL (`SELECT`, `INSERT`, `UPDATE`, `DELETE`). 

### 3. `ThienPhuc_EduCenter.BLL` (Business Logic Layer)
* **Tác dụng:** Chứa thuật toán và các quy tắc nghiệp vụ (Ví dụ: Kiểm tra sĩ số lớp đã đầy chưa? Giáo viên có bị trùng lịch không?).
* **Quy tắc:** BLL nhận yêu cầu từ GUI, kiểm tra điều kiện (Validate). Nếu đúng luật mới gọi DAL để lưu vào Database.

### 4. `ThienPhuc_EduCenter.GUI` (Frontend WinForms)
* **Tác dụng:** Đây là Giao diện người dùng. Chứa toàn bộ các Form, Nút bấm, TextBox, DataGridView.
* **Quy tắc:** 
  * Tầng này **chỉ được gọi các hàm từ tầng BLL**. 
  * **Tuyệt đối không** viết các chuỗi truy vấn SQL (`SqlConnection`, `SqlCommand`) trực tiếp trong các sự kiện nút bấm trên Form.

---

**⚠️ Lưu ý về Git:**
* Trước khi bắt đầu code, nhớ bấm nút **Pull (Mũi tên xuống)** ở tab Git Changes để cập nhật code mới nhất.
* Cố gắng Commit liên tục khi làm xong 1 tính năng nhỏ để tránh mất code.
