using System.Runtime.Serialization;

namespace ProductSelectorHost
{
    // .NET 10 version: the service returns a list of data contracts instead of a
    // DataSet. DataSets do not round-trip through the modern WCF client tools
    // (the generated proxy exposes raw XML instead of a DataSet).
    [DataContract]
    public class ProductInfo
    {
        [DataMember]
        public int ProductId { get; set; }

        [DataMember]
        public string ProductName { get; set; } = "";

        [DataMember]
        public decimal? UnitPrice { get; set; }
    }
}
