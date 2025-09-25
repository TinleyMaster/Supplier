/*******************************************************************************
 * Copyright © 2019
 * 
 * Description:供应链平台
 *
*********************************************************************************/
using Supplier.Data;
using Supplier.Domain.Entity.SystemManage;
using System.Collections.Generic;

namespace Supplier.Domain.IRepository.SystemManage
{
    public interface IRoleRepository : IRepositoryBase<RoleEntity>
    {
        void DeleteForm(string keyValue);
        void SubmitForm(RoleEntity roleEntity, List<RoleAuthorizeEntity> roleAuthorizeEntitys, string keyValue);
    }
}
