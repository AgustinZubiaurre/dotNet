using System;
using System.Reflection.Emit;

namespace CsBases.Fundamentals._06.Inyeccion_dependencias;

public class ProductManager
{
    private readonly ILabelService _labelService;

    public ProductManager(ILabelService labelService)
    {
        _labelService = labelService;
    }

    public void printLabel(Product product)
    {
        var label = _labelService.GenerateLabel(product);
        WriteLine(label);
    }
}
