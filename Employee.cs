using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Standard_in_C_
{
    public class Employee
    {
        public string Name { get; set; }
        public string Role { get; set; }
        public string Info => $"{Name} is a {Role}";
        public string GetEmployee => $"  ";

    }
    public static class EmpstringExtension //
    {
        public static string ToTitlesCase(this string str) => char.ToUpper(str[0]) + str.Substring(1).ToLower();

    }
}
