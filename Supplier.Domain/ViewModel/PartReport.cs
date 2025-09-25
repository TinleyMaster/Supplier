using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
    public class PartReport
    {
        public string ID { get; set; }
        public string CHK_NO { get; set; }
        public string PRD_NO { get; set; }
        public string OS_NO { get; set; }
        public string CEN_VAL { get; set; }
        public string UPP_LIM { get; set; }
        public string LOW_LIM { get; set; }
        public string MEA_VAL1 { get; set; }
        public string MEA_VAL2 { get; set; }
        public string MEA_VAL3 { get; set; }
        public string MEA_VAL4 { get; set; }
        public string MEA_VAL5 { get; set; }
        public string MEA_VAL6 { get; set; }
        public string ISOVERPROOF { get; set; }
        public string ISUSE { get; set; }
    }
}
