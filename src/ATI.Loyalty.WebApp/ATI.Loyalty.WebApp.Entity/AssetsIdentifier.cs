using System;

namespace Entity
{
    [Serializable]
    public class AssetsIdentifier
    {
        public long ID { get; set; }
        public string AssetIdentifier { get; set; }
        public long PropertyID { get; set; }
        public bool Active { get; set; }
    }
}
