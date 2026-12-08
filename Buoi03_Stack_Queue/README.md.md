# BUỔI 03 – STACK & QUEUE

- **Họ tên:** ĐÀO ANH KHOA
- **MSV:** 12425035

## 1. Bài đã làm

### Bài tập áp dụng
- **Bài 1 (`Bai1.cs`):** Kiểm tra tính đúng đắn của biểu thức toán học (ngoặc `()`, `[]`, `{}`) bằng `Stack<char>`.
- **Bài 2 (`Bai2.cs`):** Mô phỏng lịch sử trình duyệt web (`Visit`, `Back`, `Forward`, hiển thị trang hiện tại và lịch sử) bằng hai `Stack<string>`.
- **Bài 3 (`Bai3.cs`):** Mô phỏng quá trình thực thi chương trình (`Function Call Stack` với gọi hàm, trả về, xem Call Stack và demo đệ quy tính giai thừa).
- **Bài 4 (`Bai4.cs`):** Mô phỏng hệ thống in ấn theo cơ chế hàng đợi FIFO (`Enqueue`, `Dequeue`, hiển thị hàng đợi in).
- **Bài 5 (`Bai5.cs`):** Mô phỏng đường truyền dữ liệu bằng `Queue`, hỗ trợ gửi/nhận gói tin, xem hàng chờ và bật/tắt chế độ mất gói / độ trễ.
- **Bài 6 (`Bai6.cs`):** Quản lý hàng đợi tại Trung tâm Dịch vụ Khách hàng / ngân hàng (nhận số thứ tự, loại dịch vụ, giờ đến, phục vụ và tính thời gian chờ).

### Ôn tập cuối chương
- **Bài 4 (`TH04.cs`):** Mô phỏng lịch sử trình duyệt web bằng hai `Stack` (truy cập trang mới, quay lại, tiến lên, hiển thị trang hiện tại).
- **Bài 5 (`TH05.cs`):** Kiểm tra chuỗi ngoặc `( )` đúng bằng `Stack<char>`.
- **Bài 6 (`TH06.cs`):** Mô phỏng hệ thống in bằng `Queue` (thêm yêu cầu in, xử lý yêu cầu in, hiển thị danh sách hàng đợi).
- **Bài 7 (`TH07.cs`):** Mô phỏng đường truyền dữ liệu bằng `Queue` (gửi dữ liệu, nhận dữ liệu, hiển thị dữ liệu trong hàng đợi).
- **Bài 8 (`TH08.cs`):** Mô phỏng dịch vụ khách hàng bằng `Queue` (thêm khách hàng, phục vụ khách hàng, hiển thị danh sách chờ).
- **Bài 9 (`TH09.cs`):** Tính giá trị của biểu thức hậu tố (hỗ trợ `+`, `-`, `*`, `/`, số thực và báo lỗi khi biểu thức không hợp lệ hoặc chia cho 0).
- **Bài 10 (`TH10.cs`):** Kiểm tra tính hợp lệ của biểu thức trung tố (kiểm tra ngoặc `()`, `[]`, `{}`, vị trí toán tử/toán hạng và báo lỗi chi tiết).

## 2. Cách chạy

Mở `Buoi03_Stack_Queue.sln` hoặc `Buoi03_Stack_Queue.csproj` bằng Visual Studio, chạy chương trình (`Ctrl + F5`) và nhập số từ `1` đến `13` trên menu console để chọn bài cần chạy (nhập `0` để thoát).

## 3. Kết quả chạy

### Bài 1 – Kiểm tra tính đúng đắn của biểu thức
```text
=== BÀI 1: KIỂM TRA TÍNH ĐÚNG ĐẮN CỦA BIỂU THỨC ===

Nhập biểu thức (Enter để thoát): {[1 + 2] * (3 - 4)}
=> Biểu thức hợp lệ

Nhập biểu thức (Enter để thoát): ([1 + 2]
=> Biểu thức không hợp lệ

Nhập biểu thức (Enter để thoát):
```

