using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ASP_Application.Models
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; private set; }

        public ShoppingCart()
        {
            Items = new List<CartItem>();
        }

        public void AddItem(Product product, int quantity)
        {
            var item = Items.FirstOrDefault(i => i.Product.ProductID == product.ProductID);
            if (item == null)
            {
                Items.Add(new CartItem { Product = product, Quantity = quantity });
            }
            else
            {
                item.Quantity += quantity;
            }
        }

        public void RemoveItem(Product product)
        {
            var item = Items.FirstOrDefault(i => i.Product.ProductID == product.ProductID);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void Clear()
        {
            Items.Clear();
        }

        public decimal GetTotal()
        {
            return Items.Sum(i => i.Total);
        }
    }
}