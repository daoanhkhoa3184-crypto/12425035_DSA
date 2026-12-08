using System;
using System.Collections.Generic;
using System.Globalization;

namespace Buoi3_Stack_Queue
{
    // Ôn tập - Bài 9: Tính giá trị của biểu thức hậu tố
    internal class TH09
    {
        // Kiểm tra s có phải là một toán hạng (số) không
        static bool IsOperand(string s)
        {
            float f;
            return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out f);
        }

        static bool IsOperator(string s)
        {
            return s == "+" || s == "-" || s == "*" || s == "/";
        }

        // Tính giá trị biểu thức hậu tố, các phần tử cách nhau bởi dấu cách
        static bool TinhHauTo(string postfix, out float ketQua, out string loi)
        {
            ketQua = 0;
            loi = "";
            Stack<float> stack = new Stack<float>();
            IEnumerable<string> enumer = postfix.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string x in enumer)
            {
                if (IsOperand(x))
                {
                    // toán hạng -> đưa vào Stack
                    stack.Push(float.Parse(x, NumberStyles.Float, CultureInfo.InvariantCulture));
                }
                else if (IsOperator(x))
                {
                    if (stack.Count < 2) { loi = "Thiếu toán hạng cho toán tử '" + x + "'"; return false; }

                    float a = stack.Pop();   // phần tử lấy ra trước
                    float b = stack.Pop();   // phần tử lấy ra sau
                    float r = 0;
                    switch (x)
                    {
                        case "+": r = b + a; break;
                        case "-": r = b - a; break;
                        case "*": r = b * a; break;
                        case "/":
                            if (a == 0) { loi = "Chia cho 0"; return false; }
                            r = b / a;
                            break;
                    }
                    stack.Push(r);           // đưa kết quả vào lại Stack
                }
                else
                {
                    loi = "Phần tử không hợp lệ: '" + x + "'";
                    return false;
                }
            }

            if (stack.Count != 1) { loi = "Biểu thức hậu tố không hợp lệ (thừa hoặc thiếu phần tử)"; return false; }
            ketQua = stack.Pop();
            return true;
        }

        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("=== BÀI 9: TÍNH GIÁ TRỊ BIỂU THỨC HẬU TỐ ===");
            Console.WriteLine("Các phần tử cách nhau bởi dấu cách, toán tử: + - * /");
            Console.WriteLine("Ví dụ: 3 4 2 * +  (tương ứng 3 + 4 * 2 = 11)");

            while (true)
            {
                Console.Write("\nNhập biểu thức hậu tố (Enter để thoát): ");
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) break;

                float kq;
                string loi;
                if (TinhHauTo(s, out kq, out loi))
                    Console.WriteLine("Giá trị biểu thức = " + kq.ToString(CultureInfo.InvariantCulture));
                else
                    Console.WriteLine("Lỗi: " + loi);
            }
            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
