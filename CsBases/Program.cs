// See https://aka.ms/new-console-template for more information
using System.Threading.Tasks;
using CsBases.Fundamentals;
using CsBases.Fundamentals._05_PatronAdaptador;
using CsBases.Fundamentals._06.Inyeccion_dependencias;

class Program
{
    static async Task Main()
    {
      
        /*var laptop = new Product("Laptop", 500);
        WriteLine(laptop.GetDescription());
        var laptopService = new ServiceProduct("Service Laptop", 150, 30);
        WriteLine(laptopService.GetDescription());

        var product = new Product("Teclado", 300);
        var poductDto = ProductAdapter.ToDto(product);
        WriteLine($"{poductDto.Name} - {poductDto.Price:C}, {poductDto.Code}");
*/
        //dependencies

        ILabelService servicio = new LabelService();
        var manager = new ProductManager(servicio);
        var monitor = new Product("Monitor", 1500);
        var adaptador = new ServiceProduct("Cablerio del monitor", 20, 360);
        //manager.printLabel(monitor);
        //manager.printLabel(adaptador);

        var firstProduct = await new ProductRepository().getProduct(1);
        WriteLine($"Nombre: {firstProduct.Name}, Precio: {firstProduct.Price} ");
    }
    
}