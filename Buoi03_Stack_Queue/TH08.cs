using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Ôn tập - Bài 8: Mô phỏng dịch vụ khách hàng (Queue)
    internal class TH08
    {
        static Queue<string> hangDoi = new Queue<string>();

        // Thêm khách hàng: nhập tên hoặc số thứ tự và đưa vào hàng đợi
        static void ThemKhachHang()
        {
            Console.Write("Nhập tên hoặc số thứ tự khách hàng: ");
            string kh = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(kh)) { Console.WriteLine("Không được để trống!"); return; }
            hangDoi.Enqueue(kh.Trim());
            Console.WriteLine("Đã thêm khách hàng: " + kh.Trim());
        }

        // Phục vụ khách hàng: lấy khách đầu hàng ra
        static void PhucVuKhachHang()
        {
            if (hangDoi.Count > 0)
                Console.WriteLine("Đang phục vụ khách hàng: " + hangDoi.Dequeue());
            else
                Console.WriteLine("Không có khách hàng nào trong hàng đợi!");
        }

        // Hiển thị danh sách khách hàng chờ
        static void HienThiDanhSachCho()
        {
            if (hangDoi.Count == 0) { Console.WriteLine("Hàng đợi trống."); return; }
            Console.WriteLine("Danh sách khách hàng đang chờ:");
            int stt = 1;
            foreach (string kh in hangDoi) Console.WriteLine("  " + (stt++) + ". " + kh);
        }

        public static void Run()
        {
            hangDoi.Clear();
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== BÀI 8: MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG ===");
                Console.WriteLine("1. Thêm khách hàng");
                Console.WriteLine("2. Phục vụ khách hàng");
                Console.WriteLine("3. Hiển thị danh sách khách hàng chờ");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1": ThemKhachHang(); break;
                    case "2": PhucVuKhachHang(); break;
                    case "3": HienThiDanhSachCho(); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
