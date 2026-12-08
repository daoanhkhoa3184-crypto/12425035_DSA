# BUỔI 02 – DANH SÁCH

- **Họ tên:** ĐÀO ANH KHOA
- **MSV:** 12425035

## 1. Bài đã làm

### Bài tập áp dụng chương 4
- **Bài 1 (`Bai1.cs`):** Mảng một chiều — nhập mảng, xuất mảng, chèn phần tử `x` vào vị trí `k`.
- **Bài 2 (`Bai2.cs`):** Quản lý nhân viên — tính tổng thực lĩnh, tìm nhân viên lương cơ bản thấp nhất, đếm số nhân viên thưởng >= 1.200.000, sắp xếp theo phòng ban tăng dần và mã NV giảm dần, tăng lương cơ bản 5%.
- **Bài 3 (`Bai3.cs`):** Ma trận vuông — tính tổng các phần tử, tìm giá trị dương nhỏ nhất, tính tổng đường chéo phụ, kiểm tra đường chéo chính tăng dần.
- **Bài 4 (`Bai4.cs`):** Danh sách liên kết đơn cơ bản — nhập/xuất danh sách, đếm số lần xuất hiện của `x`, tìm phần tử dương nhỏ nhất, xóa phần tử `x`.
- **Bài 5 (`Bai5.cs`):** Danh sách liên kết đơn nâng cao — tìm max, tính tổng, đếm số nguyên tố, đếm số âm / số 0 / số dương, đếm `x`, tìm phần tử dương nhỏ nhất.

### Bài tập tự thực hành
- **TH07 (`TH07.cs`):** Quản lý nhiệt độ — tìm ngày cao nhất, thấp nhất và tính nhiệt độ trung bình.
- **TH08 (`TH08.cs`):** Thống kê từ — chuẩn hóa chuỗi, đếm tần suất xuất hiện và sắp xếp theo tần suất giảm dần.
- **TH09 (`TH09.cs`):** Xử lý số nguyên — lọc và in số nguyên tố, số chẵn, số hoàn hảo.
- **TH10 (`TH10.cs`):** Ma trận xoắn ốc — duyệt ma trận theo thứ tự xoắn ốc.
- **TH11 (`TH11.cs`):** Ma trận đặc biệt — kiểm tra ma trận đơn vị và ma trận đối xứng.
- **TH12 (`TH12.cs`):** Minesweeper — sinh mìn ngẫu nhiên và tính số mìn xung quanh từng ô.
- **TH13 (`TH13.cs`):** Đảo ngược danh sách liên kết — đảo chiều danh sách liên kết đơn.
- **TH14 (`TH14.cs`):** Gộp hai danh sách đã sắp xếp — gộp hai danh sách tăng dần thành một danh sách tăng dần.
- **TH15 (`TH15.cs`):** Phát hiện chu trình — kiểm tra danh sách liên kết có chu trình hay không.
- **TH16 (`TH16.cs`):** Lịch sử duyệt web — danh sách liên kết đôi hỗ trợ truy cập trang mới, Back, Forward, xem lịch sử.
- **TH17 (`TH17.cs`):** Playlist nhạc — danh sách liên kết đôi hỗ trợ thêm/xóa bài hát, Next, Previous, xem playlist.
- **TH18 (`TH18.cs`):** Hệ thống đặt hàng — danh sách liên kết đôi quản lý trạng thái đơn hàng (Chờ xử lý -> Đang giao -> Hoàn thành) và xem xuôi/ngược.

## 2. Cách chạy

Mở `Buoi02_DanhSach.slnx` hoặc `Buoi02_DanhSach.csproj` bằng Visual Studio, chạy chương trình (`Ctrl + F5`) và nhập số tương ứng trên menu console để chọn bài cần chạy.

## 3. Kết quả chạy

### Bài 1 – Mảng một chiều
```text
Nhập n: 4
a[0] = 10
a[1] = 20
a[2] = 30
a[3] = 40
Danh sách: 10 20 30 40
Nhập x cần chèn: 25
Nhập vị trí k (0 đến 4): 2
Danh sách sau khi chèn: 10 25 20 30 40
```

