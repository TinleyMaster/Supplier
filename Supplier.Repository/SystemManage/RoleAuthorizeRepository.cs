/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using Supplier.Data;
using Supplier.Domain.Entity.SystemManage;
using Supplier.Domain.IRepository.SystemManage;
using Supplier.Repository.SystemManage;

namespace Supplier.Repository.SystemManage
{
    public class RoleAuthorizeRepository : RepositoryBase<RoleAuthorizeEntity>, IRoleAuthorizeRepository
    {
    }
}
