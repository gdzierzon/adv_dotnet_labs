using System;
using System.Collections.Generic;
using CoreWCF;      // .NET Framework version: using System.ServiceModel;

namespace ProductSelectorHost
{
    [ServiceContract]
    interface IProductSelector
    {
        [OperationContract]
        List<ProductInfo> GetProductsThatMatchPrice(double min, double max);
    }
}
