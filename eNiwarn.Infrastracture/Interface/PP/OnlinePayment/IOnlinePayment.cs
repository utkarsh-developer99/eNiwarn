using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace eNiwarn.Infrastructure.Interface.PP.OnlinePayment
{
    public interface IOnlinePayment 
    {
        /// <summary>
        /// Get all payment list which is paid by user/PP
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        Task<(List<Domain.Entities.Payment.OnlinePayment>, int, string)> GetListForUserId(int UserId);
       
        /// <summary>
        /// Get all payment list which is paid for Application 
        /// </summary>
        /// <param name="AppCode"></param>
        /// <returns></returns>
        Task<(List<Domain.Entities.Payment.OnlinePayment>, int, string)> GetListForAppCode(long AppCode);
       
        /// <summary>
        ///Get Unique record based on Application Code and  MerchantBatchCode
        /// </summary>
        /// <param name="AppCode"></param>
        /// <param name="MerchantBatchCode"></param>
        /// <returns></returns>
        Task<(Domain.Entities.Payment.OnlinePayment, int, string)> Populate(long AppCode,string MerchantBatchCode);

        /// <summary>
        ///Get Unique record based on Application Code and  MerchantBatchCode
        /// </summary>
        /// <param name="AppCode"></param>
        /// <param name="MerchantBatchCode"></param>
        /// <returns></returns>
        Task<(Domain.Entities.Payment.OnlinePayment, int, string)> Populate(string MerchantBatchCode);

        /// <summary>
        /// Add payment
        /// </summary>
        /// <param name="obj_OnlinePayment"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        Task<(int, string, string)> Add(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment,List<Domain.Entities.Payment.OnlinePaymentDetails> list);
        /// <summary>
        /// Update sent xml 
        /// </summary>
        /// <param name="obj_OnlinePayment"></param>
        /// <returns></returns>
        Task<(int, string, string)> SetSentXML(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment);
        /// <summary>
        /// Update Payment by response
        /// </summary>
        /// <param name="obj_OnlinePayment"></param>
        /// <returns></returns>
        Task<(int, string, string)> SetResponse(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment);
        /// <summary>
        /// Terminate Payment 
        /// /// </summary>
        /// <param name="obj_OnlinePayment"></param>
        /// <returns></returns>
        Task<(int, string, string)> Terminate(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment);




    }
}
