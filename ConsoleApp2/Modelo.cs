using System;
using System.Collections.Generic;
using System.Text;

namespace Taller1
{
    public class Modelo
    {
       public interface IProducto
       {
           decimal CalculateValue();
       }

       public abstract class Producto
       {
           protected int Id;
           protected string Name;
           protected decimal Price;
           protected decimal Tax;
           public Producto(int id, string name, decimal price)
           {
               Id = id;
               Name = name;
               Price = price;
               Tax = 0.19m;
           }
           public abstract decimal CalculateValue();

           public override string ToString()
           {
               return $"{Id} {Name}";
           }
        }
       public class ProductoEstatico : Producto
       {
           public ProductoEstatico(int id, string name, decimal price)
               : base(id, name, price) { }

           public override decimal CalculateValue()
           {
               return Price + (Price * Tax);
           }

           public override string ToString()
           {
               return $"""
                                {base.ToString()}
                               Price......: {Price:C}
                               Tax........: {Tax:P}
                               Value......: {CalculateValue():C}
                       """;
           }
       }
       public class ProductoVar : Producto
       {
           private string Measurement;
           private decimal Quantity;

           public ProductoVar(int id, string name, decimal price,
               string measurement, decimal quantity)
               : base(id, name, price)
           {
               Measurement = measurement;
               Quantity = quantity;
           }

           public override decimal CalculateValue()
           {
               decimal subtotal = Price * Quantity;
               return subtotal + (subtotal * Tax);
           }

           public override string ToString()
           {
               return $"""
                                {base.ToString()}
                               Measurement.: {Measurement}
                               Quantity...: {Quantity}
                               Price......: {Price:C}
                               Tax........: {Tax:P}
                               Value......: {CalculateValue():C}
                       """;
           }
       }
       public class CompositeProduct : Producto
       {
           private List<Producto> Productos;
           private decimal Discount;

           public CompositeProduct(int id, string name, decimal discount)
               : base(id, name, 0)
           {
               Productos = new List<Producto>();
               Discount = discount;
           }

           public void AddProduct(Producto product)
           {
               Productos.Add(product);
           }

           public override decimal CalculateValue()
           {
               decimal total = Productos.Sum(p => p.CalculateValue());
               return total - (total * Discount);
           }

           public override string ToString()
           {
               string names = string.Join(", ", Productos.Select(p => p.ToString().Split('\n')[0]));

               return $"""
                                {base.ToString()}
                               Products...: {names}
                               Discount..: {Discount:P}
                               Value......: {CalculateValue():C}
                       """;
           }
       }
       public class Invoice
       {
           private List<Producto> _productos;

           public Invoice()
           {
               _productos = new List<Producto>();
           }

           public void AddProducto(Producto product)
           {
               _productos.Add(product);
           }

           public decimal Total()
           {
               return _productos.Sum(p => p.CalculateValue());
           }

           public override string ToString()
           {
               string text = "-----------------------------------\n";
               foreach (var p in _productos)
                   text += p + "\n";

               text += "===================================\n";
               text += $"TOTAL: {Total():C}\n";
               return text;
           }
       }
       class Program
       {
           static void Main()
           {
               var p111 = new ProductoEstatico(111, "Botella de vino Cabernet Sauvignon", 85000);
               var p222 = new ProductoEstatico(222, "Bolsa de Maní salado La especial", 9500);
               var p333 = new ProductoEstatico(333, "Barra de chocolate Hershey's grande", 20000);

               var p444 = new ProductoVar(444, "Uvas chilenas", 13000, "Kilo", 2.5m);
               var p555 = new ProductoVar(555, "Queso cheddar", 50000, "Kilo", 0.5m);

               var invoice1 = new Invoice();
               invoice1.AddProducto(p111);
               invoice1.AddProducto(p222);
               invoice1.AddProducto(p333);
               invoice1.AddProducto(p444);
               invoice1.AddProducto(p555);

               Console.WriteLine("Factura #1");
               Console.WriteLine(invoice1);

               var ancheta = new CompositeProduct(666, "Ancheta", 0.12m);
               ancheta.AddProduct(p111);
               ancheta.AddProduct(p222);
               ancheta.AddProduct(p555);

               var invoice2 = new Invoice();
               invoice2.AddProducto(ancheta);
               invoice2.AddProducto(p333);
               invoice2.AddProducto(p444);

               Console.WriteLine("Factura #2");
               Console.WriteLine(invoice2);
           }
       }


    }
}
