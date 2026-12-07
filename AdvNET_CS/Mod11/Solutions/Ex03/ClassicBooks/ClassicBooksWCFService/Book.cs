using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace ClassicBooksWCFService
{
    [DataContract]
    public class Book
    {
        [DataMember]
        public string Title { get; set; }

        [DataMember]
        public string Author { get; set; }

        public Book()
            : this("", "")
        {
        }

        public Book(string title, string author)
        {
            this.Title = title;
            this.Author = author;
        }

        public Book(string tabDelimited)
        {
            string[] parsedData = tabDelimited.Split('\t');
            this.Title = parsedData[0];
            this.Author = parsedData[1];
        }

    }
}