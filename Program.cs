using System;

class Product
{
    public string Name = "";
    public decimal Price;
    public int Quantity;
    
}

class Program
{
    static List<Product> products = new();

     static Product? FindProduct(string name)
    {
        foreach (Product product in products)
        {
        if (product.Name.ToLower() == name.ToLower())
            {
                return product;
            }
        }

        return null;
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Update Stock");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Exit");

            Console.Write("Choose: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;

                case "2":
                    ViewProducts();
                    break;

                case "3":
                    UpdateStock();
                    break;

                case "4":
                    RemoveProduct();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }

    static void AddProduct()
    {
        Console.Write("Product name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Price: ");
        bool validPrice = decimal.TryParse(
            Console.ReadLine(), out decimal price);

        Console.Write("Quantity: ");
        bool validQuantity = int.TryParse(
            Console.ReadLine(), out int quantity);

        if (!validPrice || !validQuantity ||
            name == "" || price < 0 || quantity < 0)
        {
            Console.WriteLine("Invalid product details");
            return;
        }

        products.Add(new Product
        {
            Name = name,
            Price = price,
            Quantity = quantity
        });

        Console.WriteLine("Product added!");
    }

    static void ViewProducts()
    {
        foreach (Product product in products)
        {
            Console.WriteLine(
                $"{product.Name} - {product.Price} - {product.Quantity}");
        }
    }

    static void UpdateStock()
    {
        Console.Write("Product name: ");
        string name = Console.ReadLine() ?? "";

        Product? product = FindProduct(name);

        if (product == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        Console.Write("New quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        product.Quantity = quantity;

        Console.WriteLine("Stock updated!");
    }

    static void RemoveProduct()
    {
        Console.Write("Product name: ");
        string name = Console.ReadLine() ?? "";

        Product? product = FindProduct(name);

        if(product == null)
        {
            Console.WriteLine("Product not found");
            return;
        }
        products.Remove(product);
        Console.WriteLine("Product Removed");
    }
}
