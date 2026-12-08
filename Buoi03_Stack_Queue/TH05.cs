using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Ôn tập - Bài 5: Kiểm tra chuỗi ngoặc ( ) đúng
    internal class TH05
    {
        static bool KiemTraXau(string s)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in s)
            {
                if (c == '(')
                {
                    stack.Push(c);                    // gặp '(' -> đưa vào Stack
                }
                else if (c == ')')
                {
                    if (stack.Count == 0) return false; // có ')' mà không có '(' tương ứng
                    stack.Pop();                        // lấy một '(' ra khỏi Stack
                }
                else
                {
                    return false;                       // ký tự khác -> xâu không đúng
                }
            }
            return stack.Count == 0; // Stack rỗng -> đúng, còn dư '(' -> sai
        }

        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("=== BÀI 5: KIỂM TRA CHUỖI NGOẶC ( ) ĐÚNG ===");
            Console.WriteLine("Ví dụ đúng: (())()(()) | Ví dụ sai: (()))(");

            while (true)
            {
                Console.Write("\nNhập chuỗi chỉ gồm ( và ) (Enter để thoát): ");
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) break;

                s = s.Trim();
                if (KiemTraXau(s)) Console.WriteLine("=> Xâu đúng");
                else Console.WriteLine("=> Xâu sai");
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
