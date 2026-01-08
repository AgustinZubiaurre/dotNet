using System;
using System.Diagnostics;

namespace CsBases.Fundamentals;

public class Product : IProduct
{
    public int Id { get; set; }
    public String Name { get; set; }
    public decimal Price { get; set; }
    public bool IsAvaiable { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UniqueCode { get; set; }

    public Product(string name, decimal price)
    {
        Name= name;
        Price = price;
        CreatedAt = DateTime.Now;
        UniqueCode = Guid.NewGuid()
        ;
    }

    public void ApplyDiscount(decimal percentaje)
    {
        var discountAmount = Price * (percentaje/100);
        Price = Price - discountAmount;
    }

    public virtual string GetDescription()
    {
        return $"{Name} - {Price:C}";
    }
}

class ServiceProduct : Product
{
    public int DurationDays { get; set; }

    public ServiceProduct(String name, decimal price, int duration):base (name, price)
    {
        DurationDays = duration;
    }

    public override string GetDescription()
    {
        return $"{base.GetDescription()} - Duracion: {DurationDays} dias";
    }
}

