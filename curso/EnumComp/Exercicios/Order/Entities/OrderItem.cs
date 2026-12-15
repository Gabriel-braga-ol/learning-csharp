namespace ConsoleApp1.EnumComp.Exercicios.Order.Entities;

public class OrderItem
{
    public int Quantity { get; set; }
    public double Price { get; set; }
    public Product Product { get; set; }
    
    public OrderItem()
    {
        
    }
    
    public OrderItem(int quantity, double price, Product product)
    {
        Quantity = quantity;
        Price = price;
        Product = product;
    }
    
    public double SubTotal()
    {
        return Quantity * Price;
    }
    
    public override string ToString()
    {
        return $"Product: {Product.Name}, Quantity: {Quantity}, " +
               $"Price: ${Price.ToString("F2")}, Subtotal: ${SubTotal().ToString("F2")}";
    }
}