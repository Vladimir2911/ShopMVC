using Microsoft.AspNetCore.Identity;
using ShopMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopLibrary.Data.Models
{
    internal class ApplicationUser:IdentityUser
    {
        public ICollection<CartItem> cartItems = new List<CartItem>();
    }
}
