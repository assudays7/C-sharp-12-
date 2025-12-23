using System;

namespace classtask;

public class Shop : Product
{
    private List<Product> _products = new List<Product>();

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public void RemoveProduct(Product product)
    {
        _products.Remove(product);
    }

   public void PrintProductList()
    {
        foreach (var item in _products)
        {
            System.Console.WriteLine($"Name: {item.Name}, Price: {item.Price}");
        }
    }
}
