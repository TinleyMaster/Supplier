using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supplier.Web.Areas.DispatchManage.Entitys
{
    public class ApiResult
    {
        [JsonProperty("code")]
        public int code { get; set; }

        [JsonProperty("message")]
        public string message { get; set; }

        [JsonProperty("data")]
        public ApiData data { get; set; }
    }

    public class ApiData
    {
        [JsonProperty("MF_ML")]
        public List<MF_ML> MF_ML { get; set; }

        [JsonProperty("TF_ML")]
        public List<TF_ML> TF_ML { get; set; }

        [JsonProperty("BILL_STATE")]
        public BillState BillState { get; set; }
    }

    public class BillState
    {
        [JsonProperty("READONLY")]
        public bool Readonly { get; set; }

        [JsonProperty("READONLY_REM")]
        public List<string> ReadonlyRem { get; set; }
    }
}