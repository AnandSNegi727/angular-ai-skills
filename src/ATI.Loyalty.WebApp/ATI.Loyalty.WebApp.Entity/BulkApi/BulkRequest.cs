using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ATI.Loyalty.WebApp.Entity.BulkApi
{
    public class BulkRequest
    {
        [DataMember]
        public List<BulkOperationRequest> Requests { get; set; }
    }

    public enum HttpMethod
    {
        //
        // Summary:
        //     "Get"
        Get,
        //
        // Summary:
        //     "Delete"
        Delete,
        //
        // Summary:
        //     "Patch"
        Patch,
        //
        // Summary:
        //     "Post"
        Post,
        //
        // Summary:
        //     "Put"
        Put
    }

    public class BulkOperationRequest
    {
        private IDictionary<string, string> _headers;

        //
        // Summary:
        //     Id of the bulkOperation request
        [DataMember]
        public string Id { get; set; }

        //
        // Summary:
        //     List of the bulkOperation identifiers on which the current operation depends
        [DataMember]
        public IEnumerable<string> DependsOn { get; set; }

        //
        // Summary:
        //     The bulkOperation request method type ATI.EAPI.Framework.Marketing.Common.Enums.HttpMethod
        [DataMember]
        public HttpMethod Method { get; set; }

        //
        // Summary:
        //     The url of bulkOperation request endpoint
        [DataMember]
        public string Url { get; set; }

        //
        // Summary:
        //     The dictionary of the bulkOperation request headers
        [DataMember]
        public IDictionary<string, string> Headers
        {
            get
            {
                return _headers ?? (_headers = new Dictionary<string, string>());
            }
            set
            {
                _headers = value;
            }
        }

        //
        // Summary:
        //     The bulkOperation request body
        [DataMember]
        public object Body { get; set; }
    }
}
