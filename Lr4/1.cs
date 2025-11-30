using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// Інтерфейс для пошуку
public interface ISearchable
{
    List<Product> SearchByPrice(decimal minPrice, decimal maxPrice);
    List<Product> SearchByCategory(string category);
    List<Product> SearchByRating(double minRating);
    List<Product> SearchByName(string name);
}

// Клас Товар
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public double Rating { get; set; }
    public int StockQuantity { get; set; }

    public Product(int id, string name, decimal price, string description, string category, double rating, int stockQuantity)
    {
        Id = id;
        Name = name;
        Price = price;
        Description = description;
        Category = category;
        Rating = rating;
        StockQuantity = stockQuantity;
    }

    public override string ToString()
    {
        return $"{Name} - {Price:C} | Категорія: {Category} | Рейтинг: {Rating:F1} | В наявності: {StockQuantity} шт.";
    }
}

// Клас Користувач
public class User
{
    public string Login { get; set; }
    private string Password { get; set; }
    public List<Order> PurchaseHistory { get; set; }

    public User(string login, string password)
    {
        Login = login;
        Password = password;
        PurchaseHistory = new List<Order>();
    }

    public bool CheckPassword(string password)
    {
        return Password == password;
    }

    public void ChangePassword(string oldPassword, string newPassword)
    {
        if (CheckPassword(oldPassword))
        {
            Password = newPassword;
            Console.WriteLine("Пароль успішно змінено!");
        }
        else
        {
            Console.WriteLine("Невірний старий пароль!");
        }
    }

    public void AddOrderToHistory(Order order)
    {
        PurchaseHistory.Add(order);
    }

    public void DisplayPurchaseHistory()
    {
        Console.WriteLine($"\nІсторія покупок користувача {Login}:");
        if (PurchaseHistory.Count == 0)
        {
            Console.WriteLine("Історія покупок порожня.");
            return;
        }

        foreach (var order in PurchaseHistory)
        {
            Console.WriteLine($"Замовлення #{order.OrderId} від {order.OrderDate:dd.MM.yyyy} - {order.TotalAmount:C} - {order.Status}");
        }
    }
}

// Статус замовлення
public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

// Деталь замовлення
public class OrderItem
{
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => Product.Price * Quantity;

    public OrderItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public override string ToString()
    {
        return $"{Product.Name} x {Quantity} = {TotalPrice:C}";
    }
}

// Клас Замовлення
public class Order
{
    private static int orderCounter = 1;

    public int OrderId { get; set; }
    public User User { get; set; }
    public List<OrderItem> Items { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }

    public Order(User user)
    {
        OrderId = orderCounter++;
        User = user;
        Items = new List<OrderItem>();
        TotalAmount = 0;
        Status = OrderStatus.Pending;
        OrderDate = DateTime.Now;
    }

    public void AddItem(Product product, int quantity)
    {
        if (product.StockQuantity >= quantity)
        {
            var existingItem = Items.FirstOrDefault(item => item.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                Items.Add(new OrderItem(product, quantity));
            }
            CalculateTotalAmount();
            Console.WriteLine($"Додано {product.Name} x {quantity} до замовлення");
        }
        else
        {
            Console.WriteLine($"Недостатня кількість товару {product.Name} на складі!");
        }
    }

    public void RemoveItem(int productId)
    {
        var item = Items.FirstOrDefault(i => i.Product.Id == productId);
        if (item != null)
        {
            Items.Remove(item);
            CalculateTotalAmount();
            Console.WriteLine($"Товар {item.Product.Name} видалено з замовлення");
        }
    }

    private void CalculateTotalAmount()
    {
        TotalAmount = Items.Sum(item => item.TotalPrice);
    }

    public void DisplayOrderDetails()
    {
        Console.WriteLine($"\nДеталі замовлення #{OrderId}:");
        Console.WriteLine($"Користувач: {User.Login}");
        Console.WriteLine($"Дата: {OrderDate:dd.MM.yyyy HH:mm}");
        Console.WriteLine($"Статус: {Status}");
        Console.WriteLine("Товари:");

        foreach (var item in Items)
        {
            Console.WriteLine($"  {item}");
        }

        Console.WriteLine($"Загальна сума: {TotalAmount:C}");
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        Console.WriteLine($"Статус замовлення #{OrderId} змінено на: {newStatus}");
    }
}

// Клас Магазин
public class Store : ISearchable
{
    public List<User> Users { get; set; }
    public List<Product> Products { get; set; }
    public List<Order> Orders { get; set; }
    private User currentUser;

    public Store()
    {
        Users = new List<User>();
        Products = new List<Product>();
        Orders = new List<Order>();
        currentUser = null;
        InitializeSampleData();
    }