### Bài 2 – Mô phỏng lịch sử trình duyệt web
```text
=== BÀI 2: MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT WEB ===
1. Truy cập trang mới
2. Quay lại (Back)
3. Tiến lên (Forward)
4. Hiển thị trang hiện tại và lịch sử
0. Thoát
Chọn: 1
Nhập URL: [https://google.com](https://google.com)
Đang truy cập: [https://google.com](https://google.com)

Chọn: 1
Nhập URL: [https://github.com](https://github.com)
Đang truy cập: [https://github.com](https://github.com)

Chọn: 2
Quay lại: [https://google.com](https://google.com)

Chọn: 4
Trang hiện tại: [https://google.com](https://google.com)
Lịch sử Back   : (trống)
Lịch sử Forward: [https://github.com](https://github.com)
```

### Bài 3 – Mô phỏng Function Call Stack
```text
=== BÀI 3: MÔ PHỎNG FUNCTION CALL STACK ===
1. Gọi hàm
2. Trả về từ hàm (kết thúc hàm)
3. Hiển thị Call Stack
4. Demo đệ quy tính giai thừa
0. Thoát
Chọn: 4
Nhập n (1-15): 4
-> Gọi hàm GiaiThua(n=4), sẽ trả về Main
-> Gọi hàm GiaiThua(n=3), sẽ trả về GiaiThua
-> Gọi hàm GiaiThua(n=2), sẽ trả về GiaiThua
-> Gọi hàm GiaiThua(n=1), sẽ trả về GiaiThua
=== CALL STACK (trên cùng là hàm đang chạy) ===
| GiaiThua(n=1)  -> trả về GiaiThua
| GiaiThua(n=2)  -> trả về GiaiThua
| GiaiThua(n=3)  -> trả về GiaiThua
| GiaiThua(n=4)  -> trả về Main
| Main()  -> trả về (hệ điều hành)
Độ sâu Stack: 5
GiaiThua(1) = 1
<- Hàm GiaiThua kết thúc, quay về GiaiThua
GiaiThua(2) = 2
<- Hàm GiaiThua kết thúc, quay về GiaiThua
GiaiThua(3) = 6
<- Hàm GiaiThua kết thúc, quay về GiaiThua
GiaiThua(4) = 24
<- Hàm GiaiThua kết thúc, quay về Main
Kết quả: 4! = 24
```

### Bài 4 – Mô phỏng hệ thống in ấn
```text
=== BÀI 4: MÔ PHỎNG HỆ THỐNG IN ẤN ===
1. Thêm yêu cầu in (Enqueue)
2. Xử lý yêu cầu in (Dequeue)
3. Hiển thị hàng đợi in
0. Thoát
Chọn: 1
Nhập tên tài liệu cần in: BaoCao_DSA.docx
Đã thêm yêu cầu in: BaoCao_DSA.docx

Chọn: 1
Nhập tên tài liệu cần in: Slide_Buoi03.pptx
Đã thêm yêu cầu in: Slide_Buoi03.pptx

Chọn: 2
Đang in: #1 - BaoCao_DSA.docx

Chọn: 3
Các yêu cầu đang chờ (1):
  1. #2 - Slide_Buoi03.pptx
```

### Bài 5 – Mô phỏng đường truyền dữ liệu
```text
=== BÀI 5: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===
1. Gửi gói tin
2. Nhận gói tin
3. Hiển thị các gói tin đang chờ
4. Bật/tắt lỗi và độ trễ đường truyền (hiện: TẮT)
0. Thoát
Chọn: 1
Nhập dữ liệu gói tin (chuỗi hoặc số): Packet_A
Đã gửi gói #1: Packet_A

Chọn: 2
Đã nhận gói #1: Packet_A
```

### Bài 6 – Quản lý hàng đợi tại Trung tâm Dịch vụ Khách hàng
```text
=== BÀI 6: QUẢN LÝ HÀNG ĐỢI TẠI TRUNG TÂM DỊCH VỤ KHÁCH HÀNG ===
1. Khách hàng đến (Enqueue)
2. Phục vụ khách hàng (Dequeue)
3. Hiển thị trạng thái hàng đợi
0. Thoát
Chọn: 1
Tên khách hàng: Nguyễn Văn A
Loại dịch vụ: 1. Giao dịch  2. Tư vấn  3. Khiếu nại
Chọn (mặc định 1): 1
Khách Nguyễn Văn A nhận số 1. Phía trước còn 0 khách.

Chọn: 2
Đang phục vụ: số 1 - Nguyễn Văn A (Giao dịch), đã chờ 5 giây.
```

