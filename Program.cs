using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Reflection.Emit;

namespace ECommerce_System
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Product> Products { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public ICollection<Order> Orders { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
    }

    public class OrderDetail
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
    }

    public class ECommerceContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseInMemoryDatabase("ECommerceDB");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderDetail>()
                .HasKey(od => new { od.OrderId, od.ProductId });
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ECommerceContext();

            var category = new Category { Name = "Electronics" };
            var product = new Product { Name = "Laptop", Price = 1200, Category = category };
            var customer = new Customer { Name = "Haidy", Email = "haidy@email.com" };
            var order = new Order { Customer = customer, OrderDate = DateTime.Now };

            var orderDetail = new OrderDetail { Order = order, Product = product, Quantity = 1 };

            context.Add(orderDetail);
            context.SaveChanges();

            foreach (var o in context.Orders
                                     .Include(o => o.Customer)
                                     .Include(o => o.OrderDetails)
                                     .ThenInclude(od => od.Product))
            {
                Console.WriteLine($"{o.Customer.Name} ordered:");
                foreach (var detail in o.OrderDetails)
                {
                    Console.WriteLine($" - {detail.Product.Name} (x{detail.Quantity}) at {detail.Product.Price}$");
                }
            }
        }
    }
}

