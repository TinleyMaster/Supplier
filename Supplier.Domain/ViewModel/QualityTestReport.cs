using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supplier.Domain.ViewModel
{
   public class QualityTestReport
    {
        public string CHK_NO { get; set; }
        public string ACC_TYPE { get; set; }
        public string SIZE { get; set; }
        public string MAT_QUA { get; set; }
        public string APP { get; set; }
        public string PACK { get; set; }
        public string ELE_AUT { get; set; }
        public string MOD_MAT_SPE { get; set; }
        public string LAM_WIRE_TRA { get; set; }
        public string WIRE_LEN { get; set; }
        public string COREOFCAB { get; set; }
        public string LAM_WEI { get; set; }
        public string LAMSHR_THI { get; set; }
        public string MICPLA_THI { get; set; }
        public string VOL { get; set; }
        public string POW { get; set; }
        public string LIGON_TES { get; set; }
        public string LINPAR_DEGOFTIG { get; set; }
        public string ACC { get; set; }
        public string SUR { get; set; }
        public string PACK_WHE_PRO { get; set; }
        public string SUR_QUA { get; set; }
        public string BLOPRO_SALFOGTES { get; set; }
        public string THEEND_TES { get; set; }
        public string PACK_PRO { get; set; }
        public string APP_SUR { get; set; }
        public string APPSUR_DES { get; set; }
        public string ASS_RES { get; set; }
        public string DISQUA_DES { get; set; }
        public string WHE_ACC { get; set; }
        public string DIS_WAY { get; set; }
        public string FIN_WHEACC { get; set; }
        public string QC_DATE { get; set; }
        public string CHK_DATE { get; set; }
        public string MAN_DATE { get; set; }
        public string NAME { get; set; }
        public string TY_DD { get; set; }
        public string UNIT { get; set; }
        public string PRINT_TAG { get; set; }
        public string LAMP_BEAD { get; set; }
        public List<TF_POS> Body { get; set; }
        public List<PartReport> Body2 { get; set; }
    }
}
