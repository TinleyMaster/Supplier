/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using System;
using System.Data;
using System.Text;
using System.Threading;

namespace Supplier.Code
{
    public static partial class Ext
    {
        /// <summary>
        /// 获取格式化字符串，带时分秒，格式："yyyy-MM-dd HH:mm:ss"
        /// </summary>
        /// <param name="dateTime">日期</param>
        /// <param name="isRemoveSecond">是否移除秒</param>
        public static string ToDateTimeString(this DateTime dateTime, bool isRemoveSecond = false)
        {
            if (isRemoveSecond)
                return dateTime.ToString("yyyy-MM-dd HH:mm");
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 获取格式化字符串，带时分秒，格式："yyyy-MM-dd HH:mm:ss"
        /// </summary>
        /// <param name="dateTime">日期</param>
        /// <param name="isRemoveSecond">是否移除秒</param>
        public static string ToDateTimeString(this DateTime? dateTime, bool isRemoveSecond = false)
        {
            if (dateTime == null)
                return string.Empty;
            return ToDateTimeString(dateTime.Value, isRemoveSecond);
        }

        /// <summary>
        /// 获取格式化字符串，不带时分秒，格式："yyyy-MM-dd"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToDateString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd");
        }
        /// <summary>
        /// 获取格式化字符串，不带时分秒，格式："yyyy-MM-dd"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToDateString()
        {
            return DateTime.Now.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 获取格式化字符串，不带时分秒，格式："yyyy-MM-dd"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToDateString(this DateTime? dateTime)
        {
            if (dateTime == null)
                return string.Empty;
            return ToDateString(dateTime.Value);
        }

        /// <summary>
        /// 获取格式化字符串，不带年月日，格式："HH:mm:ss"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToTimeString(this DateTime dateTime)
        {
            return dateTime.ToString("HH:mm:ss");
        }

        /// <summary>
        /// 获取格式化字符串，不带年月日，格式："HH:mm:ss"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToTimeString(this DateTime? dateTime)
        {
            if (dateTime == null)
                return string.Empty;
            return ToTimeString(dateTime.Value);
        }

        /// <summary>
        /// 获取格式化字符串，带毫秒，格式："yyyy-MM-dd HH:mm:ss.fff"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToMillisecondString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }

        /// <summary>
        /// 获取格式化字符串，带毫秒，格式："yyyy-MM-dd HH:mm:ss.fff"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToMillisecondString(this DateTime? dateTime)
        {
            if (dateTime == null)
                return string.Empty;
            return ToMillisecondString(dateTime.Value);
        }

        /// <summary>
        /// 获取格式化字符串，不带时分秒，格式："yyyy年MM月dd日"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToChineseDateString(this DateTime dateTime)
        {
            return string.Format("{0}年{1}月{2}日", dateTime.Year, dateTime.Month, dateTime.Day);
        }

        /// <summary>
        /// 获取格式化字符串，不带时分秒，格式："yyyy年MM月dd日"
        /// </summary>
        /// <param name="dateTime">日期</param>
        public static string ToChineseDateString(this DateTime? dateTime)
        {
            if (dateTime == null)
                return string.Empty;
            return ToChineseDateString(dateTime.SafeValue());
        }

        /// <summary>
        /// 获取格式化字符串，带时分秒，格式："yyyy年MM月dd日 HH时mm分"
        /// </summary>
        /// <param name="dateTime">日期</param>
        /// <param name="isRemoveSecond">是否移除秒</param>
        public static string ToChineseDateTimeString(this DateTime dateTime, bool isRemoveSecond = false)
        {
            StringBuilder result = new StringBuilder();
            result.AppendFormat("{0}年{1}月{2}日", dateTime.Year, dateTime.Month, dateTime.Day);
            result.AppendFormat(" {0}时{1}分", dateTime.Hour, dateTime.Minute);
            if (isRemoveSecond == false)
                result.AppendFormat("{0}秒", dateTime.Second);
            return result.ToString();
        }

        /// <summary>
        /// 获取格式化字符串，带时分秒，格式："yyyy年MM月dd日 HH时mm分"
        /// </summary>
        /// <param name="dateTime">日期</param>
        /// <param name="isRemoveSecond">是否移除秒</param>
        public static string ToChineseDateTimeString(this DateTime? dateTime, bool isRemoveSecond = false)
        {
            if (dateTime == null)
                return string.Empty;
            return ToChineseDateTimeString(dateTime.Value);
        }
        /// <summary>
        /// 获取单号中的日期
        /// </summary>
        /// <returns></returns>
        public static string HandleDate()
        {
            string str = DateTime.Today.Year.ToString().Remove(0, 3);
            string text = DateTime.Today.Month.ToString();
            string text2 = DateTime.Today.Day.ToString();
            string text3 = str + text + text2;
            string empty = string.Empty;
            string text4 = text;
            if (text4 != null)
            {
                if (!(text4 == "10"))
                {
                    if (!(text4 == "11"))
                    {
                        if (text4 == "12")
                        {
                            text = "C";
                        }
                    }
                    else
                    {
                        text = "B";
                    }
                }
                else
                {
                    text = "A";
                }
            }
            if (int.Parse(text2) < 10)
            {
                text2 = "0" + text2;
            }
            return str + text + text2;
        }

        /// <summary>
        /// 获取单号
        /// </summary>
        /// <param name="obj">最大单号</param>
        /// <param name="subTyNo">单号开头字母</param>
        /// <returns></returns>
        public static string GetNo(object obj, string subTyNo)
        {
            string tyNo = "";
            string handleDate = Supplier.Code.Ext.HandleDate();
            if (object.Equals(obj, null))
            {
                tyNo = subTyNo + handleDate + "0001";
            }
            else
            {
                string dbDate = obj.ToString().Substring(2, 4);
                if (!dbDate.Equals(handleDate))
                    tyNo = subTyNo + handleDate + "0001";
                else
                {
                    int dbNum = int.Parse(obj.ToString().Remove(0, 6));
                    int tempNum = dbNum + 1;
                    string tempVal = string.Empty;
                    if (dbNum < 9)
                        tempVal = "000" + tempNum.ToString();
                    else if (dbNum == 9) tempVal = "0010";
                    else if (dbNum > 9 && dbNum < 99)
                        tempVal = "00" + tempNum.ToString();
                    else if (dbNum == 99) tempVal = "0100";
                    else
                        tempVal = "0" + tempNum.ToString();
                    tyNo = subTyNo + handleDate + tempVal;
                }//end else
            }//end else

            return tyNo;
        }

        public static string GetTINo(object obj, string subTyNo)
        {
            string tyNo = "";
            string handleDate = Supplier.Code.Ext.HandleDate();
            if (object.Equals(obj, null))
            {
                tyNo = subTyNo + handleDate + "0001";
            }
            else
            {
                string dbDate = obj.ToString().Substring(2, 4);
                if (!dbDate.Equals(handleDate))
                    tyNo = subTyNo + handleDate + "0001";
                else
                {
                    int dbNum = int.Parse(obj.ToString().Remove(0, 6));
                    int tempNum = dbNum + 1;
                    string tempVal = string.Empty;
                    if (dbNum < 9)
                        tempVal = "000" + tempNum.ToString();
                    else if (dbNum == 9) tempVal = "0010";
                    else if (dbNum > 9 && dbNum < 99)
                        tempVal = "00" + tempNum.ToString();
                    else if (dbNum == 99) tempVal = "0100";
                    else
                        tempVal = "0" + tempNum.ToString();
                    tyNo = subTyNo + handleDate + tempVal;
                }//end else
            }//end else
            return tyNo;
        }

        public static int WeekOfYear(DateTime currentDT)
        {
            int num = Convert.ToInt32(Convert.ToDateTime(currentDT.Year.ToString() + "- 1-1").DayOfWeek);
            int dayOfYear = currentDT.DayOfYear;
            int num2 = dayOfYear - (7 - num);
            int result;
            if (num2 <= 0)
            {
                result = 1;
            }
            else
            {
                int num3 = num2 / 7;
                if (num2 % 7 != 0)
                {
                    num3++;
                }
                result = num3 + 1;
            }
            return result;
        }

        public static string Number(int Length, bool Sleep)
        {
            if (Sleep)
            {
                Thread.Sleep(3);
            }
            string text = "";
            Random random = new Random();
            for (int i = 0; i < Length; i++)
            {
                text += random.Next(10).ToString();
            }
              return text;
        }


        public static string SwiftNumber(object obj,string date)
        {
            string result;
            if (!object.Equals(obj, DBNull.Value) && !object.Equals(obj, null))
            {
                int num = int.Parse(obj.ToString().Substring(8, 2));
                string text = obj.ToString().Substring(0, 8);
                if (text.Equals(date))
                {
                    if (num < 9)
                    {
                        result = "0" + (num + 1);
                        return result;
                    }
                    if (num >= 9)
                    {
                        result = string.Concat(num + 1);
                        return result;
                    }
                }
                result = "01";
            }
            else
            {
                result = "01";
            }
            return result;
        }


    }
}
