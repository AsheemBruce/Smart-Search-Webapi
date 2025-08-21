using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Librarys.Dtos
{
    public class TokenDto
    {
        public string Token { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
