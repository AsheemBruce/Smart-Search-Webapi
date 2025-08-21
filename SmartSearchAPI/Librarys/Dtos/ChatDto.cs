using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Librarys.Dtos
{
    public class ChatDto
    {
        public int? Id { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
        [JsonIgnore]
        public TimeOnly? Time { get; set; }
    }
}
