using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp.Entity.BulkApi
{
    public class ApiResponse<T> where T : class
    {
        [JsonProperty("CorrelationId")]
        public Guid CorrelationID { get; set; }

        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("ModelType")]
        public string ModelType { get; set; }

        [JsonProperty("Result")]
        public List<T> Result { get; set; }
    }
}
