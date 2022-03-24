namespace Entity
{
    public class AssetGroup
    {
        public long AssetGroupID { get; set; }
        public string Name { get; set; }
        public bool? Active { get; set; }
        public long AssetID { get; set; }
        public string AssetIdentifier { get; set; }
        public long PropertyID { get; set; }
    }
}
