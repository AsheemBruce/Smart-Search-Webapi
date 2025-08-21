using Librarys.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Librarys.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Place { get; set; }

        public int RoleId { get; set; }  // Foreign Key
        //public Roles? Roles { get; set; } // Navigation Property
    }
}
