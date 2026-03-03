using System;

namespace MDD4All.DataModeling.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class TypeReferenceToAttribute : Attribute
    {
        public TypeReferenceToAttribute(Type type) 
        {
            Type = type;
        }

        public Type Type { get; set; }
    }
}
