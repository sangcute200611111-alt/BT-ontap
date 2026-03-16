using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProductManagement
{
    // BÀI 1: Tạo class Product
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public override string ToString() => $"{Id,-3} | {Name,-15} | {Price,-8} | {Category}";
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== BÀI 1: ĐÃ TẠO CLASS PRODUCT ===");

            // BÀI 2: Tạo và in danh sách 6 sản phẩm
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Máy tính", Price = 1500, Category = "Điện tử" },
                new Product { Id = 2, Name = "Chuột",    Price = 50,   Category = "Phụ kiện" },
                new Product { Id = 3, Name = "Bàn phím", Price = 80,   Category = "Phụ kiện" },
                new Product { Id = 4, Name = "Màn hình", Price = 450,  Category = "Điện tử" },
                new Product { Id = 5, Name = "Tai nghe", Price = 350,  Category = "Âm thanh" },
                new Product { Id = 6, Name = "Điện thoại", Price = 1100, Category = "Di động" }
            };

            Console.WriteLine("\n=== BÀI 2: DANH SÁCH 6 SẢN PHẨM ===");
            products.ForEach(p => Console.WriteLine(p));

            Console.WriteLine("\n=== BÀI 3: TRUY VẤN LINQ ===");

            Console.WriteLine("\n1. Giá > 500:");
            products.Where(p => p.Price > 500).ToList().ForEach(p => Console.WriteLine(p));

            Console.WriteLine("\n2. Sắp xếp giá tăng:");
            products.OrderBy(p => p.Price).ToList().ForEach(p => Console.WriteLine(p));

            Console.WriteLine("\n3. 3 sản phẩm rẻ nhất:");
            products.OrderBy(p => p.Price).Take(3).ToList().ForEach(p => Console.WriteLine(p));

            Console.Write("\n4. Nhập tên tìm kiếm: ");
            string key = Console.ReadLine()?.ToLower();
            var searchResult = products.Where(p => p.Name.ToLower().Contains(key)).ToList();
            if (searchResult.Any())
                searchResult.ForEach(p => Console.WriteLine(p));
            else
                Console.WriteLine("Không tìm thấy!");

            Console.WriteLine("\n=== BÀI 4: THỐNG KÊ ===");
            Console.WriteLine($"Tổng giá trị: {products.Sum(p => p.Price)}");
            Console.WriteLine($"Giá trung bình: {products.Average(p => p.Price):F2}");

            Console.ReadLine();
        }
    }
}