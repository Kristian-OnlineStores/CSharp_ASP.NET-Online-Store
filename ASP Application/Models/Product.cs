using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ASP_Application.Models
{
    public class Product
    {
        public string ImageUrl { get; set; }
        public int ProductID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }


        /*public int ProductID/d { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public DateTime CreatedDate { get; set; }*/
    }
}