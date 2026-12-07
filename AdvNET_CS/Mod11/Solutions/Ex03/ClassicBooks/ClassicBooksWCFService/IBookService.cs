using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using CoreWCF;     // .NET Framework version: using System.ServiceModel;
using System.Text;

namespace ClassicBooksWCFService
{
    [ServiceContract]
    public interface IBookService
    {
        [OperationContract]
        List<Book> GetAllBooks();

        [OperationContract]
        Book GetRandomBook();

    }




}
