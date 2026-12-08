using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Ôn tập - Bài 7: Mô phỏng đường truyền dữ liệu (Queue)
    internal class TH07
    {
        static Queue<string> duongTruyen = new Queue<string>();

        // Gửi dữ liệu: nhập gói dữ liệu và đưa vào hàng đợi
        static void GuiDuLieu()
        {
            Console.Write("Nhập gói dữ liệu (chuỗi ký tự hoặc số): ");
            string goi = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(goi)) { Console.WriteLine("Gói dữ liệu không được để trống!"); return; }
            duongTruyen.Enqueue(goi.Trim());
            Console.WriteLine("Đã gửi: " + goi.Trim());
        }

        // Nhận dữ liệu: lấy gói đầu tiên ra khỏi hàng đợi
        static void NhanDuLieu()
        {
            if (duongTruyen.Count > 0)
                Console.WriteLine("Đã nhận: " + duongTruyen.Dequeue());
            else
                Console.WriteLine("Không có dữ liệu để nhận!");
        }

        // Hiển thị dữ liệu còn trong hàng đợi
        static void HienThiDuLieu()
        {
            if (duongTruyen.Count == 0) { Console.WriteLine("Hàng đợi trống."); return; }
            Console.WriteLine("Các gói dữ liệu còn trong hàng đợi:");
            int stt = 1;
            foreach (string goi in duongTruyen) Console.WriteLine("  " + (stt++) + ". " + goi);
        }

        public static void Run()
        {
            duongTruyen.Clear();
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== BÀI 7: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===");
                Console.WriteLine("1. Gửi dữ liệu");
                Console.WriteLine("2. Nhận dữ liệu");
                Console.WriteLine("3. Hiển thị dữ liệu trong hàng đợi");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1": GuiDuLieu(); break;
                    case "2": NhanDuLieu(); break;
                    case "3": HienThiDuLieu(); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
