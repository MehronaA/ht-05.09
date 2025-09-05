using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentService
{
    List<Student> GetStudents();
    int CreateStudent(Student student);
    int UpdateStudent(Student student);
    int DeleteStudent(int id);
}
