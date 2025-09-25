/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using Supplier.Domain.Entity.SystemManage;
using System.Data.Entity.ModelConfiguration;

namespace Supplier.Mapping.SystemManage
{
    public class RoleAuthorizeMap : EntityTypeConfiguration<RoleAuthorizeEntity>
    {
        public RoleAuthorizeMap()
        {
            this.ToTable("Sys_RoleAuthorize");
            this.HasKey(t => t.F_Id);
        }
    }
}