### Bài 2 – Quản lý nhân viên
```text
Danh sách nhân viên:
Mã    Họ tên              NS    Phòng       Lương CB      Thưởng    Thực lĩnh
NV01  Nguyễn Văn An       1995  Kế toán      8000000     1500000     9500000
NV02  Trần Thị Bình       1998  Nhân sự      7000000     1000000     8000000
NV03  Lê Văn Cường        1990  Kế toán      9000000     1200000    10200000
NV04  Phạm Thị Dung       1996  Kỹ thuật     7000000     2000000     9000000
NV05  Hoàng Văn Em        1992  Nhân sự     10000000      800000    10800000

a. Tổng thực lĩnh: 47500000

b. Nhân viên có lương cơ bản thấp nhất:
NV02  Trần Thị Bình       1998  Nhân sự      7000000     1000000     8000000
NV04  Phạm Thị Dung       1996  Kỹ thuật     7000000     2000000     9000000

c. Số nhân viên có thưởng >= 1.200.000: 3

d. Sắp xếp phòng ban tăng dần, mã NV giảm dần:
Mã    Họ tên              NS    Phòng       Lương CB      Thưởng    Thực lĩnh
NV03  Lê Văn Cường        1990  Kế toán      9000000     1200000    10200000
NV01  Nguyễn Văn An       1995  Kế toán      8000000     1500000     9500000
NV04  Phạm Thị Dung       1996  Kỹ thuật     7000000     2000000     9000000
NV05  Hoàng Văn Em        1992  Nhân sự     10000000      800000    10800000
NV02  Trần Thị Bình       1998  Nhân sự      7000000     1000000     8000000

e. Sau khi tăng lương cơ bản 5%:
Mã    Họ tên              NS    Phòng       Lương CB      Thưởng    Thực lĩnh
NV01  Nguyễn Văn An       1995  Kế toán      8400000     1500000     9900000
NV02  Trần Thị Bình       1998  Nhân sự      7350000     1000000     8350000
NV03  Lê Văn Cường        1990  Kế toán      9450000     1200000    10650000
NV04  Phạm Thị Dung       1996  Kỹ thuật     7350000     2000000     9350000
NV05  Hoàng Văn Em        1992  Nhân sự     10500000      800000    11300000
```

### Bài 3 – Ma trận vuông
```text
Nhập n (0 <= n < 100): 3
a[0,0] = 1
a[0,1] = -2
a[0,2] = 3
a[1,0] = 4
a[1,1] = 5
a[1,2] = 6
a[2,0] = 7
a[2,1] = 8
a[2,2] = 9

Ma trận:
    1   -2    3
    4    5    6
    7    8    9

a. Tổng các phần tử: 41
b. Giá trị dương nhỏ nhất: 1
c. Tổng đường chéo phụ: 15
d. Đường chéo chính tăng dần
```

### Bài 4 – Danh sách liên kết đơn cơ bản
```text
Nhập số phần tử n: 4
Phần tử 1 (số nguyên dương): 5
Phần tử 2 (số nguyên dương): 2
Phần tử 3 (số nguyên dương): 5
Phần tử 4 (số nguyên dương): 8
Danh sách: 5 2 5 8

a. Nhập x cần đếm: 5
Có 2 số bằng 5
b. Phần tử dương nhỏ nhất: 2
c. Nhập x cần xóa: 2
Đã xóa 2
Danh sách sau khi xóa: 5 5 8
```

### Bài 5 – Danh sách liên kết đơn nâng cao
```text
Nhập số phần tử n: 5
Phần tử 1: -3
Phần tử 2: 0
Phần tử 3: 2
Phần tử 4: 7
Phần tử 5: 2
Danh sách: -3 0 2 7 2

a. Phần tử lớn nhất: 7
b. Tổng các phần tử: 8
c. Số lượng số nguyên tố: 3
d. Số âm: 1, số 0: 1, số dương: 3
e. Nhập x cần đếm: 2
Có 2 số bằng 2
f. Phần tử dương nhỏ nhất: 2
```

### TH07 – Quản lý nhiệt độ
```text
Nhập số ngày n: 3
Nhiệt độ ngày 1: 28.5
Nhiệt độ ngày 2: 31.0
Nhiệt độ ngày 3: 27.5

Ngày cao nhất: ngày 2 (31°C)
Ngày thấp nhất: ngày 3 (27.5°C)
Nhiệt độ trung bình: 29.00°C
```

