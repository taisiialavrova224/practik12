using System;

namespace PracticalWork12
{
    
    public class Car
    {
        private int speed;

        public int Speed
        {
            get => speed;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("cкорость не может быть отрицательной!");
                    return;
                }
                if (value > 300)
                {
                    Console.WriteLine("cкорость не может превышать 300!");
                    return;
                }
                speed = value;
            }
        }

        public string Model { get; set; } = "unknown";

        public Car(string model, int speed)
        {
            Model = model;
            Speed = speed;
        }

        public void Drive()
        {
            Console.WriteLine($"{Model} едет со скоростью {Speed} км/ч.");
        }
    }

   
    public class Phone
    {
        private int battery;

        public int BatteryLevel
        {
            get => battery;
            set
            {
                if (value < 0)
                {
                    battery = 0;
                    return;
                }
                if (value > 100)
                {
                    Console.WriteLine("заряд не может превышать 100!");
                    return;
                }
                battery = value;
            }
        }

        public string Brand { get; init; }

        public Phone(string brand, int initialCharge)
        {
            Brand = brand;
            BatteryLevel = initialCharge;
        }

        public void Use()
        {
            BatteryLevel -= 10;
            Console.WriteLine($"{Brand}: заряд {BatteryLevel}%.");
        }
    }

   
    public class Book
    {
        private string title = "";

        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Название не может быть пустым!");
                    return;
                }
                title = value;
            }
        }

        public int Pages { get; set; } = 1;

        public bool IsLong => Pages > 300;

        public Book(string bookTitle)
        {
            Title = bookTitle;
        }

        public void Info()
        {
            string longText = IsLong ? "да" : "нет";
            Console.WriteLine($"Книга: {Title}, страниц: {Pages}, длинная: {longText}");
        }
    }

    
    public class Player
    {
        private int level;
        private int health;

        public int Level
        {
            get => level;
            set
            {
                if (value < 1 || value > 100)
                {
                    Console.WriteLine("Уровень должен быть от 1 до 100!");
                    return;
                }
                level = value;
            }
        }

        public int Health
        {
            get => health;
            set
            {
                if (value < 0)
                {
                    health = 0;
                    return;
                }
                if (value > 100)
                {
                    health = 100;
                    return;
                }
                health = value;
            }
        }

        public string Name { get; init; }

        public bool IsAlive => Health > 0;

        public Player(string name, int playerLevel, int playerHealth)
        {
            Name = name;
            Level = playerLevel;
            Health = playerHealth;
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            string aliveStatus = IsAlive ? "да" : "нет";
            Console.WriteLine($"Игрок: {Name}, уровень: {Level}, здоровье: {Health}, жив: {aliveStatus}");
        }
    }

    
    public class Product
    {
        private decimal price;
        private decimal discount;

        public decimal Price
        {
            get => price;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Цена не может быть отрицательной!");
                    return;
                }
                price = value;
            }
        }

        public decimal Discount
        {
            get => discount;
            set
            {
                if (value < 0)
                {
                    discount = 0;
                    return;
                }
                if (value > 100)
                {
                    discount = 100;
                    return;
                }
                discount = value;
            }
        }

        public decimal FinalPrice => Price * (1 - Discount / 100);

        public string Name { get; set; } = "Без названия";

        public Product(decimal productPrice, decimal productDiscount)
        {
            Price = productPrice;
            Discount = productDiscount;
        }

        public void Show()
        {
            Console.WriteLine($"{Name}: {FinalPrice:F0} (скидка {Discount}%)");
        }
    }

    
    
        static void TestCar()
        {
            Console.WriteLine(" ТЕСТ 1: КЛАСС CAR ");

            var car = new Car("BMW", 150);
            car.Drive();

            
            Console.WriteLine("\nПопытка установить скорость 400 км/ч:");
            car.Speed = 400;

            
            Console.WriteLine("Попытка установить скорость -50 км/ч:");
            car.Speed = -50;

            
            Console.WriteLine("\nТекущее состояние машины:");
            car.Drive();
            Console.WriteLine();
        }

       
        static void TestPhone()
        {
            Console.WriteLine(" КЛАСС PHONE ");

            var phone = new Phone("Iphone", 80);

            Console.WriteLine("Использование телефона 3 раза:");
            for (int i = 0; i < 3; i++)
            {
                phone.Use();
            }

         
            Console.WriteLine("\nПопытка установить заряд 150%:");
            phone.BatteryLevel = 150;

            Console.WriteLine($"Текущий заряд: {phone.BatteryLevel}%");
            Console.WriteLine();
        }

        
        static void TestBook()
        {
            Console.WriteLine(" КЛАСС BOOK ");

            
            var warAndPeace = new Book("Война и мир");
            warAndPeace.Pages = 1200;
            warAndPeace.Info();

            
            var shortHistory = new Book("Краткая история");
            shortHistory.Info();

            
            Console.WriteLine("\nПопытка установить пустое название:");
            shortHistory.Title = "";
            shortHistory.Info();
            Console.WriteLine();
        }

       
        static void TestPlayer()
        {
            Console.WriteLine(" КЛАСС PLAYER");

            var player = new Player("Максим", 5, 70);

            Console.WriteLine("Последовательное нанесение урона:");
            player.TakeDamage(30);
            player.TakeDamage(40);
            player.TakeDamage(50);

          
            Console.WriteLine("\nПопытка установить уровень 0:");
            player.Level = 0;

            Console.WriteLine($"Текущий уровень: {player.Level}");
            Console.WriteLine();
        }

       
        static void TestProduct()
        {
            Console.WriteLine("  КЛАСС PRODUCT ");

            var laptop = new Product(1000, 20);
            laptop.Name = "Ноутбук";
            laptop.Show();

         
            Console.WriteLine("\nИзменение скидки на 10%:");
            laptop.Discount = 10;
            laptop.Show();

            
            Console.WriteLine("\nПопытка установить цену -100:");
            laptop.Price = -100;
            laptop.Show();
            Console.WriteLine();
        }
    }
}