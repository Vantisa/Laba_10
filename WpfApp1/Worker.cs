using System;

namespace WpfApp1
{
    public class Worker
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }

        public Worker() { }

        public string FullName => $"{LastName} {FirstName}";

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public int Experience
        {
            get
            {
                var today = DateTime.Today;
                var exp = today.Year - HireDate.Year;
                if (HireDate.Date > today.AddYears(-exp)) exp--;
                return exp;
            }
        }
    }
}