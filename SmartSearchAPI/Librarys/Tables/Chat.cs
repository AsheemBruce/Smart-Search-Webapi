using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Librarys.Tables
{
    public class Chat
    {
        public int? Id { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
        public TimeOnly? Time { get; set; }

    }
}
