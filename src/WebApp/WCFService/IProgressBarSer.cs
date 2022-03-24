using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using WCFService.Model;

namespace WCFService
{
    [ServiceContract]
    public interface IProgressBarSer
    {
        #region [ Normal ]

        [OperationContract(IsOneWay = false)]
        void UploadfileContent(Guid guid, int ContentLength);
        
        [OperationContract(IsOneWay = false)]
        Int64 StartProcess(Guid guid, string filePath, string fileName = "");

        [OperationContract(IsOneWay = true)]
        void StartReProcess(Guid guid, Int64 UploadId,string source, long propertyId, string user,string authorizerid, bool dapOverride = false);

        [OperationContract]
        ProcessStatus GetProcessPrecentage(Guid guid);

        [OperationContract]
        void ProcessComplete(Guid guid);
        #endregion
    }
}
