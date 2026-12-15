using System;

namespace DZ_11.Classes
{
    // Упр 14.2
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string Developer { get; }

        public string Date { get; set; }

        public DeveloperInfoAttribute(string developer)
        {
            Developer = developer;
        }
    }
}
