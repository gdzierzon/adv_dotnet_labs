using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;

namespace ClassicBooksWCFService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class BookService : IBookService
    {
        //string defaultFileName = "books.txt";
        static Random rand = new Random();

        // .NET Framework version: HttpContext.Current.Server.MapPath("Books.txt")
        // (IIS-hosted). Now the file is copied next to the executable.
        static readonly string BooksFile = Path.Combine(AppContext.BaseDirectory, "Books.txt");

        // Books.txt is saved in the Windows-1252 code page. On .NET Framework,
        // Encoding.Default was that code page; on .NET 10 Encoding.Default is UTF-8,
        // which would garble names such as "García Márquez".
        static readonly Encoding Windows1252 = GetWindows1252();

        static Encoding GetWindows1252()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            return Encoding.GetEncoding(1252);
        }

        public List<Book> GetAllBooks()
        {
            List<Book> result = new List<Book>();
            using (StreamReader reader = new StreamReader(BooksFile, Windows1252, true))
            {
                while (!reader.EndOfStream)
                {
                    result.Add(new Book(reader.ReadLine()!));
                }
            }
            return result;
        }

        

        public Book GetRandomBook()
        {
            var allBooks = GetAllBooks();
            Thread.Sleep(3000);
            return allBooks[rand.Next(allBooks.Count)];
        }
    }
}
