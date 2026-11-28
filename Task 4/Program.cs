using System;
using System.Text;

namespace Task_4_1
{
    struct Product
    {
        public string Name;
        public decimal Price;
        public int Quantity;

        public Product(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    class Customer
    {
        public int CardNumber { get; }
        public decimal Money { get; private set; }
        public int ItemsBought { get; private set; }
        public decimal MoneySpent { get; private set; }

        public Customer(Random rnd)
        {
            CardNumber = rnd.Next(1, 1001);
            Money = rnd.Next(1000, 10001);
            ItemsBought = 0;
            MoneySpent = 0;
        }

        public void Buy(decimal price)
        {
            Money -= price;
            MoneySpent += price;
            ItemsBought++;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Картка №{CardNumber,-4} | Баланс: {Money,6} грн | Куплено товарів: {ItemsBought,2} | Витрачено: {MoneySpent,6} грн");
        }
    }

    class Shop
    {
        private Product[] products;
        public decimal Profit { get; private set; }

        public Shop(Random rnd)
        {
            Profit = 0;
            products = new Product[]
            {
                new Product("Ноутбук", 8500, rnd.Next(1, 4)),
                new Product("Смартфон", 5200, rnd.Next(2, 5)),
                new Product("Навушники", 1200, rnd.Next(3, 8)),
                new Product("Клавіатура", 950, rnd.Next(3, 7)),
                new Product("Мишка", 600, rnd.Next(4, 10)),
                new Product("Флешка 64GB", 350, rnd.Next(5, 12))
            };
        }

        public void PrintInventory(string title)
        {
            Console.WriteLine($"\n {title} ");
            foreach (Product p in products)
            {
                Console.WriteLine($"{p.Name,-15} | Ціна: {p.Price,5} грн | Залишок: {p.Quantity} шт.");
            }
        }

        public void RunSimulation(Customer[] customers, Random rnd)
        {
            Console.WriteLine("\n ПРОЦЕС ПОКУПОК ");
            bool anyPurchaseMade;

            do
            {
                anyPurchaseMade = false;

                foreach (Customer customer in customers)
                {
                    int[] affordableIndices = GetAffordableProductIndices(customer.Money);

                    if (affordableIndices.Length > 0)
                    {
                        int randomChoice = affordableIndices[rnd.Next(affordableIndices.Length)];

                        products[randomChoice].Quantity--;
                        decimal price = products[randomChoice].Price;

                        customer.Buy(price);
                        Profit += price;

                        Console.WriteLine($"Покупець (картка №{customer.CardNumber}) купив «{products[randomChoice].Name}» за {price} грн. Залишок грошей: {customer.Money} грн.");
                        anyPurchaseMade = true;
                    }
                }
            } while (anyPurchaseMade);
        }

        private int[] GetAffordableProductIndices(decimal budget)
        {
            int count = 0;
            for (int i = 0; i < products.Length; i++)
            {
                if (products[i].Quantity > 0 && products[i].Price <= budget)
                {
                    count++;
                }
            }

            int[] indices = new int[count];
            int pos = 0;
            for (int i = 0; i < products.Length; i++)
            {
                if (products[i].Quantity > 0 && products[i].Price <= budget)
                {
                    indices[pos++] = i;
                }
            }
            return indices;
        }

        public void PrintStatistics(Customer[] customers)
        {
            Console.WriteLine("\n ПІДСУМКИ РОБОТИ МАГАЗИНУ ");
            Console.WriteLine($"Загальний прибуток магазину: {Profit} грн");

            if (customers.Length == 0) return;

            Customer maxItemsCustomer = customers[0];
            Customer maxSpentCustomer = customers[0];

            foreach (Customer c in customers)
            {
                if (c.ItemsBought > maxItemsCustomer.ItemsBought)
                {
                    maxItemsCustomer = c;
                }
                if (c.MoneySpent > maxSpentCustomer.MoneySpent)
                {
                    maxSpentCustomer = c;
                }
            }

            Console.WriteLine($"Найбільше товарів купив покупець із карткою №{maxItemsCustomer.CardNumber} ({maxItemsCustomer.ItemsBought} шт.)");
            Console.WriteLine($"Найбільше грошей витратив покупець із карткою №{maxSpentCustomer.CardNumber} ({maxSpentCustomer.MoneySpent} грн)");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Random rnd = new Random();

            Console.Write("Введіть кількість покупців у магазині: ");
            int customerCount;
            while (!int.TryParse(Console.ReadLine(), out customerCount) || customerCount <= 0)
            {
                Console.Write("Помилка! Введіть ціле додатне число: ");
            }

            Customer[] customers = new Customer[customerCount];
            Console.WriteLine("\n ПОЧАТКОВИЙ СТАН ПОКУПЦІВ ");
            for (int i = 0; i < customers.Length; i++)
            {
                customers[i] = new Customer(rnd);
                customers[i].PrintInfo();
            }

            Shop shop = new Shop(rnd);
            shop.PrintInventory("ТОВАРИ НА ПОЧАТКУ ДНЯ");

            shop.RunSimulation(customers, rnd);

            shop.PrintInventory("ЗАЛИШКИ ТОВАРІВ У МАГАЗИНІ");
            Console.WriteLine("\n ФІНАЛЬНИЙ СТАН ПОКУПЦІВ ");
            foreach (Customer c in customers)
            {
                c.PrintInfo();
            }

            shop.PrintStatistics(customers);
            Console.ReadKey();
        }
    }
}

