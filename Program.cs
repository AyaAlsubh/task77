using System;
using System.Collections.Generic;
using System.IO;

namespace task7
{
    // =========================
    // Product Class
    // =========================
    class Product
    {
        //  Private Fields (Encapsulation)
        private string name;
        private double price;
        private int stock;

        //  Properties مع تحقق (Validation)
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value >= 0)
                    price = value;
                else
                    Console.WriteLine(" Price cannot be negative");
            }
        }

        public int Stock
        {
            get { return stock; }
            set
            {
                if (value >= 0)
                    stock = value;
                else
                    Console.WriteLine(" Stock cannot be negative");
            }
        }

        //  Constructor
        public Product(string name, double price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
        }

        //  Sell Method
        public void Sell(int quantity)
        {
            if (quantity <= stock)
            {
                stock -= quantity;
                Console.WriteLine($" Sold {quantity} of {name}");
            }
            else
            {
                Console.WriteLine($" Not enough stock for {name}");
            }
        }

        //  Restock Method
        public void Restock(int quantity)
        {
            if (quantity > 0)
            {
                stock += quantity;
                Console.WriteLine($"Restocked {quantity} of {name}");
            }
        }

        //  عرض تفاصيل المنتج
        public void Display()
        {
            Console.WriteLine($"Name: {name}, Price: {price}, Stock: {stock}");
        }

        // تحويل البيانات لنص للحفظ في ملف
        public string ToFileString()
        {
            return $"Name: {name}, Price: {price}, Stock: {stock}";
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            //  إنشاء 3 منتجات
            Product p1 = new Product("Laptop", 800, 10);
            Product p2 = new Product("Phone", 500, 20);
            Product p3 = new Product("Headphones", 100, 15);

            //  عمليات بيع وتخزين
            p1.Sell(2);        // بيع 2
            p2.Restock(5);     // زيادة المخزون
            p3.Sell(20);       // خطأ (أكثر من المخزون)

            Console.WriteLine("\n--- Product Details ---");

            //  عرض المنتجات
            p1.Display();
            p2.Display();
            p3.Display();

            // اسم الملف
            string filePath = "products.txt";

            //  قائمة المنتجات
            List<Product> products = new List<Product> { p1, p2, p3 };

            //  كتابة البيانات في الملف
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var product in products)
                {
                    writer.WriteLine(product.ToFileString());
                }
            }

            Console.WriteLine("\n Data saved to file");

            //  قراءة البيانات من الملف
            Console.WriteLine("\n--- Reading from file ---");

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            else
            {
                Console.WriteLine(" File not found");
            }
        }
    }
}