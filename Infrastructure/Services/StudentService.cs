using System;
using System.Data;
using Dapper;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly DataContext _context = new();
    public List<Student> GetStudents()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from students";
        return connection.Query<Student>(cmd).ToList();
    }
    public int CreateStudent(Student student)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into students(firstName,lastName,age,birthDate,email,phone,gender,address) values(@firstName,@lastName,@age,@birthDate,@email,@phone,@gender,@address)";
        return connection.Execute(cmd, student);
    }
    public int UpdateStudent(Student student)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update students set firstName=@firstName,lastName=@lastName,age=@age,birthDate=@birthDate,email=@email,phone=@phone,gender=@gender,address=@address where id =@id";
        return connection.Execute(cmd, student);
    }
    public int DeleteStudent(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from students where id =@id";
        return connection.Execute(cmd, new { id });
    }
    
    
}
