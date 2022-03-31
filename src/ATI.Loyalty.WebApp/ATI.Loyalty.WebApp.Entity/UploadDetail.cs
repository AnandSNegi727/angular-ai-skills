using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class UploadDetail
    {
        public bool IsReady { get; set; }
        public int ContentLength { get; set; }
        public int UploadedLength { get; set; }
        public string FileName { get; set; }
    }

    public class BatchUpload
    {
        public bool IsReady { get; set; }
        public Int64 ContentLength { get; set; }
        public Int64 UploadedLength { get; set; }
        public string FileName { get; set; }
    }
}
