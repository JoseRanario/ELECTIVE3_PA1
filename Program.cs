using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELECTIVE3_PA1
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
// Base class
class Person
{
    public string Name { get; set; }
}

// Derived class
class Student : Person
{
    public string Course { get; set; }
}
