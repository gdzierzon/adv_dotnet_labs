using System;
using System.Collections;
using System.Text;

namespace FamilyList
{
    class Person : IComparable<Person>
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        public Person()
        {

        }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return string.Format("{0} is {1}", Name, Age);
        }

        public int CompareTo(Person? other)
        {
             if (other == null) 
                return -1;  // people come first
            return string.Compare(Name, other.Name);
        }
    }
}