### TH08 – Thống kê từ
```text
Nhập chuỗi văn bản:
Hoc cau truc du lieu va giai thuat, hoc lap trinh C#

Từ                  Số lần
hoc                 2
ca                  1
cau                 1
chuoi               1
...
```
*(Lưu ý: với chuỗi đầu vào có ký tự tiếng Việt có dấu, kết quả phụ thuộc vào cách chuẩn hóa `char.IsLetterOrDigit` trên từng chuỗi nhập cụ thể).*

### TH09 – Xử lý số nguyên
```text
Nhập số phần tử n: 5
a[0] = 2
a[1] = 4
a[2] = 6
a[3] = 7
a[4] = 9

Số nguyên tố: 2 7
Số chẵn: 2 4 6
Số hoàn hảo: 6
```

### TH10 – Ma trận xoắn ốc
```text
Nhập số dòng m: 2
Nhập số cột n: 3
a[0,0] = 1
a[0,1] = 2
a[0,2] = 3
a[1,0] = 4
a[1,1] = 5
a[1,2] = 6

Ma trận:
    1    2    3
    4    5    6

Thứ tự xoắn ốc: 1 2 3 6 5 4
```

### TH11 – Ma trận đặc biệt
```text
Nhập cấp n của ma trận vuông: 2
a[0,0] = 1
a[0,1] = 0
a[1,0] = 0
a[1,1] = 1

Ma trận:
    1    0
    0    1

Đây là ma trận đơn vị
Đây là ma trận đối xứng
```

### TH12 – Minesweeper
```text
Nhập số dòng m: 3
Nhập số cột n: 3
Nhập số mìn k: 1

Bảng Minesweeper (* là mìn, . là ô không có mìn xung quanh):
1 1 .
1 * 1
1 1 .
```
*(Vị trí `*` được sinh ngẫu nhiên theo từng lần chạy).*

### TH13 – Đảo ngược danh sách liên kết
```text
Nhập số phần tử n: 4
Phần tử 1: 1
Phần tử 2: 2
Phần tử 3: 3
Phần tử 4: 4
Danh sách ban đầu: 1 2 3 4
Danh sách sau khi đảo ngược: 4 3 2 1
```

### TH14 – Gộp hai danh sách đã sắp xếp
```text
--- Danh sách 1 ---
Nhập số phần tử n: 2
Phần tử 1 (nhập tăng dần): 1
Phần tử 2 (nhập tăng dần): 5
--- Danh sách 2 ---
Nhập số phần tử n: 2
Phần tử 1 (nhập tăng dần): 2
Phần tử 2 (nhập tăng dần): 6

Danh sách 1: 1 5
Danh sách 2: 2 6
Danh sách sau khi gộp: 1 2 5 6
```

### TH15 – Phát hiện chu trình
```text
Nhập số phần tử n: 3
Phần tử 1: 10
Phần tử 2: 20
Phần tử 3: 30
Danh sách: 10 20 30
Nối nút cuối về nút thứ k (1 đến 3, nhập 0 nếu không tạo chu trình): 2

Danh sách CÓ chu trình
```

### TH16 – Lịch sử duyệt web
```text
--- TRÌNH DUYỆT ---
Trang hiện tại: (trống)
1. Truy cập trang mới
2. Back
3. Forward
4. Xem lịch sử
0. Quay lại menu chính
Chọn: 1
Nhập địa chỉ trang: google.com

--- TRÌNH DUYỆT ---
Trang hiện tại: google.com
```

### TH17 – Playlist nhạc
```text
--- PLAYLIST ---
Đang phát: (chưa có bài hát)
1. Thêm bài hát
2. Xóa bài hát
3. Next
4. Previous
5. Xem playlist
0. Quay lại menu chính
Chọn: 1
Tên bài hát: Bài 1
Ca sĩ: Ca sĩ A

--- PLAYLIST ---
Đang phát: Bài 1 - Ca sĩ A
```

### TH18 – Hệ thống đặt hàng
```text
--- QUẢN LÝ ĐƠN HÀNG ---
1. Thêm đơn hàng (Chờ xử lý)
2. Chuyển sang trạng thái tiếp theo
3. Quay lại trạng thái trước
4. Xem danh sách (cũ đến mới)
5. Xem danh sách (mới đến cũ)
0. Quay lại menu chính
Chọn: 1
Tên khách hàng: Nguyễn Văn A
Đã tạo đơn hàng mã 1
```