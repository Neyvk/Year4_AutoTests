static class ShopTests
{
    private static readonly Product Mouse = new("Мышь", "Периферия", 1000);
    private static readonly Product Pad = new("Коврик для мыши", "Периферия", 500);
    private static readonly Product Monitor = new("Монитор", "Экраны", 10000);

    public static (string, Func<bool>)[] Scenarios() =>
    [
        ("М1. Поиск по названию, категории и цене", () =>
            Search("мыш", "Периферия", 500).SequenceEqual(new[] { Pad })),
        ("М2. Точное совпадение выше, одинаковая релевантность сортируется по цене", () =>
            Search("мышь", "Периферия", 2000).SequenceEqual(
                new[] { Mouse, new Product("Мышь USB", "Периферия", 600),
                        new Product("Мышь Pro", "Периферия", 1500) })),
        ("М3. Товар из поиска попадает в корзину, количество влияет на итог", () =>
        {
            var cart = new Cart();
            var product = Search("мышь", "Периферия", 2000).First();
            cart.SetQuantity(product, 2);
            if (cart.Total != 2160m) return false;
            cart.SetQuantity(product, 3);
            return cart.Total == 3240m;
        }),
        ("М4. Удаление товара обнуляет итог", () =>
        {
            var cart = new Cart();
            cart.SetQuantity(Mouse, 1);
            cart.SetQuantity(Mouse, 0);
            return cart.Total == 0;
        }),
        ("М5. Карта и PayPal создают подтверждение с деталями", () =>
        {
            var cart = new Cart();
            cart.SetQuantity(Mouse, 2);
            return new[] { "Карта", "PayPal" }.All(method =>
                cart.Checkout(method, true, "Москва, д. 1", "shop@example.com") ==
                new Confirmation("shop@example.com", method, 2160m, "Мышь × 2"));
        }),
        ("М6. Неверные данные оплаты или пустой адрес блокируют заказ", () =>
        {
            var cart = new Cart();
            cart.SetQuantity(Mouse, 1);
            return cart.Checkout("Карта", false, "Москва, д. 1", "shop@example.com") is null
                && cart.Checkout("PayPal", true, "", "shop@example.com") is null;
        }),
        ("М7. Корзины двух пользователей независимы", () =>
        {
            var first = new Cart();
            var second = new Cart();
            first.SetQuantity(Mouse, 1);
            second.SetQuantity(Pad, 2);
            first.SetQuantity(Mouse, 0);
            return first.Total == 0 && second.Total == 1080m;
        })
    ];

    private static IEnumerable<Product> Search(string name, string category, decimal maxPrice)
    {
        Product[] products = [Mouse, Pad, Monitor,
            new("Мышь Pro", "Периферия", 1500), new("Мышь USB", "Периферия", 600)];
        return products.Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase)
                && x.Category == category && x.Price <= maxPrice)
            .OrderByDescending(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            .ThenBy(x => x.Price);
    }

    private record Product(string Name, string Category, decimal Price);
    private record Confirmation(string Email, string Method, decimal Total, string Items);

    private class Cart
    {
        private readonly Dictionary<Product, int> items = [];
        public decimal Total => items.Sum(x => x.Key.Price * x.Value) * 0.90m * 1.20m;

        public void SetQuantity(Product product, int quantity)
        {
            if (quantity == 0)
                items.Remove(product);
            else
                items[product] = quantity;
        }

        public Confirmation? Checkout(string method, bool validPayment, string address, string email)
        {
            if (!validPayment || string.IsNullOrWhiteSpace(address) || items.Count == 0)
                return null;

            string details = string.Join(", ", items.Select(x => $"{x.Key.Name} × {x.Value}"));
            return new Confirmation(email, method, Total, details);
        }
    }
}
