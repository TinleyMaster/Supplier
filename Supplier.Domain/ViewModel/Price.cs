using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
   public class Price
    {
        public string ID     { get; set; }
        public string CUR_ID     { get; set; }
        public string CHANGE_ID  { get; set; }
        public string CHANGE_NO  { get; set; }
        public string BUYER      { get; set; }
        public string PRD_NO     { get; set; }
        public string NAME       { get; set; }
        public string SPC        { get; set; }
        public string OLD_CUS    { get; set; }
        public string NEW_CUS    { get; set; }
        public string OLD_UP     { get; set; }
        public string NEW_UP     { get; set; }
        public string OLD_TAX    { get; set; }
        public string NEW_TAX    { get; set; }
        public string START_DATE { get; set; }
        public string RTO_TAX_OLD { get; set; }
        public string RTO_TAX_NEW { get; set; }
        public string CWCHKE_ID  { get; set; }
        public string MDJUP      { get; set; }
        public string MTDJUP     { get; set; }
        public string SUP1_MDJUP { get; set; }
        public string REM        { get; set; }
        public string COUNTNUM   { get; set; }
        public string NOT_REASON { get; set; }
    }
}
