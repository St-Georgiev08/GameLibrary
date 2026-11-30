using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary_Data.Entities
{
    public class User: IdentityUser<Guid>
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PasswordHashed { set; get; } = string.Empty;
        public string Email { set; get; } = string.Empty;

        public ICollection<Game> Games { set; get; } = new List<Game>();

        public Developer? Developer { get; set; }
        public int? DeveloperId { set; get; }
        

    }
}
