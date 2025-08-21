using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Librarys.Dtos
{
    public class RuleResponseDto
    {
        public int Id { get; set; }
        public string EmpireId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string satus { get; set; }

        public string Capability { get; set; }
        public string Portfolio { get; set; }
    }
}
