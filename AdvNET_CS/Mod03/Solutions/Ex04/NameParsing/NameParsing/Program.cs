using System;
using System.Collections.Generic;
using System.Text;

namespace NameParsing
{
    class Program
    {
        static void Main(string[] args)
        {
            string name;
            Console.Write("Enter name: ");
            name = Console.ReadLine() ?? "";

            Console.WriteLine();

            string prefix = GetPrefix(name);
            if (prefix != "")
            {
                name = name.Substring(prefix.Length);
            }

            string suffix = GetSuffix(name);
            if (suffix != "")
            {
                name = name.Substring(0, name.Length - suffix.Length - 2);
            }

            string[] tokens = name.Split(null);

            string revName = tokens[tokens.Length - 1] + ", ";
            revName += string.Join(" ", tokens, 0, tokens.Length - 1);

            Console.WriteLine(revName);
            Console.WriteLine("Prefix: {0}", prefix != "" ? prefix : "None");
            Console.WriteLine("Suffix: {0}", suffix != "" ? suffix : "None");
        }

        private static string GetPrefix(string name)
        {
            string[] allowable = {"Mr.", "Mrs.", "Ms.", "Dr."};
            foreach (string prefix in allowable)
            {
                if (name.StartsWith(prefix))
                {
                    return prefix;
                }
            }
            return "";
        }

        private static string GetSuffix(string name)
        {
            string[] allowable = { "Jr.", "Sr.", "Ph.D."};
            foreach (string suffix in allowable)
            {
                if (name.EndsWith(suffix))
                {
                    return suffix;
                }
            }
            return "";
        }
    }
}
