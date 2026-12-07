using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

namespace AttributesLib
{
    [AttributeUsage(AttributeTargets.Class)]
    public class FormDescriptionAttribute : Attribute
    {
        public string Description { get; protected set; }

        public FormDescriptionAttribute(string description)
        {
            Description = description;
        } 
    }
}
