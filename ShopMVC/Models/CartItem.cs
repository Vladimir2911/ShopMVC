using ShopLibrary.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMVC.Models
{
    internal class CartItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UserID { get; set; }
        public int Qty { get; set; }
        
        public ApplicationUser User { get; set; }
        public Product Product { get; set; }
    }
}
