using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace XMLWriter
{
    struct Landmark
    {
        private static int _nextNum =1;

        public int ID;
        public string Name;
        public string Location;
        public int AttractionFactor;

        public Landmark(string n, string l, int af)
        {
            ID= _nextNum++;
            Name = n;
            Location = l;
            AttractionFactor = af;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Landmark[] list = new Landmark[4];
            list[0] = new Landmark("Statue of Liberty", "New York City, NY", 3);
            list[1] = new Landmark("Golden Gate Bridge", "San Francisco, CA", 3);
            list[2] = new Landmark("Old Faithful", "Yellowstone NP", 5);
            list[3] = new Landmark("Texas Stadium", "Dallas, Texas", 4);

            XmlTextWriter xw = new XmlTextWriter("Landmarks.xml", Encoding.ASCII);
            xw.Formatting = Formatting.Indented;
            xw.WriteStartDocument();
            xw.WriteStartElement("Landmarks");
            
            foreach (Landmark mark in list)
            {
                xw.WriteStartElement("Attraction");
                xw.WriteAttributeString("ID", mark.ID.ToString());
                xw.WriteStartElement("Name");
                xw.WriteString(mark.Name);
                xw.WriteEndElement();
                xw.WriteStartElement("Location");
                xw.WriteString(mark.Name);
                xw.WriteEndElement();
                xw.WriteStartElement("StarQuality");
                xw.WriteString(mark.AttractionFactor.ToString());
                xw.WriteEndElement();
                xw.WriteEndElement();  // Attraction
            }

            xw.WriteEndElement();
            xw.WriteEndDocument();
            xw.Close();
        }
    }
}
