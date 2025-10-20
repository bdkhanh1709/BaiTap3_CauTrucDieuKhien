using System;
using System.Runtime.InteropServices;
using System.Text;
class Program
{
    static void Main(string[] args)
    {

        // Bài 1: Nhập vào số nguyên và kiểm tra xem có chia hết cho 3 không?
        int number;
        while (true)
        {
            Console.Write("Nhập vào số nguyên: ");
            string? songuyen = Console.ReadLine();
            if (int.TryParse(songuyen, out number))
            {
                break;
            }
            else
            {
                Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
            }
        }
        if (number % 3 == 0)
        {
            Console.WriteLine("{0} chia hết cho 3!", number);
        }
        else
        {
            Console.WriteLine("{0} không chia hết cho 3!", number);
        }



        //Bài 2: Nhập vào số nguyên dương n, hiển thị bảng cửu chương từ 1 đến n ra màn hình.
        //int songuyenduong;
        //while (true)
        //{
        //    Console.Write("Nhập số nguyên dương: ");
        //    string? songuyen = Console.ReadLine();
        //    if (int.TryParse(songuyen, out songuyenduong))
        //    {
        //        if (songuyenduong > 0)
        //        {
        //            break;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Số nguyên dương là số lớn hơn 0!");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}
        //for (int i = 1; i <= songuyenduong; i++)
        //{
        //    for (int j = 1; j <= 10; j++)
        //    {
        //        Console.WriteLine("{0} x {1} = {2}", i, j, i * j);
        //    }
        //}

        //Bài 3: Nhập vào số nguyên dương từ n từ bàn phím, tính tổng giai thừa từ 1 đến n và hiển thị kết quả ra màn hình.
        //int songuyenduong;
        //while (true)
        //{
        //    Console.Write("Nhập số nguyên dương: ");
        //    string? songuyen = Console.ReadLine();
        //    if (int.TryParse(songuyen, out songuyenduong))
        //    {
        //        if (songuyenduong > 0)
        //        {
        //            break;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Số nguyên dương là số lớn hơn 0!");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}
        //int sum = 0, giaithua = 1;
        //for (int i = 1; i <= songuyenduong; i++)
        //{
        //    giaithua = giaithua * i;
        //    sum = sum + giaithua;
        //}
        //Console.WriteLine("Tổng giai thừa đến {0} = {1}", songuyenduong, sum);

        //Bài 4: Viết chương trình nhập vào số nguyên từ bàn phím, kiểm tra xem số đó có phải là số chính phương hay không.
        //Hiển thị kết quả đạt được ra màn hình.
        //int number;
        //while (true)
        //{
        //    Console.Write("Nhập số nguyên: ");
        //    string? songuyen = Console.ReadLine();
        //    if (int.TryParse(songuyen, out number))
        //    {
        //        break;
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}
        //double sqrt = Math.Sqrt(number);
        //if (sqrt == (int)sqrt)
        //{
        //    Console.WriteLine("{0} là số chính phương.", number);
        //}
        //else
        //{
        //    Console.WriteLine("{0} không phải là số chính phương.", number);
        //}

        //Bài 5: Viết chương trình nhập vào tháng bất kỳ từ bàn phím, hiển thị số ngày có trong tháng ra màn hình.
        //int month;
        //while (true)
        //{
        //    Console.Write("Nhập tháng: ");
        //    string? input = Console.ReadLine();
        //    if (int.TryParse(input, out month))
        //    {
        //        if(month > 0 && month < 13)
        //        {
        //            break;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Chọn tháng từ 1 đến 12!");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}
        //switch(month)
        //{
        //    case 1: case 3: case 5: case 7: case 8: case 10: case 12: 
        //    Console.WriteLine("Tháng {0} có 31 ngày.", month); break;

        //    case 4: case 6: case 9: case 11:
        //        Console.WriteLine("Tháng {0} có 30 ngày.", month); break;

        //    default:
        //        while (true)
        //        {
        //            int year;
        //            Console.Write("Nhập năm: ");
        //            string? songuyen = Console.ReadLine();
        //            if (int.TryParse(songuyen, out year))
        //            {
        //                if (year != 0)                   
        //                {
        //                    if ((year % 400 == 0) || (year % 4 == 0 && year % 100 != 0))
        //                        Console.WriteLine("Tháng 2 năm {0} có 29 ngày (năm nhuận)",year);
        //                    else
        //                        Console.WriteLine("Tháng 2 năm {0} có 28 ngày (năm thường)", year);
        //                    break;
        //                }
        //                else
        //                {
        //                    Console.WriteLine("Không có năm 0");
        //                }
        //            }
        //            else
        //            {
        //                Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //            }
        //        }
        //        break;
        //}


        //Bài 6: Viết chương trình nhập vào số nguyên n, tính tổng S theo công thức sau và hiển thị kết quả ra màn hình.
        //                                          𝑆 = 1 + 2^2 + 3^3 + 4^4 +⋯+ 𝑛^𝑛
        //int number;
        //while (true)
        //{
        //    Console.Write("Nhập số nguyên dương: ");
        //    string? songuyenduong = Console.ReadLine();
        //    if (int.TryParse(songuyenduong, out number))
        //    {
        //        if (number > 0)
        //        {
        //            break;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Số nguyên dương phải lớn hơn 0!");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}
        //int luythua = 0, sum = 0;
        //for (int i = 1; i <= number; i++)
        //{
        //    luythua = i * i;
        //    sum = sum + luythua;
        //}
        //Console.WriteLine("S = {0}", sum);

