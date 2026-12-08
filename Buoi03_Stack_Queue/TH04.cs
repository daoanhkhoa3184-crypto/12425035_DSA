using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Ôn tập - Bài 4: Mô phỏng lịch sử trình duyệt web (2 Stack)
    internal class TH04
    {
        static Stack<string> backStack = new Stack<string>();
        static Stack<string> forwardStack = new Stack<string>();
        static string currentPage = "";

        // Truy cập trang mới
        static void Visit(string url)
        {
            if (currentPage != "") backStack.Push(currentPage); // đưa trang hiện tại vào backStack
            currentPage = url;                                  // url là trang hiện tại mới
            forwardStack.Clear();                               // xóa rỗng forwardStack
            Console.WriteLine("Đang truy cập: " + currentPage);
        }

        // Quay lại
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

        // Tiến lên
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

        // Hiển thị trang hiện tại
        static void ShowCurrentPage()
        {
            if (currentPage == "") Console.WriteLine("Chưa truy cập trang nào.");
            else Console.WriteLine("Trang hiện tại: " + currentPage);
        }

        public static void Run()
        {
            backStack.Clear();
            forwardStack.Clear();
            currentPage = "";
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\n=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===");
                Console.WriteLine("1. Truy cập trang mới");
                Console.WriteLine("2. Quay lại");
                Console.WriteLine("3. Tiến lên");
                Console.WriteLine("4. Hiển thị trang hiện tại");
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
                    case "4": ShowCurrentPage(); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
