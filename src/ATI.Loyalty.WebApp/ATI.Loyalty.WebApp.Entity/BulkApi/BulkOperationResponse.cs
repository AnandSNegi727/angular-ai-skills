using System;

namespace ATI.Loyalty.WebApp.Entity.BulkApi
{
    [Serializable]
    public class BulkOperationResponse
    {
        /// <summary>
        ///     The Id of the bulk.
        /// </summary>
        public Guid BulkID { set; get; }

        /// <summary>
        ///     The Id of the bulk operation.
        /// </summary>
        public string OperationName { set; get; }

        /// <summary>
        ///     The request url of the operation.
        /// </summary>
        public string RequestUrl { set; get; }

        /// <summary>
        ///     The bulkOperation request method type.
        /// </summary>
        public string HttpMethod { set; get; }

        /// <summary>
        ///     The collection of headers of the operation response.
        /// </summary>
        public string RequestHeaders { set; get; }

        /// <summary>
        ///     The request body of the operation.
        /// </summary>
        public string Request { set; get; }

        /// <summary>
        ///     The httpStatus of the operation response.
        /// </summary>
        public int HttpStatus { set; get; }

        /// <summary>
        ///     The collection of headers of the operation response.
        /// </summary>
        public string ResponseHeaders { set; get; }

        /// <summary>
        ///     The response body of the operation.
        /// </summary>
        public string Response { set; get; }

        /// <summary>
        ///     Curent status of the operation.
        /// </summary>
        public int Status { set; get; }
    }

}