    private void InitializeSampleData()
    {
        // Додавання тестових товарів
        Products.AddRange(new[]
        {
            new Product(1, "iPhone 14", 999.99m, "Смартфон від Apple", "Електроніка", 4.8, 10),
            new Product(2, "Samsung Galaxy S23", 899.99m, "Смартфон від Samsung", "Електроніка", 4.6, 15),
            new Product(3, "MacBook Pro", 2499.99m, "Ноутбук від Apple", "Електроніка", 4.9, 5),
            new Product(4, "Футболка чорна", 29.99m, "Бавовняна футболка", "Одяг", 4.2, 50),
            new Product(5, "Джинси", 79.99m, "Класичні джинси", "Одяг", 4.4, 30),
            new Product(6, "Книга 'Код Да Вінчі'", 15.99m, "Детективний роман", "Книги", 4.7, 25),
            new Product(7, "Навушники Sony", 199.99m, "Бездротові навушники", "Електроніка", 4.5, 20),
            new Product(8, "Кава Lavazza", 12.99m, "Італійська кава", "Продукти", 4.3, 100)
        });

        // Додавання тестових користувачів
        Users.Add(new User("admin", "admin123"));
        Users.Add(new User("user1", "password1"));
        Users.Add(new User("user2", "password2"));
    }

    // Реалізація інтерфейсу ISearchable
    public List<Product> SearchByPrice(decimal minPrice, decimal maxPrice)
    {
        return Products.Where(p => p.Price >= minPrice && p.Price <= maxPrice).ToList();
    }

    public List<Product> SearchByCategory(string category)
    {
        return Products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Product> SearchByRating(double minRating)
    {
        return Products.Where(p => p.Rating >= minRating).ToList();
    }

    public List<Product> SearchByName(string name)
    {
        return Products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    // Методи управління магазином
    public bool RegisterUser(string login, string password)
    {
        if (Users.Any(u => u.Login == login))
        {
            Console.WriteLine("Користувач з таким логіном вже існує!");
            return false;
        }

        Users.Add(new User(login, password));
        Console.WriteLine($"Користувач {login} успішно зареєстрований!");
        return true;
    }

    public bool Login(string login, string password)
    {
        var user = Users.FirstOrDefault(u => u.Login == login && u.CheckPassword(password));
        if (user != null)
        {
            currentUser = user;
            Console.WriteLine($"Вітаємо, {login}! Ви успішно ввійшли в систему.");
            return true;
        }

        Console.WriteLine("Невірний логін або пароль!");
        return false;
    }

    public void Logout()
    {
        if (currentUser != null)
        {
            Console.WriteLine($"До побачення, {currentUser.Login}!");
            currentUser = null;
        }
    }

    public void DisplayAllProducts()
    {
        Console.WriteLine("\n=== ВСІ ТОВАРИ ===");
        foreach (var product in Products)
        {
            Console.WriteLine($"{product.Id}. {product}");
        }
    }

    public void DisplayProducts(List<Product> products)
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Товари не знайдено.");
            return;
        }

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Id}. {product}");
        }
    }

    public Product GetProductById(int id)
    {
        return Products.FirstOrDefault(p => p.Id == id);
    }

    public Order CreateOrder()
    {
        if (currentUser == null)
        {
            Console.WriteLine("Будь ласка, увійдіть в систему для створення замовлення!");
            return null;
        }

        var order = new Order(currentUser);
        Orders.Add(order);
        Console.WriteLine($"Створено нове замовлення #{order.OrderId}");
        return order;
    }

    public void ProcessOrder(int orderId)
    {
        var order = Orders.FirstOrDefault(o => o.OrderId == orderId);
        if (order != null && order.Status == OrderStatus.Pending)
        {
            // Перевірка наявності товарів на складі
            foreach (var item in order.Items)
            {
                if (item.Product.StockQuantity < item.Quantity)
                {
                    Console.WriteLine($"Недостатня кількість товару {item.Product.Name} на складі!");
                    return;
                }
            }

            // Зменшення кількості товарів на складі
            foreach (var item in order.Items)
            {
                item.Product.StockQuantity -= item.Quantity;
            }

            order.UpdateStatus(OrderStatus.Confirmed);
            currentUser.AddOrderToHistory(order);
            Console.WriteLine($"Замовлення #{orderId} успішно оброблено!");
        }
        else
        {
            Console.WriteLine("Замовлення не знайдено або вже оброблено!");
        }
    }

    public void DisplayUserOrders()
    {
        if (currentUser == null)
        {
            Console.WriteLine("Будь ласка, увійдіть в систему!");
            return;
        }

        currentUser.DisplayPurchaseHistory();
    }

    public bool IsUserLoggedIn() => currentUser != null;
    public string GetCurrentUserName() => currentUser?.Login;
}

