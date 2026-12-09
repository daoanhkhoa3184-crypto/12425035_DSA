// các kết quả của bài 

=== BÀI 1: THÁP HÀ NỘI ===
Nhập số đĩa n của bài toán Tháp Hà Nội (khuyên dùng n <= 15 để tránh chạy lâu): 3
Trường hợp cơ sở: T(1) = 1 (1 đĩa cần 1 bước chuyển).
Hệ thức truy hồi: T(n) = 2*T(n-1) + 1 -> T(3) = 7 bước.
Độ phức tạp thời gian: O(2^n), Theta(2^n), Omega(2^n).
Các bước di chuyển đĩa (từ cọc A sang cọc C, trung gian B):
  Chuyển đĩa 1 từ A -> C
  Chuyển đĩa 2 từ A -> B
  Chuyển đĩa 1 từ C -> B
  Chuyển đĩa 3 từ A -> C
  Chuyển đĩa 1 từ B -> A
  Chuyển đĩa 2 từ B -> C
  Chuyển đĩa 1 từ A -> C
Thực nghiệm đếm được: 7 bước | Thời gian chạy: 0.0884 ms

=== BÀI 2: TÌM KIẾM NHỊ PHÂN ===
Hệ thức truy hồi Binary Search: T(n) = T(n/2) + 1, T(1) = 1.
Độ phức tạp lý thuyết: Tốt nhất O(1) | Trung bình & Xấu nhất Theta(log n), O(log n), Omega(1).
Mảng n = 1000000, tìm giá trị 1999998:
  1. Tuyến tính O(n): vị trí 999999 | 1.4947 ms
  2. Nhị phân lặp O(log n): vị trí 999999 | 0.0654 ms
  3. Nhị phân đệ quy O(log n): vị trí 999999 | 0.0573 ms

=== BÀI 3: KIỂM TRA SỐ NGUYÊN TỐ ===
Nhập số nguyên dương n cần kiểm tra nguyên tố: 10
Kết quả kiểm tra 10: Không phải số nguyên tố
  1. Duyệt 2..n-1 [O(n)]: False | 0.1351 ms
  2. Duyệt 2..sqrt(n) [O(sqrt(n))]: False | 0.0884 ms
  3. Bước nhảy 6k+-1 [O(sqrt(n)) tối ưu]: False | 0.0838 ms

=== BÀI 4: LIỆT KÊ SỐ HOÀN HẢO ===
Nhập số nguyên dương N để liệt kê các số hoàn hảo < N: 10
Các số hoàn hảo nhỏ hơn 10: 6
  1. Giải thuật cơ bản [O(N^2)]: 0.1606 ms
  2. Giải thuật cải tiến duyệt đến căn [O(N*sqrt(N))]: 0.1250 ms

=== BÀI 5: SỐ FIBONACCI THỨ N ===
Nhập số nguyên dương n (F0 = 0, F1 = 1, khuyên dùng n <= 35 cho đệ quy thường): 10
Số Fibonacci thứ 10 là: 55
  1. Đệ quy trực tiếp [O(2^n)]: 55 | 0.1415 ms
  2. Vòng lặp [O(n), space O(1)]: 55 | 0.0575 ms
  3. Đệ quy có nhớ Memoization [O(n), space O(n)]: 55 | 0.0675 ms
  4. Lũy thừa ma trận [O(log n)]: 55 | 0.3198 ms

=== BÀI 6: SẮP XẾP DÃY SỐ THỰC ===
Nhập số lượng phần tử thực n (khuyên dùng 5..20 để in dãy, hoặc số lớn để đo thời gian): 10
Dãy số thực ban đầu: 36.76  58.57  47.64  99.56  32.17  21.55  9.04  23.99  33.92  42.53
Dãy tăng dần (Merge Sort): 9.04  21.55  23.99  32.17  33.92  36.76  42.53  47.64  58.57  99.56
So sánh thời gian chạy sắp xếp tăng dần:
  1. Bubble Sort [O(n^2)]: 0.1257 ms
  2. Selection Sort [O(n^2)]: 0.0809 ms
  3. Insertion Sort [O(n^2)]: 0.0581 ms
  4. Quick Sort [TB O(n log n)]: 0.1010 ms
  5. Merge Sort [Ổn định O(n log n)]: 0.1937 ms

C:\Users\ASUS TUF\Downloads\chuong2_phantichgiaithuat\bin\Debug\chuong2_phantichgiaithuat.exe (process 12644) exited with code 0 (0x0).
To automatically close the console when debugging stops, enable Tools->Options->Debugging->Automatically close the console when debugging stops.
Press any key to close this window . . .
