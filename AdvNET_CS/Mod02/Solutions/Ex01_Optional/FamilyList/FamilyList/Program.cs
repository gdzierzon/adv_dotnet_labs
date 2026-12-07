using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FamilyList
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Person> myList = new List<Person>();
            StreamReader sr = new StreamReader(@"c:\AdvNET_CS\DataFiles\FamilyList.txt");

            while (!sr.EndOfStream)
            {
                string buf = sr.ReadLine()!;
                string name = buf.Substring(0, 15).Trim();
                int age = Convert.ToInt32(buf.Substring(15, 3).Trim());
                myList.Add(new Person(name, age));
            }
            sr.Close();

            myList.Sort();

            foreach (Person p in myList)
            {
                Console.WriteLine(p.ToString());
            }
        }
    }
}
