/*******************************************************************************
 * Copyright © 2016
 * 
 * Description: MVC快速开发平台  FROM http://xmwxgn.com
 *
*********************************************************************************/
using Supplier.Domain.Entity.SystemManage;
using Supplier.Domain.IRepository.SystemManage;
using Supplier.Repository.SystemManage;
using System;
using System.Collections.Generic;
using System.Linq;
using ZFine.Domain.IRepository.SystemManage;
using ZFine.Repository.SystemManage;

namespace ZFine.Application.SystemManage
{
    public class ErrorLogApp
    {
        private IErrorLogRepository service = new ErrorLogRepository();

        public void SubmitForm(Exception ex)
        {
            try
            {
                ErrorLogEntity errorLogEntity = new ErrorLogEntity();
                errorLogEntity.Date = DateTime.Now;
                errorLogEntity.Message = ex.Message;
                errorLogEntity.Source = ex.Source;
                errorLogEntity.TargetSite = ex.TargetSite.Name;
                errorLogEntity.StackTrace = ex.StackTrace;
                service.Insert(errorLogEntity);
            }
            catch (Exception ex1)
            {

                throw;
            }
        }
    }
}
