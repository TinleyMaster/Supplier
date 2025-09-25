using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supplier.Web.Areas.DispatchManage.Entitys
{
    /// <summary>
    /// 授权数据模型
    /// </summary>
    public class AuthData
    {
        /// <summary>
        /// 认证Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// 过期时间戳（Unix秒级）
        /// </summary>
        public long ExpiresTimestamp { get; set; }
    }
}