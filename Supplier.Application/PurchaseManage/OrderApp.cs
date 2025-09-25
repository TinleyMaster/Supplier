using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace Supplier.Application.PurchaseManage
{
    public class OrderApp
    {

        private static string firstDate = string.Format("{0}0101", DateTime.Now.Year);

        #region 订单确认
        public DataTable GetNoAffirmData(string supplierID, string startDate, string endDate, string startEstDate, string endEstDate, string strOSDD, string strPRDNO)
        {
            string str = string.Concat(new string[]
            {
              @"SELECT A.OS_DD,A.OS_NO,A.PRD_NO,A.PRD_NAME,C.NAME_ENG,C.SPC,A.QTY,C.UT,k.suggest,k.affirmdate,j.mxdate,j.lqty,i.mndate,i.eqty,a.est_itm,A.SCM_DD,A.DIS_CNT,A.ITM,A.UP,A.AMT,(A.EST_DD-isnull(k.earlydays,0)) as EST_DD,A.WH,C.REM,c.snm,a.rem as OrdersRem,a.CUS_OS_NO,(case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)<>0) then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))end) AS YiSongNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty_rk-isnull(a.qty_ps,0))when (a.qty_rk is null or a.qty_rk=0) then (isnull(a.qty_rk,0))end) AS ZaiJianNo,ISNULL(A.QTY_PS,0) AS YiJieNo,(case c.ut when 'M'then (2.7*d.jm*a.qty/1000) else (2.7*d.jm*a.qty*d.long_ea/1000)end)as Totalweight,(case when a.qty_ys is not null then (a.qty_ys-isnull(a.qty_rk,0))when a.qty_ys is null then (isnull(a.qty_ys,0))end) AS PanTuiNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty-a.qty_rk)when (a.qty_rk is null or a.qty_rk=0) then (a.qty-isnull(a.qty_ps,0))end) AS WeiSongNo,(case when((case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))<>0 then (isnull(a.qty_ps,0)/(case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))end) as yield,l.REM AS WARE FROM TF_POS A LEFT JOIN MF_POS B ON A.OS_NO=B.OS_NO LEFT JOIN PRDT C ON A.PRD_NO=C.PRD_NO left join prdt_z d on c.prd_no=d.prd_no left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as eqty,datediff(dd,min(h.ti_dd),max(h.est_dd))as mndate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd<h.est_dd group by h.cus_no,h.bil_no,h.est_itm)i on a.os_no=i.bil_no and a.est_itm=i.est_itm left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as lqty,datediff(dd,max(h.est_dd),max(h.ti_dd))as mxdate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd>h.est_dd group by h.cus_no,h.bil_no,h.est_itm)j on a.os_no=j.bil_no and a.est_itm=j.est_itm left join tf_pos_z k on a.os_no=k.os_no and a.itm=k.itm LEFT JOIN (SELECT WH,PRD_NO,REM FROM PRDT1) l ON C.WH=l.WH AND C.PRD_NO=l.PRD_NO WHERE B.OS_ID='PO' AND B.CLS_ID='F' and k.tags='Y' and b.os_dd>='",
              firstDate,
              "' AND k.affirmstaff is not null AND k.affirmusr IS NULL AND B.CUS_NO='",
              supplierID,
              "'"
            });
            
            DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(str + GetSqlString(startDate, endDate, startEstDate, endEstDate, strOSDD, strPRDNO));
            
            return table;
        }

        public DataTable GetAlreadyAffirmData(string supplierID, string startDate, string endDate, string startEstDate, string endEstDate, string strOSDD, string strPRDNO)
        {
            string str = string.Concat(new string[]
            {
                "SELECT A.OS_DD,A.OS_NO,A.PRD_NO,A.PRD_NAME,C.NAME_ENG,C.SPC,A.QTY,C.UT,(case c.ut when 'M'then (2.7*d.jm*a.qty/1000) else (2.7*d.jm*a.qty*d.long_ea/1000)end)as TOTALWEIGHT,A.UP,A.AMT,(A.EST_DD-isnull(k.earlydays,0)) as EST_DD,A.WH,C.REM,(case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)<>0) then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))end) AS YiSongNo,ISNULL(A.QTY_PS,0) AS YiJieNo,(case when a.qty_ys is not null then (a.qty_ys-isnull(a.qty_rk,0))when a.qty_ys is null then (isnull(a.qty_ys,0))end) AS PanTuiNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty-a.qty_rk)when (a.qty_rk is null or a.qty_rk=0) then (a.qty-isnull(a.qty_ps,0))end) AS WeiSongNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty_rk-isnull(a.qty_ps,0))when (a.qty_rk is null or a.qty_rk=0) then (isnull(a.qty_rk,0))end) AS ZaiJianNo,i.EQTY,i.MNDATE,j.LQTY,j.MXDATE,(case when((case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))<>0 then (isnull(a.qty_ps,0)/(case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))end) as yield,k.AFFIRMDATE,a.rem as OrdersRem,a.CUS_OS_NO,c.SNM,k.SUGGEST,a.est_itm,A.SCM_DD,A.DIS_CNT,A.ITM,A.QTY1,l.REM AS WARE FROM TF_POS A LEFT JOIN MF_POS B ON A.OS_NO=B.OS_NO LEFT JOIN PRDT C ON A.PRD_NO=C.PRD_NO left join prdt_z d on c.prd_no=d.prd_no left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as eqty,datediff(dd,min(h.ti_dd),max(h.est_dd))as mndate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd<h.est_dd group by h.cus_no,h.bil_no,h.est_itm)i on a.os_no=i.bil_no and a.est_itm=i.est_itm left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as lqty,datediff(dd,max(h.est_dd),max(h.ti_dd))as mxdate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd>h.est_dd group by h.cus_no,h.bil_no,h.est_itm)j on a.os_no=j.bil_no and a.est_itm=j.est_itm left join tf_pos_z k on a.os_no=k.os_no and a.itm=k.itm LEFT JOIN (SELECT WH,PRD_NO,REM FROM PRDT1) l ON C.WH=l.WH AND C.PRD_NO=l.PRD_NO WHERE B.OS_ID='PO' AND B.CLS_ID='F' and k.tags='Y' and b.os_dd>='",
                firstDate,
                "' AND k.affirmstaff is not null AND (case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)<>0) then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))end)=0 AND k.affirmusr IS NOT NULL AND B.CUS_NO='",
                supplierID,
                "'"
            });
            DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(str + GetSqlString(startDate, endDate, startEstDate, endEstDate, strOSDD, strPRDNO));
            return table;
        }

        public DataTable ExecuteStateData(string supplierID, string startDate, string endDate, string startEstDate, string endEstDate, string strOSDD, string strPRDNO)
        {
            string str = string.Concat(new string[]
            {
              "SELECT A.OS_DD,A.OS_NO,A.PRD_NO,A.PRD_NAME,C.NAME_ENG,C.SPC,A.QTY,C.UT,(case c.ut when 'M'then (2.7*d.jm*a.qty/1000) else (2.7*d.jm*a.qty*d.long_ea/1000)end)as Totalweight,A.UP,A.AMT,(A.EST_DD-isnull(k.earlydays,0)) as EST_DD,A.WH,C.REM,(case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)<>0) then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))end) AS YiSongNo,ISNULL(A.QTY_PS,0) AS YiJieNo,(case when a.qty_ys is not null then (a.qty_ys-isnull(a.qty_rk,0))when a.qty_ys is null then (isnull(a.qty_ys,0))end) AS PanTuiNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty-a.qty_rk)when (a.qty_rk is null or a.qty_rk=0) then (a.qty-isnull(a.qty_ps,0))end) AS WeiSongNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty_rk-isnull(a.qty_ps,0))when (a.qty_rk is null or a.qty_rk=0) then (isnull(a.qty_rk,0))end) AS ZaiJianNo,i.EQTY,i.MNDATE,j.LQTY,j.MXDATE,(case when((case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))<>0 then (isnull(a.qty_ps,0)/(case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))end) as yield,k.AFFIRMDATE,a.rem as OrdersRem,a.CUS_OS_NO,c.SNM,k.SUGGEST,a.est_itm,A.SCM_DD,A.DIS_CNT,A.ITM,A.QTY1,l.REM AS WARE FROM TF_POS A LEFT JOIN MF_POS B ON A.OS_NO=B.OS_NO LEFT JOIN PRDT C ON A.PRD_NO=C.PRD_NO left join prdt_z d on c.prd_no=d.prd_no left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as eqty,datediff(dd,min(h.ti_dd),max(h.est_dd))as mndate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd<h.est_dd group by h.cus_no,h.bil_no,h.est_itm)i on a.os_no=i.bil_no and a.est_itm=i.est_itm left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as lqty,datediff(dd,max(h.est_dd),max(h.ti_dd))as mxdate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd>h.est_dd group by h.cus_no,h.bil_no,h.est_itm)j on a.os_no=j.bil_no and a.est_itm=j.est_itm left join tf_pos_z k on a.os_no=k.os_no and a.itm=k.itm LEFT JOIN (SELECT WH,PRD_NO,REM FROM PRDT1) l ON l.PRD_NO=C.PRD_NO AND l.WH=C.WH WHERE B.OS_ID='PO' AND B.CLS_ID='F' and k.tags='Y' and b.os_dd>='",
              firstDate,
              "' AND k.affirmstaff is not null AND A.QTY>ISNULL(A.QTY_PS,0) AND (case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)<>0) then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))end)>0 AND k.affirmusr IS NOT NULL AND B.CUS_NO='",
              supplierID,
              "'"
            });
            DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(str + GetSqlString(startDate, endDate, startEstDate, endEstDate, strOSDD, strPRDNO));
            return table;
        }

        public DataTable NotCloseACase(string supplierID, string startDate, string endDate, string startEstDate, string endEstDate, string strOSDD, string strPRDNO)
        {
            string str = string.Concat(new string[]
            {
              "SELECT A.OS_DD,A.OS_NO,A.PRD_NO,A.PRD_NAME,C.NAME_ENG,C.SPC,A.QTY,C.UT,(case c.ut when 'M'then (2.7*d.jm*a.qty/1000) else (2.7*d.jm*a.qty*d.long_ea/1000)end)as Totalweight,A.UP,A.AMT,(A.EST_DD-isnull(k.earlydays,0)) as EST_DD,A.WH,C.REM,(case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)<>0) then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))end) AS YiSongNo,ISNULL(A.QTY_PS,0) AS YiJieNo,(case when a.qty_ys is not null then (a.qty_ys-isnull(a.qty_rk,0))when a.qty_ys is null then (isnull(a.qty_ys,0))end) AS PanTuiNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty-a.qty_rk)when (a.qty_rk is null or a.qty_rk=0) then (a.qty-isnull(a.qty_ps,0))end) AS WeiSongNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty_rk-isnull(a.qty_ps,0))when (a.qty_rk is null or a.qty_rk=0) then (isnull(a.qty_rk,0))end) AS ZaiJianNo,i.EQTY,i.MNDATE,j.LQTY,j.MXDATE,(case when((case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))<>0 then (isnull(a.qty_ps,0)/(case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))end) as yield,k.AFFIRMDATE,a.rem as OrdersRem,a.CUS_OS_NO,c.SNM,k.SUGGEST,a.est_itm,A.SCM_DD,A.DIS_CNT,A.ITM,A.QTY1,l.REM AS WARE FROM TF_POS A LEFT JOIN MF_POS B ON A.OS_NO=B.OS_NO LEFT JOIN PRDT C ON A.PRD_NO=C.PRD_NO left join prdt_z d on c.prd_no=d.prd_no left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as eqty,datediff(dd,min(h.ti_dd),max(h.est_dd))as mndate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd<h.est_dd group by h.cus_no,h.bil_no,h.est_itm)i on a.os_no=i.bil_no and a.est_itm=i.est_itm left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as lqty,datediff(dd,max(h.est_dd),max(h.ti_dd))as mxdate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd>h.est_dd group by h.cus_no,h.bil_no,h.est_itm)j on a.os_no=j.bil_no and a.est_itm=j.est_itm left join tf_pos_z k on a.os_no=k.os_no and a.itm=k.itm LEFT JOIN (SELECT WH,PRD_NO,REM FROM PRDT1) l ON l.PRD_NO=C.PRD_NO AND l.WH=C.WH WHERE B.OS_ID='PO' AND B.CLS_ID='F' and k.tags='Y' and b.os_dd>='",
              firstDate,
              "'AND k.affirmstaff is not null AND A.QTY>ISNULL(A.QTY_PS,0) AND k.affirmusr IS NOT NULL AND B.CUS_NO='",
              supplierID,
              "'"
            });
            DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(str + GetSqlString(startDate, endDate, startEstDate, endEstDate, strOSDD, strPRDNO));
            return table;
        }

        public DataTable AlreadyCloseACase(string supplierID, string startDate, string endDate, string startEstDate, string endEstDate, string strOSDD, string strPRDNO)
        {
            string str = string.Concat(new string[]
            {
               "SELECT A.OS_DD,A.OS_NO,A.PRD_NO,A.PRD_NAME,C.NAME_ENG,C.SPC,A.QTY,C.UT," +
               "(case c.ut when 'M'then (2.7*d.jm*a.qty/1000) else (2.7*d.jm*a.qty*d.long_ea/1000)end)as Totalweight," +
               "A.UP,A.AMT,(A.EST_DD-isnull(k.earlydays,0)) as EST_DD,A.WH,W.REM AS WARE,C.REM," +
               "(case when isnull(a.qty_ys,0)<>0 then a.qty_ys when (isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)<>0) " +
               "then a.qty_rk when(isnull(a.qty_ys,0)=0 and isnull(a.qty_rk,0)=0)then (isnull(a.qty_ps,0))end) AS " +
               "YiSongNo,ISNULL(A.QTY_PS,0) AS YiJieNo,(case when a.qty_ys is not null then (a.qty_ys-isnull(a.qty_rk,0))" +
               "when a.qty_ys is null then (isnull(a.qty_ys,0))end) AS PanTuiNo,(case when (a.qty_rk is not null and " +
               "a.qty_rk<>0) then (a.qty-a.qty_rk)when (a.qty_rk is null or a.qty_rk=0) then (a.qty-isnull(a.qty_ps,0))" +
               "end) AS WeiSongNo,(case when (a.qty_rk is not null and a.qty_rk<>0) then (a.qty_rk-isnull(a.qty_ps,0))" +
               "when (a.qty_rk is null or a.qty_rk=0) then (isnull(a.qty_rk,0))end) AS ZaiJianNo,i.EQTY,i.MNDATE,j.LQTY," +
               "j.MXDATE,(case when((case when a.qty_ys is not null then a.qty_ys when (a.qty_ys is null and a.qty_rk is" +
               " not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and (a.qty_rk is null or a.qty_rk=0))then" +
               " (isnull(a.qty_ps,0))end))<>0 then (isnull(a.qty_ps,0)/(case when a.qty_ys is not null then a.qty_ys when" +
               " (a.qty_ys is null and a.qty_rk is not null and a.qty_rk<>0) then a.qty_rk when(a.qty_ys is null and " +
               "(a.qty_rk is null or a.qty_rk=0))then (isnull(a.qty_ps,0))end))end) as yield,k.AFFIRMDATE,a.rem as OrdersRem," +
               "a.CUS_OS_NO,c.SNM,k.SUGGEST,a.est_itm,A.SCM_DD,A.DIS_CNT,A.ITM,A.QTY1 FROM TF_POS A LEFT JOIN MF_POS B ON " +
               "A.OS_NO=B.OS_NO LEFT JOIN PRDT C ON A.PRD_NO=C.PRD_NO left join prdt_z d on c.prd_no=d.prd_no left join " +
               "(select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as eqty,datediff(dd,min(h.ti_dd),max(h.est_dd))as mndate from " +
               "(select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e left " +
               "join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on " +
               "g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd<h.est_dd group by h.cus_no,h.bil_no,h.est_itm)" +
               "i on a.os_no=i.bil_no and a.est_itm=i.est_itm left join (select h.cus_no,h.bil_no,h.est_itm,sum(h.qty)as lqty,datediff(dd,max(h.est_dd)," +
               "max(h.ti_dd))as mxdate from (select f.cus_no,e.bil_no,e.est_itm,e.qty,f.ti_dd,(g.est_dd-isnull(l.earlydays,0))as est_dd from tf_ti e " +
               "left join mf_ti f on e.ti_no=f.ti_no left join tf_pos g on e.bil_no=g.os_no and e.est_itm=g.est_itm left join tf_pos_z l on " +
               "g.os_no=l.os_no and g.itm=l.itm where e.ti_id='TI'and g.os_id='PO')h where h.ti_dd>h.est_dd group by h.cus_no,h.bil_no,h.est_itm)j " +
               "on a.os_no=j.bil_no and a.est_itm=j.est_itm left join tf_pos_z k on a.os_no=k.os_no and a.itm=k.itm " +
               "LEFT JOIN (SELECT PRD_NO,WH,REM FROM PRDT1) W ON A.PRD_NO = W.PRD_NO  AND A.WH = W.WH "+
               "WHERE B.OS_ID='PO' and k.tags='Y' and b.os_dd>='",
               firstDate,
               "' AND k.affirmstaff is not null AND (B.CLS_ID='T' OR A.QTY=ISNULL(A.QTY_PS,0)) AND k.affirmusr IS NOT NULL AND B.CUS_NO='",
               supplierID,
               "'"
            });
            DataTable table = Supplier.Data.Extensions.DbHelper.ExecuteDataTable(str + GetSqlString(startDate, endDate, startEstDate, endEstDate, strOSDD, strPRDNO));
            return table;
        }

        private string GetSqlString(string startDate, string endDate, string startEstDate, string endEstDate, string strOSDD, string strPRDNO)
        {
            string text = "ORDER BY A.OS_DD,A.OS_NO,A.EST_DD,K.affirmdate";
            string text2 = string.Empty;
            string text3 = string.Empty;
            string text4 = string.Empty;
            string text5 = string.Empty;
            string text6 = string.Empty;
            string text7 = string.Empty;
            if (startDate != string.Empty)
            {
                text2 = "AND A.OS_DD>='" + startDate + "'";
            }
            if (endDate != string.Empty)
            {
                text3 = "AND A.OS_DD<='" + endDate + "'";
            }
            if (startEstDate != string.Empty)
            {
                text4 = "AND A.EST_DD>='" + startEstDate + "'";
            }
            if (endEstDate != string.Empty)
            {
                text5 = "AND A.EST_DD<='" + endEstDate + "'";
            }
            if (strOSDD != string.Empty)
            {
                text6 = "AND A.OS_NO LIKE '%" + strOSDD + "%'";
            }
            if (strPRDNO != string.Empty)
            {
                text7 = "AND A.PRD_NO LIKE '%" + strPRDNO + "%'";
            }
            return string.Concat(new string[]
            {
                text2,
                text3,
                text4,
                text5,
                text6,
                text7,
                text
            });
        }

        public int OrdersAffirm(string csId, string osNo, string itm)
        {
            string query = string.Concat(new string[]
            {
               "UPDATE TF_POS_Z SET AFFIRMUSR='",
               csId,
               "',AFFIRMDATE='",
               DateTime.Now.ToString(),
               "' WHERE OS_NO='",
               osNo,
               "' AND ITM=",
               itm
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        #endregion

        #region 订单反确认
        public DataTable SendGoodsSearch(string supplierId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@supplierNo", SqlDbType.VarChar, 6)
            };
            array[0].Value = supplierId;
            DataSet dataSet = Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_SendGoods130604", array);
            return dataSet.Tables[0];
        }

        public DataTable RegretOrderInfo(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12)
            };
            array[0].Value = csId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_ObjectAffirmDetails", array).Tables[0];
        }

        public int RegretOrder(string osNo, string itm)
        {
            string query = string.Concat(new string[]
            {
               "UPDATE tf_pos_z SET affirmusr=NULL,affirmdate=NULL, reaffirmsag=1 WHERE os_no='",
               osNo,
               "' AND itm='",
               itm,
               "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        #endregion
        public string GetSuggestion(string osNo, string itm)
        {
            string query = string.Concat(new string[]
            {
                "SELECT SUGGEST FROM TF_POS_Z WHERE ITM='",
                itm,
                "' AND OS_NO='",
                osNo,
                "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query).ToString();
        }

        public int UpdateSuggestion(string suggestion, string osNo, string itm)
        {
            string query = string.Concat(new string[]
            {
               "UPDATE TF_POS_Z SET SUGGEST='",
               suggestion.Trim().Replace("'", ""),
               "' WHERE OS_NO='",
               osNo,
               "' AND ITM=",
               itm
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        /// <summary>
        /// 添加送货单
        /// </summary>
        /// <param name="tomorrow">明天的日期</param>
        /// <param name="orderId">订单号</param>
        /// <param name="supplier">供应商</param>
        /// <param name="itm">项次</param>
        /// <param name="sendNum">未送数量</param>
        /// <returns></returns>
        public int AddSendOrder(string tomorrow, string orderId, string supplier, int itm, decimal sendNum)
        {
            string query = $"INSERT INTO XY_SENDGOODSMAN130604(CS_SH_DD,OS_NO,OS_NO1,CUS_NO,EST_ITM,EST_ITM1,QTY_REDAY,QTY_REDAY1,QTY_ID,OUTSTRIP_QTY,TEST_ID) VALUES('{tomorrow}'" +
                $",'{orderId}','{orderId}','{supplier}',{itm},{itm},{sendNum},{sendNum}, '1', '1', 'Y' )";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        #region 送货申请


        public int AddNewSendGoodsOrder(string billNo, string sendGoodsDate, string num, string supplier, string remark)
        {
            string query = string.Concat(new string[]
            {
               "INSERT INTO XY_SENDGOODSMAN130604(CS_SH_DD,PRD_NO,CUS_NO,QTY_REDAY,CS_REM,QTY_ID,OUTSTRIP_QTY) VALUES('",
               sendGoodsDate,
               "','",
               billNo,
               "','",
               supplier,
               "',",
               num,
               ",'",
               remark,
               "','1','2')"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }


        /// <summary>
        /// 送货申请列表
        /// </summary>
        /// <returns></returns>
        public DataTable SendGoodsApplyFor()
        {
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_ApplyForSendGoods130605").Tables[0];
        }
        /// <summary>
        /// 时候存在该物料编码的历史订单
        /// </summary>
        /// <param name="supplier"></param>
        /// <param name="prdNo"></param>
        /// <returns></returns>
        public bool WhetherExistPrdNo(string supplier, string prdNo)
        {
            string query = string.Concat(new string[]
            {
                "SELECT TOP 1 PRD_NO FROM TF_POS A INNER JOIN MF_POS B ON A.OS_NO=B.OS_NO WHERE B.CUS_NO='",
                supplier,
                "' AND PRD_NO='",
                prdNo,
                "'"
            });
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, DBNull.Value) && !object.Equals(objA, null);
        }

        /// <summary>
        /// 送货申请删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int DeleteNotSubmit(string id)
        {
            string query = "DELETE XY_SENDGOODSMAN130604 WHERE ID=" + id + " AND (QTY_ID='1' OR QTY_ID='4')";
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public DataTable WhetherExistNo(string supplierId, string sendGoodsDate)
        {
            string query = string.Concat(new string[]
            {
              "SELECT TOP 1 CS_SH_NO,PRINT_SIGN,OS_NO FROM XY_SENDGOODSMAN130604 WHERE CUS_NO='",
              supplierId,
              "' AND CS_SH_DD='",
              sendGoodsDate,
              "' AND CS_SH_NO IS NOT NULL ORDER BY CS_SH_NO DESC"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(query);
        }

        public string BehadMaxVal(string orderId, int itm, int id)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@orderId", SqlDbType.VarChar, 10),
               new SqlParameter("@itm", SqlDbType.Int),
               new SqlParameter("@id", SqlDbType.Int)
            };
            array[0].Value = orderId;
            array[1].Value = itm;
            array[2].Value = id;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_MaximumValue130606", array).ToString();
        }

        /// <summary>
        /// 修改送货数量
        /// </summary>
        /// <param name="qty1"></param>
        /// <param name="actNum"></param>
        /// <param name="carton"></param>
        /// <param name="position"></param>
        /// <param name="remark"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public int UpdateSendGoodsNum(string QTY1, decimal QTY_REDAY1, int? CARTON, string MAT_POSITION, string XY_REM, string id)
        {
            string query = string.Concat(new object[]
            {
               "UPDATE XY_SENDGOODSMAN130604 SET QTY1=",
               QTY1,
               ",QTY_REDAY1=",
               QTY_REDAY1,
               ",CARTON=",
               CARTON==null?"null":"'"+CARTON.ToString()+"'",
               ",MAT_POSITION='",
               MAT_POSITION,
               "', XY_REM='",
               XY_REM,
               "' WHERE ID=",
               id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public int UpdateSendGoodsNum(string sendDate, string num, int? carton, string remark, string id)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE XY_SENDGOODSMAN130604 SET CS_SH_DD='",
                sendDate,
                "',QTY_REDAY=",
                num,
                ",QTY_REDAY1=",
                num,
                ",CARTON=",
                carton==null?"null":"'"+carton.ToString()+"'",
                ", CS_REM='",
                remark,
                "' WHERE QTY_ID='1' AND ID=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sign"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public int UpdatePromptSign(string PROMPT_SIGN, string id)
        {
            string query = "UPDATE XY_SENDGOODSMAN130604 SET PROMPT_SIGN='" + PROMPT_SIGN + "' WHERE QTY_ID=1 AND ID=" + id;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        /// <summary>
        /// 提交时修改送货单号、提示标记、送货状态
        /// </summary>
        /// <param name="sendNo"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public int SubmitSendGoods(string sendNo, string id)
        {
            string query = "UPDATE XY_SENDGOODSMAN130604 SET CS_SH_NO='" + sendNo + "',PROMPT_SIGN='N',QTY_ID='2' WHERE ID=" + id;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        /// <summary>
        /// 统计送货单号数量
        /// </summary>
        /// <param name="sendGoodsNo"></param>
        /// <returns></returns>
        public int WhetherUpperOrEqualZero(string sendGoodsNo)
        {
            string query = "SELECT COUNT(*) FROM XY_SENDGOODSMAN130604 WHERE CS_SH_NO='" + sendGoodsNo + "'";
            return Convert.ToInt32(Supplier.Data.Extensions.DbHelper.ExecuteScalar(query));
        }
        /// <summary>
        /// 获取最大单号
        /// </summary>
        /// <returns></returns>
        public object GetTiNo()
        {
            string query = "SELECT TOP 1 TI_NO FROM MF_TI_Z WHERE TI_NO LIKE 'CI%' ORDER BY TI_NO DESC";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }
        /// <summary>
        /// 是否存在当前ID相等且送货状态为
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool WhetherEnrollStore(string id)
        {
            string query = "SELECT ID FROM XY_SENDGOODSMAN130604 WHERE QTY_ID='2' AND ID=" + id;
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, DBNull.Value) && !object.Equals(objA, null);
        }

        /// <summary>
        /// 插入表头
        /// </summary>
        /// <param name="tiNo"></param>
        /// <param name="today"></param>
        /// <param name="todayTime"></param>
        /// <param name="orderId"></param>
        /// <param name="supplierId"></param>
        /// <param name="sendGoodsNo"></param>
        /// <returns></returns>
        public int InsertERPTHeader(string tiNo, string today, string todayTime, string orderId, string supplierId, string sendGoodsNo)
        {
            string value = string.Concat(new string[]
            {
               "INSERT INTO MF_TI(TI_ID,TI_NO,TI_DD,BIL_ID,BIL_NO,SAL_NO,CLOSE_ID,CUS_NO,DEP,BAT_NO,USR,CHK_MAN,PRT_SW,CLS_DATE,BIL_TYPE,OS_ID,OS_NO,CHKTY_ID,CUS_OS_NO,MOB_ID,SYS_DATE,PRT_USR,CNTT_NO) VALUES('TI','",
               tiNo,
               "','",
               today,
               "','PO','",
               orderId,
               "','PMC03','F','",
               supplierId,
               "','012','','PMC03','PMC03','N','",
               todayTime,
               "','','PO','",
               orderId,
               "','T','','','",
               todayTime,
               "','','')"
                   });
            string value2 = string.Concat(new string[]
            {
                 "INSERT INTO MF_TI_Z VALUES('TI','",
                 tiNo,
                 "','",
                 sendGoodsNo,
                 "')"
           });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        /// <summary>
        /// 插入表身
        /// </summary>
        /// <param name="cusNo"></param>
        /// <param name="tiNo"></param>
        /// <param name="itm"></param>
        /// <param name="prdNo"></param>
        /// <param name="prdName"></param>
        /// <param name="storeNo"></param>
        /// <param name="previousNum"></param>
        /// <param name="orderId"></param>
        /// <param name="orderRemark"></param>
        /// <param name="estItm"></param>
        /// <param name="qtyRk"></param>
        /// <param name="qty1"></param>
        /// <param name="today"></param>
        /// <param name="supplierId"></param>
        /// <param name="whetherCheck"></param>
        /// <param name="carton"></param>
        /// <param name="checkArea"></param>
        /// <returns></returns>
        public int InsertERPTBody(string cusNo, string tiNo, int itm, string prdNo, string prdName, string storeNo, string previousNum, string orderId, string orderRemark, string estItm, string qtyRk, string qty1, string today, string supplierId, string whetherCheck, string carton, string checkArea)
        {
            string value = string.Concat(new object[]
            {
               "INSERT INTO TF_TI(TI_ID,CUS_NO,TI_NO,ITM,PRD_NO,PRD_NAME,PRD_MARK,WH,UNIT,QTY,BIL_ID,BIL_NO,BAT_NO,REM,EST_ITM,QTY_RK,ID_NO,QTY1,CK_ITM,CUS_OS_NO,VALID_DD,PRE_ITM,CHKTY_ID) VALUES('TI','",
               cusNo,
               "','",
               tiNo,
               "',",
               itm,
               ",'",
               prdNo,
               "','",
               prdName,
               "','','",
               storeNo,
               "','1',",
               previousNum,
               ",'PO','",
               orderId,
               "','','",
               orderRemark,
               "',",
               estItm,
               ",",
               qtyRk,
               ",'',",
               qty1,
               ",",
               itm,
               ",'",
               GetCusOsNo(orderId),
               "','1899-12-30',",
               itm,
               ",'",
               whetherCheck,
               "')"
            });
            string value2 = string.Concat(new object[]
            {
              "INSERT INTO TF_TI_Z(TI_ID,TI_NO,ITM,TAX,TFPOS_ESTDD,MFPO_CUS_NO,MIN,CHK_AREA) VALUES('TI','",
              tiNo,
              "',",
              itm,
              ",",
              this.GetTax(supplierId),
              ",'",
              today,
              "','",
              supplierId,
              "',",
              string.IsNullOrEmpty(carton)?"null":"'"+carton.Trim()+"'",
              ",'",
              checkArea,
              "')"
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        private object GetCusOsNo(string orderId)
        {
            string query = "SELECT CUS_OS_NO FROM MF_POS WHERE OS_NO='" + orderId + "'";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        private object GetTax(string supplierId)
        {
            string query = "SELECT RTO_TAX FROM CUST WHERE CUS_NO='" + supplierId + "'";
            object obj = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            object result;
            if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
            {
                result = 0;
            }
            else
            {
                result = obj;
            }
            return result;
        }

        public int UpdateMsg(string storeNo, string id, string storeNum, string orderId, string estItm, string prdNo, string wh, int preItm)
        {
            string value = string.Concat(new object[]
            {
              "UPDATE XY_SENDGOODSMAN130604 SET STORE_NO='",
              storeNo,
              "',QTY_ID='3',PRE_ITM=",
              preItm,
              " WHERE ID=",
              id
            });
            string value2 = string.Concat(new object[]
            {
               "UPDATE TF_POS SET QTY_RK=ISNULL(QTY_RK,0)+",
               storeNum,
               " WHERE OS_NO='",
               orderId,
               "' AND EST_ITM=",
               estItm
            });
            string value3 = string.Concat(new object[]
            {
               "UPDATE PRDT1 SET QTY_RK=ISNULL(QTY_RK,0)+",
               storeNum,
               " WHERE PRD_NO='",
               prdNo,
               "' AND WH='",
               wh,
               "'"
            });
            ArrayList arrayList = new ArrayList();
            arrayList.Add(value);
            arrayList.Add(value2);
            arrayList.Add(value3);
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(arrayList);
        }

        public int RefuseGoods(string id)
        {
            string query = "UPDATE XY_SENDGOODSMAN130604 SET QTY_ID='5',QTY_REDAY1=0 WHERE ID=" + id;
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public bool WhetherExistPOS(string OS_NO, string EST_ITM)
        {
            string query = "SELECT * FROM TF_POS WHERE OS_NO='" + OS_NO + "' AND EST_ITM=" + EST_ITM;
            object objA = Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
            return !object.Equals(objA, DBNull.Value) && !object.Equals(objA, null);
        }

        public object WhetherExistItm(string tiNo)
        {
            string query = "SELECT TOP 1 ITM FROM TF_TI_Z WHERE TI_NO='" + tiNo + "' ORDER BY ITM DESC";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }

        public DataTable UpdateItmOsNoDetail(string supplierId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@supplier", SqlDbType.VarChar, 6)
            };
            array[0].Value = supplierId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_UpdateItmOsno130725", array).Tables[0];
        }

        public DataTable UpdateItmOsNoDetail(string supplierId, string productNo)
        {
            SqlParameter[] array = new SqlParameter[]
            {
               new SqlParameter("@supplier", SqlDbType.VarChar, 6),
               new SqlParameter("@prdNo", SqlDbType.VarChar, 30)
            };
            array[0].Value = supplierId;
            array[1].Value = productNo;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_UpdateItmOsno130726", array).Tables[0];
        }

        /// <summary>
        /// 修改采购单号项次
        /// </summary>
        /// <param name="osNo"></param>
        /// <param name="itm"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public int UpdateOsItm(string osNo, string itm, string id)
        {
            string query = string.Concat(new string[]
            {
                "UPDATE XY_SENDGOODSMAN130604 SET OS_NO1='",
                osNo,
                "',EST_ITM1=",
                itm,
                " WHERE ID=",
                id
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }

        public object CalculateNum(string ID)
        {
            string query = string.Format(@"SELECT (ISNULL(B.QTY,0)-C.QTY_REDAY1+A.QTY_REDAY1)*(1+ISNULL(D.RTO_PC, 0)/100) AS QTY FROM 
            ( 
            SELECT ID, OS_NO1, EST_ITM1, QTY_REDAY1 FROM XY_SENDGOODSMAN130604 
            ) A LEFT JOIN 
            ( 
            SELECT OS_NO, EST_ITM, PRD_NO, CASE WHEN ISNULL(QTY_RK, 0) > ISNULL(QTY_PS, 0) THEN QTY - ISNULL(QTY_RK, 0) ELSE QTY - ISNULL(QTY_PS, 0) END AS QTY FROM TF_POS WHERE OS_ID = 'PO' 
            UNION ALL
            SELECT TW_NO, 0, MRP_NO, ISNULL(QTY_ML,0)-ISNULL(QTY_RK,0) FROM MF_TW
            ) B ON A.OS_NO1 = B.OS_NO AND A.EST_ITM1 = B.EST_ITM LEFT JOIN 
            ( 
            SELECT OS_NO1, EST_ITM1, SUM(QTY_REDAY1) AS QTY_REDAY1 FROM XY_SENDGOODSMAN130604 WHERE QTY_ID <> 0 AND QTY_ID <> 3 GROUP BY OS_NO1, EST_ITM1 
            ) C ON A.OS_NO1 = C.OS_NO1 AND A.EST_ITM1 = C.EST_ITM1 LEFT JOIN 
            ( 
            SELECT PRD_NO, RTO_PC FROM PRDT WHERE RTO_PC IS NOT NULL 
            ) D ON B.PRD_NO = D.PRD_NO WHERE A.ID = {0}", ID);
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(query);
        }
        #endregion

        #region 送货单打印
        /// <summary>
        /// 修改打印标记
        /// </summary>
        /// <param name="supplier"></param>
        /// <param name="sendGoodsNo"></param>
        /// <returns></returns>
        public int PrintSign(string supplier, string sendGoodsNo)
        {
            string query = string.Concat(new string[]
            {
               "UPDATE XY_SENDGOODSMAN130604 SET PRINT_SIGN='Y' WHERE QTY_ID='2' AND CUS_NO='",
               supplier,
               "' AND CS_SH_NO='",
               sendGoodsNo,
               "'"
            });
            return Supplier.Data.Extensions.DbHelper.ExecuteNonQuery(query);
        }
        /// <summary>
        /// 获取打印列表
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public DataTable PrintTableHeader(string startDate, string endDate, string state)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@startDate", SqlDbType.VarChar, 10),
                new SqlParameter("@endDate", SqlDbType.VarChar, 10),
                new SqlParameter("@state", SqlDbType.VarChar, 1)
            };
            array[0].Value = startDate.Trim();
            array[1].Value = endDate.Trim();
            array[2].Value = state;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PrintSendGoodsHeader130613", array).Tables[0];
        }
        /// <summary>
        /// 获取打印数据
        /// </summary>
        /// <param name="sendGoodsList"></param>
        /// <returns></returns>
        public DataTable GetPrintTable(string sendGoodsList)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@sendGoodsList", SqlDbType.VarChar, 300)
            };
            array[0].Value = sendGoodsList;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_PrintDetail130613", array).Tables[0];
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="supplier"></param>
        /// <returns></returns>
        public DataTable SuppliersExport(string startDate, string endDate, string supplier)
        {
            string sql = string.Format(@"SELECT A.CS_SH_DD,CASE WHEN W.TI_DD IS NULL THEN A.CS_SH_DD ELSE W.TI_DD END AS TI_DD,A.CS_SH_NO,A.OS_NO,A.OS_NO1,B.PRD_NO,B.PRD_NAME,A.QTY_REDAY,A.QTY_REDAY1,G.QTY_CHK,A.QTY_REDAY1-ISNULL(G.QTY_CHK,0) AS QTY_PAY,A.CS_REM,A.QTY_ID,A.XY_REM,G.MESSAGES,
                         CASE WHEN A.QTY_REDAY1-ISNULL(G.QTY_CHK,0)=0 THEN '无需对帐' WHEN A.QTY_REDAY1-ISNULL(G.QTY_CHK,0)>0 AND (DATEDIFF(YYYY,B.EST_DD,W.TI_DD)<0 OR (DATEDIFF(YYYY,B.EST_DD,W.TI_DD)=0 AND DATEDIFF(MM,B.EST_DD,W.TI_DD)<0)) THEN '跨月交货转下月对帐'
                          ELSE (CASE WHEN W.PS_NO IS NOT NULL THEN '可本月对帐' ELSE '待检转下月对帐' END) END AS SUGGESTS
                         FROM (SELECT CS_SH_DD,CS_SH_NO,OS_NO,OS_NO1,EST_ITM1,QTY_REDAY,QTY_REDAY1,CS_REM,QTY_ID,XY_REM FROM XY_SENDGOODSMAN130604 WHERE CUS_NO='{0}' AND (QTY_ID='3' OR QTY_ID='5')) A 
                         LEFT JOIN (SELECT OS_NO,EST_ITM,PRD_NO,PRD_NAME,EST_DD FROM TF_POS WHERE OS_ID='PO') B ON A.OS_NO1=B.OS_NO AND A.EST_ITM1=B.EST_ITM
                         LEFT JOIN
                         (
                           SELECT C.BIL_NO,C.EST_ITM,D.TI_DD,E.XY_SH_NO,F.PS_NO
                           FROM (SELECT TI_NO,BIL_NO,EST_ITM,PRE_ITM FROM TF_TI WHERE TI_ID='TI') C 
                           INNER JOIN (SELECT TI_DD,TI_NO FROM MF_TI WHERE TI_ID='TI' AND CUS_NO='{0}') D ON C.TI_NO=D.TI_NO
                           INNER JOIN (SELECT TI_NO,XY_SH_NO FROM MF_TI_Z WHERE TI_ID='TI') E ON D.TI_NO=E.TI_NO
                           LEFT JOIN (SELECT PS_NO,RK_NO,TI_ITM FROM TF_PSS WHERE PS_DD>='{1}' AND PS_DD<='{2}') F ON C.TI_NO=F.RK_NO AND C.PRE_ITM=F.TI_ITM
                         ) W ON A.OS_NO1=W.BIL_NO AND A.EST_ITM1=W.EST_ITM AND A.CS_SH_NO=W.XY_SH_NO
                         
                         LEFT JOIN 
                         (
                         SELECT Y.BIL_NO,Y.EST_ITM,Y.XY_SH_NO,SUM(Y.QTY_CHK) AS QTY_CHK,STUFF((SELECT '/  '+MESSAGES 
                         FROM
                         (
                          SELECT A.TY_NO,A.BIL_NO,A.EST_ITM,B.XY_SH_NO,QTY_CHK,A.TY_NO+'退'+LEFT(CONVERT(VARCHAR,A.QTY_CHK),6) AS MESSAGES
                          FROM (SELECT TY_ID,TY_NO,BIL_NO,RK_NO,EST_ITM,QTY_CHK FROM TF_TY WHERE TY_ID='YB') A INNER JOIN (SELECT TI_NO,XY_SH_NO FROM MF_TI_Z WHERE TI_ID='TI') B ON A.RK_NO=B.TI_NO
                         )X WHERE X.XY_SH_NO=Y.XY_SH_NO AND X.BIL_NO=Y.BIL_NO AND X.EST_ITM=Y.EST_ITM FOR XML PATH('')),1,1,'')MESSAGES
                         FROM 
                         (
                          SELECT A.TY_NO,A.BIL_NO,A.EST_ITM,B.XY_SH_NO,QTY_CHK,A.TY_NO+'退'+LEFT(CONVERT(VARCHAR,A.QTY_CHK),6) AS MESSAGES
                          FROM (SELECT TY_ID,TY_NO,BIL_NO,RK_NO,EST_ITM,QTY_CHK FROM TF_TY WHERE TY_ID='YB') A INNER JOIN (SELECT TI_NO,XY_SH_NO FROM MF_TI_Z WHERE TI_ID='TI') B ON A.RK_NO=B.TI_NO
                         )Y GROUP BY Y.BIL_NO,Y.EST_ITM,Y.XY_SH_NO
                         ) G ON A.OS_NO1=G.BIL_NO AND A.EST_ITM1=G.EST_ITM AND A.CS_SH_NO=G.XY_SH_NO
                         WHERE (CASE WHEN W.TI_DD IS NULL THEN A.CS_SH_DD ELSE W.TI_DD END)>='{1}' AND (CASE WHEN W.TI_DD IS NULL THEN A.CS_SH_DD ELSE W.TI_DD END)<='{2}' ORDER BY A.CS_SH_NO",supplier.Trim(), startDate.Trim(),endDate.Trim());
            return Supplier.Data.Extensions.DbHelper.ExecuteDataTable(sql);
            //SqlParameter[] array = new SqlParameter[]
            //{
            //   new SqlParameter("@supply", SqlDbType.VarChar, 6),
            //   new SqlParameter("@startDate", SqlDbType.VarChar, 10),
            //   new SqlParameter("@endDate", SqlDbType.VarChar, 10)
            //};
            //array[0].Value = supplier;
            //array[1].Value = startDate;
            //array[2].Value = endDate;
            //return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_SuppliesExport130914", array).Tables[0];
        }
        #endregion

        #region 供应商信息页
        public object GetWenQueRenSum(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = csId;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_NotAffirmOrdersCount", array);
        }


        public object GetRegretSum(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12)
            };
            array[0].Value = csId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_ObjectAffirmCount", array);
        }

        public object GetChangesSum(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12)
            };
            array[0].Value = csId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_OrderChangeCount", array);
        }

        public object GetDeliverGoodsSum(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = csId;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_TodayGiveGoodsCount", array);
        }

        public object GetReturnOfGoodsSum(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar)
            };
            array[0].Value = csId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_TodayRMACount", array);
        }

        public object GetTodayReconcileSum(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_csNo", SqlDbType.VarChar)
            };
            array[0].Value = csId;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_ReconcileSum", array);
        }

        public DataTable GetDeliverEveryMonth(string csId, string datetime)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 6),
                new SqlParameter("@por_months", SqlDbType.VarChar, 6)
            };
            array[0].Value = csId;
            array[1].Value = datetime;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_MonthsDelivery", array).Tables[0];
        }
        #endregion

        #region 订单信息页
        public object GetOutCount(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = sal;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_NoOut", array);
        }

        public object GetNoAffirmCount(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = sal;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_NoAffirm", array);
        }

        public object GetHandlePriceCount(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = sal;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_pricesCount", array);
        }

        public object GetFiveDaysCount(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = sal;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_fiveDays", array);
        }

        public object GetHopeDeliveryNotCase(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = sal;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_hopeDateNotCase", array);
        }

        public object GetPass48HoursCount(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = sal;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_48Hours", array);
        }

        public object GetReturnToday(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_cusNo", SqlDbType.VarChar, 12)
            };
            array[0].Value = sal;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_TodayRMACountInner", array);
        }

        public object GetTodayChange(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = sal;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_InnerOrderChangeSum", array);
        }

        public object GetPass95Orders(string sal)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = sal;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureExecuteScalar("pos_Pass95Orders", array);
        }

        #endregion

        #region 财务信息页
        public object NotReconcileCount()
        {
            string sql = "SELECT COUNT(ID) FROM XY_MF_DZ WHERE XY_DZ_ID<>1";
            return Supplier.Data.Extensions.DbHelper.ExecuteScalar(sql,1);
        }
        #endregion

        #region 订单变更信息页
        public DataTable OrderChangeTodayDetails(string userName, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                 new SqlParameter("@pro_sal", SqlDbType.VarChar, 12),
                 new SqlParameter("@pro_Startbgdd", SqlDbType.VarChar, 30),
                 new SqlParameter("@pro_Endbgdd", SqlDbType.VarChar, 30)
            };
            array[0].Value = userName;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_InnerOrderChang", array).Tables[0];
        }

        public DataTable OrderTerminationTodayDetails(string userName, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_Startbgdd", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_Endbgdd", SqlDbType.VarChar, 30)
            };
            array[0].Value = userName;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_InnerOrderChangeEnd", array).Tables[0];
        }

        public DataTable OrderChangeDetails(string csId, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_cusNo", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_startTime", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_endTime", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_yearFirst", SqlDbType.VarChar, 8)
            };
            array[0].Value = csId;
            array[1].Value = startDate;
            array[2].Value = endDate;
            array[3].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_OrderChangeDetails", array).Tables[0];
        }

        public DataTable OrderTerminationDetails(string csId, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_cusNo", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_startTime", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_endTime", SqlDbType.VarChar, 30)
            };
            array[0].Value = csId;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_OrderEndDetails", array).Tables[0];
        }

        #endregion

        #region 退货详细信息表
        public DataTable AcceptanceReturnedDetails(string csId, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_startTime", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_endTime", SqlDbType.VarChar, 30)
            };
            array[0].Value = csId;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_RMADetails1", array).Tables[0];
        }

        public DataTable AcceptanceReturnedTodayDetails(string userName, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_cusNo", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_startTime", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_endTime", SqlDbType.VarChar, 30)
            };
            array[0].Value = userName;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_RMADetails1Inner", array).Tables[0];
        }

        public DataTable OutwardReturnedDetails(string csId, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_startTime", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_endTime", SqlDbType.VarChar, 30)
            };
            array[0].Value = csId;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_RMADetails2", array).Tables[0];
        }

        public DataTable OutwardReturnedTodayDetails(string userName, string startDate, string endDate)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_cusNo", SqlDbType.VarChar, 12),
                new SqlParameter("@pro_startTime", SqlDbType.VarChar, 30),
                new SqlParameter("@pro_endTime", SqlDbType.VarChar, 30)
            };
            array[0].Value = userName;
            array[1].Value = startDate;
            array[2].Value = endDate;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_RMADetails2Inner", array).Tables[0];
        }
        #endregion

        #region 今天需送货明细表
        public DataTable DeliveryInfoDetail(string csId)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@por_supplierID", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = csId;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_TodayGiveGoodsDetails", array).Tables[0];
        }
        #endregion

        #region 当前厂商未确认明细表
        public DataTable NotAffirmDetails(string userName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = userName;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_noAffirmDetails", array).Tables[0];
        }

        #endregion

        #region 当前需处理单价
        public DataTable CurrentPriceDetails(string userName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12),
                new SqlParameter("@osDate", SqlDbType.VarChar, 8)
            };
            array[0].Value = userName;
            array[1].Value = string.Format("{0}0101", DateTime.Now.Year);
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pro_priceDetails", array).Tables[0];
        }
        #endregion

        #region 未来5天需要交货明细表
        public DataTable NextFiveDaysDetails(string userName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = userName;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_fiveDaysDetails", array).Tables[0];
        }
        #endregion

        #region  期望交期已过期未结案明细表
        public DataTable DeliveryNotCase(string userName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = userName;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_hopeDateNotCaseDetails", array).Tables[0];
        }
        #endregion

        #region  已超48小时未转单进货检验单明细表
        public DataTable Pass48HoursDetails(string userName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = userName;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_48HoursDetails", array).Tables[0];
        }
        #endregion

        #region 超过95%未结案明细表
        public DataTable Pass95NotCaseDetails(string userName)
        {
            SqlParameter[] array = new SqlParameter[]
            {
                new SqlParameter("@pro_sal", SqlDbType.VarChar, 12)
            };
            array[0].Value = userName;
            return Supplier.Data.Extensions.DbHelper.GetStoredProcedureDataSet("pos_Pass95OrderDetails", array).Tables[0];
        }
        #endregion
    }

}

