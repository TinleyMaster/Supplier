/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/

namespace Supplier.Code
{
    public class TreeSelectModel
    {
        public string id { get; set; }
        public string text { get; set; }
        public string parentId { get; set; }
        public object data { get; set; }
    }
}
