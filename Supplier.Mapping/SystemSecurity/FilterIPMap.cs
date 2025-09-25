/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using Supplier.Domain.Entity.SystemSecurity;
using System.Data.Entity.ModelConfiguration;

namespace Supplier.Mapping.SystemSecurity
{
    public class FilterIPMap : EntityTypeConfiguration<FilterIPEntity>
    {
        public FilterIPMap()
        {
            this.ToTable("Sys_FilterIP");
            this.HasKey(t => t.F_Id);
        }
    }
}
