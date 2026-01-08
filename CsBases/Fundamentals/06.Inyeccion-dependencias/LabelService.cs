using System;

namespace CsBases.Fundamentals._06.Inyeccion_dependencias;

public class LabelService : ILabelService
{
    public string GenerateLabel(Product product)
    {
        return $"Product name: {product.Name}, Precio: {product.Price}, Code: {product.GetType().Name}--{product.GetHashCode()}";
    }
}
