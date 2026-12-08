using System;
using System.Collections.Generic;

namespace Buoi3_Stack_Queue
{
    // Bài 1: Kiểm tra tính đúng đắn của biểu thức toán học (ngoặc (), [], {})
    internal class Bai1
    {
        static bool KhopNgoac(char mo, char dong)
        {
            return (mo == '(' && dong == ')') ||
                   (mo == '[' && dong == ']') ||
                   (mo == '{' && dong == '}');
        }

        static bool KiemTraNgoac(string bieuThuc)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in bieuThuc)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c); // ngoặc mở -> đẩy vào Stack
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;          // đóng mà chưa có mở
                    char mo = stack.Pop();
                    if (!KhopNgoac(mo, c)) return false;         // sai loại ngoặc
                }
            }
            return stack.Count == 0; // Stack rỗng -> hợp lệ
        }

        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("=== BÀI 1: KIỂM TRA TÍNH ĐÚNG ĐẮN CỦA BIỂU THỨC ===");
            while (true)
            {
                Console.Write("\nNhập biểu thức (Enter để thoát): ");
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) break;

                if (KiemTraNgoac(s)) Console.WriteLine("=> Biểu thức hợp lệ");
                else Console.WriteLine("=> Biểu thức không hợp lệ");
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