### Bài 4 (Ôn tập) – Mô phỏng lịch sử trình duyệt web (`TH04.cs`)
```text
=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 1
Nhập URL: [https://utehy.edu.vn](https://utehy.edu.vn)
Đang truy cập: [https://utehy.edu.vn](https://utehy.edu.vn)

Chọn: 4
Trang hiện tại: [https://utehy.edu.vn](https://utehy.edu.vn)
```

### Bài 5 (Ôn tập) – Kiểm tra chuỗi ngoặc `( )` đúng (`TH05.cs`)
```text
=== BÀI 5: KIỂM TRA CHUỖI NGOẶC ( ) ĐÚNG ===
Ví dụ đúng: (())()(()) | Ví dụ sai: (()))(

Nhập chuỗi chỉ gồm ( và ) (Enter để thoát): (())()(())
=> Xâu đúng

Nhập chuỗi chỉ gồm ( và ) (Enter để thoát): (()))(
=> Xâu sai

Nhập chuỗi chỉ gồm ( và ) (Enter để thoát):
```

### Bài 6 (Ôn tập) – Mô phỏng hệ thống in (`TH06.cs`)
```text
=== BÀI 6: MÔ PHỎNG HỆ THỐNG IN ===
1. Thêm yêu cầu in
2. Xử lý yêu cầu in
3. Hiển thị danh sách hàng đợi
0. Thoát
Chọn: 1
Nhập tên tài liệu: DeCuong.pdf
Đã thêm vào hàng đợi: DeCuong.pdf

Chọn: 2
Đang in: DeCuong.pdf
```

### Bài 7 (Ôn tập) – Mô phỏng đường truyền dữ liệu (`TH07.cs`)
```text
=== BÀI 7: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===
1. Gửi dữ liệu
2. Nhận dữ liệu
3. Hiển thị dữ liệu trong hàng đợi
0. Thoát
Chọn: 1
Nhập gói dữ liệu (chuỗi ký tự hoặc số): 1010
Đã gửi: 1010

Chọn: 2
Đã nhận: 1010
```

### Bài 8 (Ôn tập) – Mô phỏng dịch vụ khách hàng (`TH08.cs`)
```text
=== BÀI 8: MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG ===
1. Thêm khách hàng
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: Trần Thị B
Đã thêm khách hàng: Trần Thị B

Chọn: 2
Đang phục vụ khách hàng: Trần Thị B
```

### Bài 9 (Ôn tập) – Tính giá trị biểu thức hậu tố (`TH09.cs`)
```text
=== BÀI 9: TÍNH GIÁ TRỊ BIỂU THỨC HẬU TỐ ===
Các phần tử cách nhau bởi dấu cách, toán tử: + - * /
Ví dụ: 3 4 2 * +  (tương ứng 3 + 4 * 2 = 11)

Nhập biểu thức hậu tố (Enter để thoát): 3 4 2 * +
Giá trị biểu thức = 11

Nhập biểu thức hậu tố (Enter để thoát):
```

### Bài 10 (Ôn tập) – Kiểm tra tính hợp lệ của biểu thức trung tố (`TH10.cs`)
```text
=== BÀI 10: KIỂM TRA TÍNH HỢP LỆ CỦA BIỂU THỨC TRUNG TỐ ===
Ví dụ hợp lệ: {[(1+2)*3]-4}/5 | Ví dụ sai: (1++2) hoặc [(1+2])

Nhập biểu thức (Enter để thoát): {[(1+2)*3]-4}/5
=> Biểu thức hợp lệ

Nhập biểu thức (Enter để thoát): (1++2)
=> Biểu thức không hợp lệ (Toán tử '+' sai vị trí (đầu biểu thức, sau toán tử hoặc sau ngoặc mở))

Nhập biểu thức (Enter để thoát):
```