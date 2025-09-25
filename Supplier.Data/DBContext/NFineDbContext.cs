/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Reflection;
using Supplier.Domain.Entity.PurchaseManage;
using Supplier.Domain.Entity.SystemManage;
using Supplier.Domain.Entity.SystemSecurity;

namespace Supplier.Data
{
    public class ZFineDbContext : DbContext
    {

        public ZFineDbContext()
            : base("ZFineDbContext")
        {
            this.Configuration.AutoDetectChangesEnabled = false;
            this.Configuration.ValidateOnSaveEnabled = false;
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<UserEntity> UserEntity { get; set; }

        public DbSet<UserLogOnEntity> UserLogOnEntity { get; set; }

        public DbSet<AreaEntity> AreaEntity { get; set; }

        public DbSet<ItemsDetailEntity> ItemsDetailEntity { get; set; }

        public DbSet<ItemsEntity> ItemsEntity { get; set; }

        public DbSet<ModuleButtonEntity> ModuleButtonEntity { get; set; }

        public DbSet<ModuleEntity> ModuleEntity { get; set; }

        public DbSet<OrganizeEntity> OrganizeEntity { get; set; }

        public DbSet<RoleAuthorizeEntity> RoleAuthorizeEntity { get; set; }

        public DbSet<RoleEntity> RoleEntity { get; set; }

        public DbSet<LogEntity> LogEntity { get; set; }
        public DbSet<ErrorLogEntity> ErrorLogEntity { get; set; }
        public DbSet<DbBackupEntity> DbBackupEntity { get; set; }

        public DbSet<FilterIPEntity> FilterIPEntity { get; set; }

        public DbSet<PurchaseEntity> PurchaseEntity { get; set; }

        public DbSet<PurchaseDetailEntity> PurchaseDetailEntity { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //string assembleFileName = Assembly.GetExecutingAssembly().CodeBase.Replace("Supplier.Data.DLL", "Supplier.Mapping.DLL").Replace("file:///", "");
            //Assembly asm = Assembly.LoadFile(assembleFileName);
            //var typesToRegister = asm.GetTypes()
            //.Where(type => !String.IsNullOrEmpty(type.Namespace))
            //.Where(type => type.BaseType != null && type.BaseType.IsGenericType && type.BaseType.GetGenericTypeDefinition() == typeof(EntityTypeConfiguration<>));
            //foreach (var type in typesToRegister)
            //{
            //    dynamic configurationInstance = Activator.CreateInstance(type);
            //    modelBuilder.Configurations.Add(configurationInstance);
            //}
            //base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoleEntity>().ToTable("Sys_Role", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<UserEntity>().ToTable("Sys_User", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<UserLogOnEntity>().ToTable("Sys_UserLogOn", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<RoleAuthorizeEntity>().ToTable("Sys_RoleAuthorize", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<ModuleButtonEntity>().ToTable("Sys_ModuleButton", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<ModuleEntity>().ToTable("Sys_Module", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<OrganizeEntity>().ToTable("Sys_Organize", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<ItemsDetailEntity>().ToTable("Sys_ItemsDetail", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<ItemsEntity>().ToTable("Sys_Items", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<AreaEntity>().ToTable("Sys_Area", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<LogEntity>().ToTable("Sys_Log", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<ErrorLogEntity>().ToTable("Sys_ErrorLog", "dbo").HasKey(u => u.ID);
            modelBuilder.Entity<DbBackupEntity>().ToTable("Sys_DbBackup", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<FilterIPEntity>().ToTable("Sys_FilterIP", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<PurchaseEntity>().ToTable("Sys_Purchase", "dbo").HasKey(u => u.F_Id);
            modelBuilder.Entity<PurchaseDetailEntity>().ToTable("Sys_PurchaseDetail", "dbo").HasKey(u => u.F_Id);
            base.OnModelCreating(modelBuilder);
        }
    }
}
