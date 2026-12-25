using System;

namespace StudentListImporter
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    // JSON-dan oxunan xam məlumat (hamısı mətndir)
    public class StudentDto
    {
        public string Name { get; set; }
        public string Age { get; set; }
        public string Email { get; set; }
    }

    public class InvalidAgeException : Exception
    {
        public int ElementIndex { get; set; }

        public InvalidAgeException(string message) : base(message) { }

        public InvalidAgeException(int elementIndex, string message) : base(message)
        {
            ElementIndex = elementIndex;
        }
    }

    public class DuplicateEmailException : Exception
    {
        public int ElementIndex { get; set; }

        public DuplicateEmailException(string email)
            : base("E-poçt artıq var: " + email) { }

        public DuplicateEmailException(int elementIndex, string email)
            : base("E-poçt artıq var: " + email)
        {
            ElementIndex = elementIndex;
        }
    }
}
