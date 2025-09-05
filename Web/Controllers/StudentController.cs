using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/students")]
public class StudentController
{
    private readonly IStudentService _studentService = new StudentService();
    [HttpGet]
    public List<Student> GetStudents()
    {
        return _studentService.GetStudents();
    }
    [HttpPost]
    public int CreateStudent(Student student)
    {
        return _studentService.CreateStudent(student);
    }
    [HttpPut]
    public int UpdateStudent(Student student)
    {
        return _studentService.UpdateStudent(student);
    }
    [HttpDelete("{id:int}")]
    public int DeleteStudent(int id)
    {
        return _studentService.DeleteStudent(id);
    }

}
