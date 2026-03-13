namespace homework_project.Models
{
    public static class ProductRepository
    {
        private static List<Product> _products = new List<Product>
{
    new Product
    {
        Id = 1,
        Name = "Apple MacBook Air M2",
        Category = "Комп'ютери",
        Price = 52000,
        Stock = 7,
        Description = "Легкий та потужний ноутбук на процесорі Apple M2",
        CreatedAt = DateTime.Now.AddDays(-28)
    },

    new Product
    {
        Id = 2,
        Name = "iPhone 15 Pro",
        Category = "Телефони",
        Price = 48000,
        Stock = 15,
        Description = "Флагманський смартфон Apple з титановим корпусом",
        CreatedAt = DateTime.Now.AddDays(-22)
    },

    new Product
    {
        Id = 3,
        Name = "PlayStation 5",
        Category = "Електроніка",
        Price = 25000,
        Stock = 9,
        Description = "Ігрова консоль нового покоління від Sony",
        CreatedAt = DateTime.Now.AddDays(-19)
    },

    new Product
    {
        Id = 4,
        Name = "Samsung 4K Smart TV 55\"",
        Category = "Побутова техніка",
        Price = 21000,
        Stock = 6,
        Description = "55-дюймовий телевізор з підтримкою HDR та Smart TV",
        CreatedAt = DateTime.Now.AddDays(-14)
    },

    new Product
    {
        Id = 5,
        Name = "AirPods Pro 2",
        Category = "Аудіо",
        Price = 10500,
        Stock = 30,
        Description = "Бездротові навушники з активним шумозаглушенням",
        CreatedAt = DateTime.Now.AddDays(-10)
    },

    new Product
    {
        Id = 6,
        Name = "Logitech MX Master 3S",
        Category = "Комп'ютери",
        Price = 4200,
        Stock = 18,
        Description = "Преміальна бездротова миша для роботи",
        CreatedAt = DateTime.Now.AddDays(-7)
    },

    new Product
    {
        Id = 7,
        Name = "Nike Air Max 270",
        Category = "Одяг",
        Price = 5200,
        Stock = 25,
        Description = "Стильні та зручні кросівки для щоденного носіння",
        CreatedAt = DateTime.Now.AddDays(-6)
    },

    new Product
    {
        Id = 8,
        Name = "Кавомашина Philips LatteGo",
        Category = "Побутова техніка",
        Price = 16500,
        Stock = 4,
        Description = "Автоматична кавомашина з системою приготування латте",
        CreatedAt = DateTime.Now.AddDays(-3)
    }
};

        private static int _nextId = 6;

        public static List<Product> GetAll() => _products.ToList();

        public static Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public static List<Product> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return new List<Product>();
            return _products
                .Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public static void Add(Product product)
        {
            product.Id = _nextId++;
            product.CreatedAt = DateTime.Now;
            _products.Add(product);
        }

        public static bool Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return false;
            _products.Remove(product);
            return true;
        }
    }
}
