using System;
using System.Linq;
using EfCategoriesWpfApp.Data;
using EfCategoriesWpfApp.Models;

namespace EfCategoriesWpfApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            using var db = new AppDbContext();

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Показати всі категорії");
                Console.WriteLine("2. Додати категорію");
                Console.WriteLine("3. Видалити категорію");
                Console.WriteLine("4. Знайти категорію");
                Console.WriteLine("5. Оновити категорію");
                Console.WriteLine("6. Додати новий продукт");
                Console.WriteLine("7. Редагувати продукт");
                Console.WriteLine("0. Вихід");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var categories = db.Categories.ToList();
                        foreach (var c in categories)
                            Console.WriteLine($"{c.Id}: {c.Name} - {c.Description}");
                        break;

                    case "2":
                        Console.Write("Назва категорії: ");
                        var name = Console.ReadLine();
                        Console.Write("Опис: ");
                        var desc = Console.ReadLine();
                        db.Categories.Add(new Category { Name = name, Description = desc });
                        db.SaveChanges();
                        Console.WriteLine("Категорію додано!");
                        break;

                    case "3":
                        Console.Write("ID для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out int delId))
                        {
                            var del = db.Categories.Find(delId);
                            if (del != null) { db.Categories.Remove(del); db.SaveChanges(); Console.WriteLine("Категорію видалено!"); }
                            else Console.WriteLine("Категорію не знайдено!");
                        }
                        break;

                    case "4":
                        Console.WriteLine("1 - Пошук по ID");
                        Console.WriteLine("2 - Пошук по імені");
                        var searchType = Console.ReadLine();
                        if (searchType == "1")
                        {
                            Console.Write("ID: ");
                            if (int.TryParse(Console.ReadLine(), out int id))
                            {
                                var cat = db.Categories.Find(id);
                                if (cat != null) Console.WriteLine($"{cat.Name} - {cat.Description}");
                                else Console.WriteLine("Не знайдено!");
                            }
                        }
                        else
                        {
                            Console.Write("Назва: ");
                            var searchName = Console.ReadLine();
                            var result = db.Categories.Where(c => c.Name.Contains(searchName)).ToList();
                            foreach (var c in result) Console.WriteLine($"{c.Id}: {c.Name}");
                            if (!result.Any()) Console.WriteLine("Не знайдено!");
                        }
                        break;

                    case "5":
                        Console.Write("ID категорії для оновлення: ");
                        if (int.TryParse(Console.ReadLine(), out int updId))
                        {
                            var upd = db.Categories.Find(updId);
                            if (upd != null)
                            {
                                Console.Write($"Нова назва ({upd.Name}): ");
                                var newName = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(newName)) upd.Name = newName;

                                Console.Write($"Новий опис ({upd.Description}): ");
                                var newDesc = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(newDesc)) upd.Description = newDesc;

                                db.SaveChanges();
                                Console.WriteLine("Категорію оновлено!");
                            }
                            else Console.WriteLine("Категорію не знайдено!");
                        }
                        break;

                    case "6":
                        Console.Write("Назва продукту: ");
                        var prodName = Console.ReadLine();
                        Console.Write("Опис продукту: ");
                        var prodDesc = Console.ReadLine();
                        Console.Write("Ціна: ");
                        decimal prodPrice;
                        while (!decimal.TryParse(Console.ReadLine(), out prodPrice))
                            Console.Write("Введіть число для ціни: ");

                        var cats = db.Categories.ToList();
                        if (!cats.Any()) { Console.WriteLine("Спершу додайте категорію!"); break; }

                        Console.WriteLine("Виберіть категорію за ID:");
                        foreach (var c in cats) Console.WriteLine($"{c.Id}: {c.Name}");
                        int catId;
                        while (!int.TryParse(Console.ReadLine(), out catId) || !cats.Any(c => c.Id == catId))
                            Console.Write("Введіть правильний ID категорії: ");

                        db.Products.Add(new Product
                        {
                            Name = prodName,
                            Description = prodDesc,
                            Price = prodPrice,
                            CategoryId = catId
                        });
                        db.SaveChanges();
                        Console.WriteLine("Продукт додано!");
                        break;

                    case "7":
                        Console.Write("ID продукту для редагування: ");
                        if (int.TryParse(Console.ReadLine(), out int prodId))
                        {
                            var prod = db.Products.Find(prodId);
                            if (prod != null)
                            {
                                Console.Write($"Нова назва ({prod.Name}): ");
                                var newName = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(newName)) prod.Name = newName;

                                Console.Write($"Новий опис ({prod.Description}): ");
                                var newDesc = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(newDesc)) prod.Description = newDesc;

                                Console.Write($"Нова ціна ({prod.Price}): ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal newPrice)) prod.Price = newPrice;

                                db.SaveChanges();
                                Console.WriteLine("Продукт оновлено!");
                            }
                            else Console.WriteLine("Продукт не знайдено!");
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний пункт меню!");
                        break;
                }
            }
        }
    }
}