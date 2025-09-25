using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace Supplier.Code.Model
{
    public class ModelConvertHelper<T> where T : new()
    {
        public static IList<T> ConvertToModel(DataTable dt)
        {
            // 定义集合    
            IList<T> ts = new List<T>();

            if(dt==null)
            {
                return ts;
            }

            // 获得此模型的类型   
            Type type = typeof(T);
            string tempName = "";

            foreach (DataRow dr in dt.Rows)
            {
                T t = new T();
                // 获得此模型的公共属性      
                PropertyInfo[] propertys = t.GetType().GetProperties();
                foreach (PropertyInfo pi in propertys)
                {
                    tempName = pi.Name;  // 检查DataTable是否包含此列    

                    if (dt.Columns.Contains(tempName))
                    {
                        // 判断此属性是否有Setter      
                        if (!pi.CanWrite) continue;

                        object value = dr[tempName];
                        if (value != DBNull.Value)
                            pi.SetValue(t, value.ToString(), null);
                    }
                }
                ts.Add(t);
            }
            return ts;
        }


        public static IList<T> ConvertToEntityList(DataTable dt)
        {
            var list = new List<T>();
            //遍历DataTable中所有的数据行  
            foreach (DataRow dr in dt.Rows)
            {
                var entity = new T();
                // 获得此模型的公共属性      
                PropertyInfo[] propertys = entity.GetType().GetProperties();
                //遍历该对象的所有属性  
                foreach (PropertyInfo p in propertys)
                {
                    //将属性名称赋值给临时变量
                    string tmpName = p.Name;

                    //检查DataTable是否包含此列（列名==对象的属性名）    
                    if (!dt.Columns.Contains(tmpName)) continue;
                    //取值  
                    object value = dr[tmpName];
                    //如果非空，则赋给对象的属性  
                    if (value != DBNull.Value)
                    {
                        p.SetValue(entity, value, null);
                    }
                }
                //对象添加到泛型集合中  
                list.Add(entity);
            }
            return list;
        }

       
        public static T ConvertToEntity(DataTable dt)
        {
            var entity = new T();

            if (dt.Rows.Count==0)
            {
                return entity;
            }

            // 获得此模型的公共属性  
            var propertys = entity.GetType().GetProperties();

            //遍历该对象的所有属性  
            foreach (PropertyInfo p in propertys)
            {
                //将属性名称赋值给临时变量
                string tmpName = p.Name;

                //检查DataTable是否包含此列（列名==对象的属性名）    
                if (!dt.Columns.Contains(tmpName)) continue;
                //取值  
                object value = dt.Rows[0][tmpName];
                //如果非空，则赋给对象的属性  
                if (value != DBNull.Value)
                {
                    p.SetValue(entity, value.ToString(), null);
                }
            }

            return entity;
        }
    }

}
