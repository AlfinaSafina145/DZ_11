using System;

namespace DZ_13_1
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string Developer { get; }
        public string Organization { get; }

        public DeveloperInfoAttribute(string developer, string organization)
        {
            Developer = developer;
            Organization = organization;
        }
    }
}
