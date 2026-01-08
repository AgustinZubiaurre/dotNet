using System;

namespace CsBases.Fundamentals;

public class ProductRepository
{
    public async Task<Product> getProduct(int id)
    {
        WriteLine("Esperando...");
        Task.Delay(1500);
        return new Product ("aux",500);
    }
}