        //Bài 7: Viết chương trình nhập vào số nguyên n,
        //tính tổng các số lẽ từ 1 đến n và hiển thị kết quả ra màn hình.
        //int number;
        //while (true)
        //{
        //    Console.Write("Nhập số nguyên dương: ");
        //    string? songuyenduong = Console.ReadLine();
        //    if (int.TryParse(songuyenduong, out number))
        //    {
        //        if (number > 0)
        //        {
        //            break;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Số nguyên dương phải lớn hơn 0!");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}
        //int sum = 0;
        //for(int i = 1; i <= number; i++)
        //{
        //    if(i % 2 != 0)
        //    {
        //        sum = sum + i;
        //    }
        //}
        //Console.WriteLine("Tổng của các số lẻ đến {0} = {1}", number, sum);

        //Bài 8: Nhập vào số nguyên dương n, hiển thị ra màn hình các số nguyên tố từ 1 đến n.
        //int number;
        //while(true)
        //{
        //    Console.Write("Nhập số nguyên: ");
        //    string? songuyen = Console.ReadLine();
        //    if(int.TryParse(songuyen, out number))
        //    {
        //        if(number <= 1)
        //        {
        //            Console.WriteLine("Số âm, 0, 1 không phải là số nguyên tố. \nHãy nhập một số lớn hơn 1");
        //        }
        //        else
        //        {
        //            break;
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}
        //Console.Write("Các số nguyên tố từ 1 đến {0} là: ", number);
        //for (int n = 2; n <= number; n++)
        //{
        //    bool isPrime = true;
        //    for (int i = 2; i <= Math.Sqrt(n); i++)
        //    {
        //        if (n % i == 0)
        //        {
        //            isPrime = false;
        //            break;
        //        }
        //    }
        //    if (isPrime)
        //        Console.Write("{0} ", n);
        //}


        //Bài 9: Viết chương trình nhập vào số hàng n, vẽ tam giác * với số hàng tương ứng.
        //int n, choice;
        //while (true)
        //{
        //    Console.Write("Nhập số hàng (n > 0): ");
        //    if (int.TryParse(Console.ReadLine(), out n) && n > 0)
        //        break;
        //    Console.WriteLine("Giá trị không hợp lệ, vui lòng nhập lại!");
        //}
        //Console.WriteLine("Chọn loại tam giác muốn in:");
        //Console.WriteLine("1. Tam giác vuông");
        //Console.WriteLine("2. Tam giác đều");
        //Console.WriteLine("3. Tam giác vuông ngược");
        //Console.WriteLine("4. Tam giác đều ngược");
        //Console.Write("Lựa chọn của bạn: ");
        //if (!int.TryParse(Console.ReadLine(), out choice))
        //{
        //    Console.WriteLine("Lựa chọn không hợp lệ!");
        //    return;
        //}
        //Console.WriteLine();
        //switch (choice)
        //{
        //    case 1:
        //        // Tam giác vuông
        //        for (int i = 1; i <= n; i++)
        //        {
        //            for (int j = 1; j <= i; j++)
        //                Console.Write("*");
        //            Console.WriteLine();
        //        }
        //        break;

        //    case 2:
        //        // Tam giác đều
        //        for (int i = 1; i <= n; i++)
        //        {
        //            for (int j = i; j < n; j++)
        //                Console.Write(" ");
        //            for (int k = 1; k <= (2 * i - 1); k++)
        //                Console.Write("*");
        //            Console.WriteLine();
        //        }
        //        break;

        //    case 3:
        //        // Tam giác vuông ngược
        //        for (int i = n; i >= 1; i--)
        //        {
        //            for (int j = 1; j <= i; j++)
        //                Console.Write("*");
        //            Console.WriteLine();
        //        }
        //        break;

        //    case 4:
        //        // Tam giác đều ngược
        //        for (int i = n; i >= 1; i--)
        //        {
        //            for (int j = n; j > i; j--)
        //                Console.Write(" ");
        //            for (int k = 1; k <= (2 * i - 1); k++)
        //                Console.Write("*");
        //            Console.WriteLine();
        //        }
        //        break;

        //    default:
        //        Console.WriteLine("Lựa chọn không hợp lệ!");
        //        break;
        //}

        //Console.WriteLine("\nHoàn thành!");


        //Bài 10: Nhập vào số nguyên dương n, tính toán và hiển thị dãy Fibonacci ra màn hình.
        //int n;
        //while (true)
        //{
        //    Console.Write("Nhập số phần tử của dãy Fibonacci (n > 0): ");
        //    string? input = Console.ReadLine();

        //    if (int.TryParse(input, out n))
        //    {
        //        if (n > 0)
        //            break;
        //        else
        //            Console.WriteLine("Vui lòng nhập số nguyên dương lớn hơn 0!");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập lại.");
        //    }
        //}

        //// Khởi tạo 2 số đầu tiên
        //int a = 0, b = 1;

        //Console.WriteLine("\nDãy Fibonacci gồm {0} phần tử là:", n);
        //for (int i = 1; i <= n; i++)
        //{
        //    Console.Write(a + " ");
        //    int temp = a + b; 
        //    a = b;            
        //    b = temp;         
        //}
    }
}