// Головний клас програми
class Program
{
    private static Store store = new Store();

    static void Main(string[] args)
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== СИСТЕМА ІНТЕРНЕТ-МАГАЗИНУ ===");
            ShowMainMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася критична помилка: {ex.Message}");
        }

        Console.WriteLine("\nДякуємо за використання нашої системи!");
        Console.ReadKey();
    }

    static void ShowMainMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
            Console.WriteLine("1. Вхід в систему");
            Console.WriteLine("2. Реєстрація");
            Console.WriteLine("3. Перегляд товарів");
            Console.WriteLine("4. Пошук товарів");
            Console.WriteLine("5. Вихід");

            if (store.IsUserLoggedIn())
            {
                Console.WriteLine($"\nУвійшли як: {store.GetCurrentUserName()}");
                Console.WriteLine("6. Створити замовлення");
                Console.WriteLine("7. Мої замовлення");
                Console.WriteLine("8. Вийти з системи");
            }

            Console.Write("Оберіть опцію: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    Register();
                    break;
                case "3":
                    DisplayProducts();
                    break;
                case "4":
                    SearchProducts();
                    break;
                case "5":
                    return;
                case "6" when store.IsUserLoggedIn():
                    CreateOrder();
                    break;
                case "7" when store.IsUserLoggedIn():
                    store.DisplayUserOrders();
                    break;
                case "8" when store.IsUserLoggedIn():
                    store.Logout();
                    break;
                default:
                    Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                    break;
            }
        }
    }

    static void Login()
    {
        Console.Write("Логін: ");
        string login = Console.ReadLine();
        Console.Write("Пароль: ");
        string password = Console.ReadLine();

        store.Login(login, password);
    }

    static void Register()
    {
        Console.Write("Введіть логін: ");
        string login = Console.ReadLine();
        Console.Write("Введіть пароль: ");
        string password = Console.ReadLine();

        store.RegisterUser(login, password);
    }

    static void DisplayProducts()
    {
        store.DisplayAllProducts();
    }

    static void SearchProducts()
    {
        Console.WriteLine("\n=== ПОШУК ТОВАРІВ ===");
        Console.WriteLine("1. Пошук за ціною");
        Console.WriteLine("2. Пошук за категорією");
        Console.WriteLine("3. Пошук за рейтингом");
        Console.WriteLine("4. Пошук за назвою");
        Console.Write("Оберіть тип пошуку: ");

        string choice = Console.ReadLine();
        List<Product> results = new List<Product>();

        switch (choice)
        {
            case "1":
                Console.Write("Мінімальна ціна: ");
                decimal minPrice = decimal.Parse(Console.ReadLine());
                Console.Write("Максимальна ціна: ");
                decimal maxPrice = decimal.Parse(Console.ReadLine());
                results = store.SearchByPrice(minPrice, maxPrice);
                break;
            case "2":
                Console.Write("Введіть категорію: ");
                string category = Console.ReadLine();
                results = store.SearchByCategory(category);
                break;
            case "3":
                Console.Write("Мінімальний рейтинг: ");
                double minRating = double.Parse(Console.ReadLine());
                results = store.SearchByRating(minRating);
                break;
            case "4":
                Console.Write("Введіть назву: ");
                string name = Console.ReadLine();
                results = store.SearchByName(name);
                break;
            default:
                Console.WriteLine("Невірний вибір!");
                return;
        }

        Console.WriteLine($"\nЗнайдено товарів: {results.Count}");
        store.DisplayProducts(results);
    }

    static void CreateOrder()
    {
        var order = store.CreateOrder();
        if (order == null) return;

        while (true)
        {
            Console.WriteLine("\n=== ДОДАВАННЯ ТОВАРІВ ДО ЗАМОВЛЕННЯ ===");
            store.DisplayAllProducts();
            Console.WriteLine("0. Завершити додавання товарів");

            Console.Write("Оберіть ID товару: ");
            if (!int.TryParse(Console.ReadLine(), out int productId) || productId == 0)
                break;

            var product = store.GetProductById(productId);
            if (product == null)
            {
                Console.WriteLine("Товар не знайдено!");
                continue;
            }

            Console.Write($"Введіть кількість (доступно: {product.StockQuantity}): ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Невірна кількість!");
                continue;
            }

            order.AddItem(product, quantity);
        }

        if (order.Items.Count > 0)
        {
            order.DisplayOrderDetails();
            Console.Write("\nПідтвердити замовлення? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                store.ProcessOrder(order.OrderId);
            }
        }
        else
        {
            Console.WriteLine("Замовлення порожнє і буде скасоване.");
        }
    }
}