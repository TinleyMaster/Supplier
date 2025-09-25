using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supplier.Web.Areas.DispatchManage.Entitys
{
    public class GenMLData
    {
        public string REF_NO { get; set; }
        public string PGM { get; set; }
        public List<MF_ML> MF_ML { get; set; }
        public List<TF_ML> TF_ML { get; set; }
    }
}