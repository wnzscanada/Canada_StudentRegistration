using System;
using System.Collections.Generic;
using System.Text;

namespace studentinfo
{
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleInitial { get; set; }
        public string Address { get; set; }
        public string Course { get; set; }
        public string Year { get; set; }
        public string image { get; set; }
        public object Image { get; internal set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public object Birthdate { get; internal set; }
        public int Age { get; set; }

    }
}
