using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
    public class Print
    {
        public string CS_SH_DD { get; set; }
        public string NAME { get; set; }
        public string CS_SH_NO { get; set; }
        public string SPC { get; set; }
        public string OS_NO { get; set; }
        public string PRD_NO { get; set; }
        public string PRD_NAME { get; set; }
        public string UT { get; set; }
        public string QTY_REDAY { get; set; }
        public string CS_REM { get; set; }
        public string WH { get; set; }
        public string REM { get; set; }
        public List<PrintItem> printItems { get; set; }
    }
}
