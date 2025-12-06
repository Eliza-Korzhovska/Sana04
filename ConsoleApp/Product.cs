using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Product
    {
        protected string Name;
        protected double Price;
        protected Currency Cost;
        protected int Quantity;
        protected string Producer;
        protected double Weight;
        public Product ()
        {
            Name = "";
            Price = 0;
            Cost = new Currency();
            Quantity = 0;
            Producer = "";
            Weight = 0;
        }
        public Product(string name, double price, Currency currency, int quantity, string producer, double weight)
        {
            Name = name;
            Price = price;
            Cost = new Currency(currency);
            Quantity = quantity;
            Producer = producer;
            Weight = weight;
        }
        public Product(string name, double price)
        {
            Name = name;
            Price = price;
            Cost = new Currency();
            Quantity = 0;
            Producer = "";
            Weight = 0;
        }
        public Product(Product other)
        {
            Name = other.Name;
            Price = other.Price;
            Cost = new Currency(other.Cost);
            Quantity = other.Quantity;
            Producer = other.Producer;
            Weight = other.Weight;
        }
        public string GetName()
        {
            return Name;
        }
        public double GetPrice()
        {
            return Price;
        }
        public Currency GetCurrency()
        {
            return Cost;
        }
        public int GetQuantity()
        {
            return Quantity;
        }
        public string GetProducer()
        {
            return Producer;
        }
        public double GetWeight()
        {
            return Weight;
        }
        public void SetName(string name)
        {
            Name = name;
        }
        public void SetPrice(double price)
        {
            Price = price;
        }
        public void SetCurrency(Currency currency)
        {
            Cost = new Currency(currency);
        }
        public void SetQuantity(int quantity)
        {
            Quantity = quantity;
        }
        public void SetProducer(string producer)
        {
            Producer = producer;
        }
        public void SetWeight(double weight)
        {
            Weight = weight;
        }
        public double GetPriceInUAH()
        {
            return Price * Cost.GetRate();
        }
        public double GetTotalPriceInUAH()
        {
            return GetPriceInUAH() * Quantity;
        }
        public double GetTotalWeight()
        {
            return Weight * Quantity;
        }
    }
}
