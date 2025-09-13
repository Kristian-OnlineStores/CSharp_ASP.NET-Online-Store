using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;


namespace ASP_Application.Models
{
    public class CartItem
    {
        
        

         /*public int ProductID { get; set; }
         public string ProductName { get; set; }
         public decimal Price { get; set; }
         public int Quantity { get; set; }

        public decimal Total
        {
            get { return Price * Quantity; }
        }*/

          public Product Product { get; set; }
        public int Quantity { get; set; }

           public decimal Total
         {
             get { return Product.Price * Quantity; }
         }
    }
}
