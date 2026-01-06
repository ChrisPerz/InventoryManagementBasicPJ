
public class Program
{
    private static Dictionary<int, Product> products = new Dictionary<int, Product>();
    private static int nextId = 1;
    public static void Main(string[] args)
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("Select an option:");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Update Product");
            Console.WriteLine("3. View Products");
            Console.WriteLine("4. Remove Products");
            Console.WriteLine("5. Exit");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    UpdateProduct();
                    break;
                case "3":
                    ViewProducts();
                    break;
                case "4":
                    RemoveProduct();
                    break;
                case "5":
                    Console.WriteLine("Exiting...");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            } 
        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public static void AddProduct()
    {
        Console.Write("Enter product name: ");
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        Console.Write("Enter product price: ");
        if (!decimal.TryParse(Console.ReadLine(), out var price))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Enter product quantity: ");
        if (!int.TryParse(Console.ReadLine(), out var quantity))
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        var id = nextId++;
        var product = new Product { Id = id, Name = name, Price = price, Quantity = quantity };
        products.Add(id, product);
        Console.WriteLine($"Product added with ID: {id}");
    }

    public static void UpdateProduct()
    {
        Console.Write("Enter product ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        if (products.TryGetValue(id, out var product))
        {
            Console.Write("Enter new product name (leave empty to keep current): ");
            var name = Console.ReadLine();
            Console.Write("Enter new product price (leave empty to keep current): ");
            var priceInput = Console.ReadLine();
            Console.Write("Enter new product quantity (leave empty to keep current): ");
            var quantityInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name))
                product.Name = name.Trim();

            if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out var price))
                product.Price = price;

            if (!string.IsNullOrWhiteSpace(quantityInput) && int.TryParse(quantityInput, out var quantity))
                product.Quantity = quantity;

            Console.WriteLine("Product updated.");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }

    public static void ViewProducts()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("No products available.");
            return;
        }

        foreach (var product in products)
        {
            Console.WriteLine($"ID: {product.Key}, Name: {product.Value.Name}, Price: {product.Value.Price}, Quantity: {product.Value.Quantity}");
        }
    }

    public static void RemoveProduct()
    {
        Console.Write("Enter product ID to remove: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        if (products.Remove(id))
        {
            Console.WriteLine("Product removed.");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }
}
