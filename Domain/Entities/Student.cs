using System;
using System.Diagnostics.Contracts;

namespace Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public int Gender { get; set; }
    public string Address { get; set; }
}
