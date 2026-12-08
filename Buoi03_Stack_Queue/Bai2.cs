using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Bài 2: Mô phỏng lịch sử trình duyệt web (Back / Forward) bằng hai Stack
    internal class Bai2
    {
        static Stack<string> backStack = new Stack<string>();
        static Stack<string> forwardStack = new Stack<string>();
        static string currentPage = "";

        static void Visit(string url)
        {
            if (currentPage != "") backStack.Push(currentPage); // trang cũ vào Back
            currentPage = url;
            forwardStack.Clear();                               // trang mới -> xóa Forward
            Console.WriteLine("Đang truy cập: " + currentPage);
        }

        static void Back()
        {
            if (backStack.Count > 0)
            {
                forwardStack.Push(currentPage);
                currentPage = backStack.Pop();
                Console.WriteLine("Quay lại: " + currentPage);
            }
            else Console.WriteLine("Không thể quay lại!");
        }

        static void Forward()
        {
            if (forwardStack.Count > 0)
            {
                backStack.Push(currentPage);
                currentPage = forwardStack.Pop();
                Console.WriteLine("Tiến lên: " + currentPage);
            }
            else Console.WriteLine("Không thể tiến lên!");
        }

        static void HienThi()
        {
            if (currentPage == "") Console.WriteLine("Chưa truy cập trang nào.");
            else Console.WriteLine("Trang hiện tại: " + currentPage);
            Console.WriteLine("Lịch sử Back   : " + (backStack.Count == 0 ? "(trống)" : string.Join(" | ", backStack)));
            Console.WriteLine("Lịch sử Forward: " + (forwardStack.Count == 0 ? "(trống)" : string.Join(" | ", forwardStack)));
        }

        public static void Run()
        {
            backStack.Clear();
            forwardStack.Clear();
            currentPage = "";
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== BÀI 2: MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT WEB ===");
                Console.WriteLine("1. Truy cập trang mới");
                Console.WriteLine("2. Quay lại (Back)");
                Console.WriteLine("3. Tiến lên (Forward)");
                Console.WriteLine("4. Hiển thị trang hiện tại và lịch sử");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();
                if (chon == "0") break;

                switch (chon)
                {
                    case "1":
                        Console.Write("Nhập URL: ");
                        string url = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(url)) Console.WriteLine("URL không được để trống!");
                        else Visit(url.Trim());
                        break;
                    case "2": Back(); break;
                    case "3": Forward(); break;
                    case "4": HienThi(); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
