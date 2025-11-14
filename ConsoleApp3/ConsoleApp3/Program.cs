namespace ConsoleApp3;
/*public interface IPayment
{
    void Payment(double amount);
    string GetPaymentInfo();
    class CardPayment : IPayment
    {
        public void Payment(double amount)
        {
            Console.WriteLine($" kartla odenis {amount}");
        }
        public string GetPaymentInfo()
        {
            return " kartla odenis alindi";
        }

        public void Payment(int v)
        {
            throw new NotImplementedException();
        }
    }
    public class CashPayment : IPayment
    {
        public void Payment(double amount)
        {
            Console.WriteLine($"nagd odenis{amount}");
        }
        public string GetPaymentInfo()
        {
            return "nagd odenis olundu";
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {

            List<IPayment> payments = new List<IPayment>()
       {
        new CardPayment(),
        new CashPayment()
           };
            foreach (var p in payments)
            {
                p.Payment(50);
                Console.WriteLine(p.GetPaymentInfo());
            }
        }
    }
    
}*/
delegate bool ProductFilter(Product p);
public class Product
{
    public string Name { get; set; }
    public double Price { get; set; }

    public override string ToString()
    {
        return $"Adi {Name}, qiymeti {Price}";
    }
}
class ProductServis
{
    public static  List<Product> FilterProducts(List<Product> products, ProductFilter filter)
    {
        List<Product> result = new List<Product>();
        foreach (var p in products)
        {
            if (filter(p))
            {
                result.Add(p);
            }
        }
            return result;
    }
}
public  class Program
{
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>()
        {
        new Product { Name = "Esref", Price = 10 },
        new Product { Name = "Umud", Price = 20 },
        new Product { Name = "Ferid", Price = 30 },
        };
        var Service = new ProductServis();
        ProductFilter bahaliFilter = p => p.Price > 20;
        ProductFilter ucuzFilter = p => p.Price <= 10;
        ProductFilter ortaFilter = p => p.Price >10 && p.Price<=20;
        Console.WriteLine("bahali mallar");
        foreach (var p in ProductServis.FilterProducts(products, bahaliFilter))
        {
            Console.WriteLine(p);
        }
        Console.WriteLine("ucuz mallar");
        foreach (var p in ProductServis.FilterProducts(products, ucuzFilter)) {
            Console.WriteLine(p); }
        Console.WriteLine("Orta mallar");
        foreach (var p in ProductServis.FilterProducts(products, ortaFilter)) {
            Console.WriteLine(p); }
        }
    } 

