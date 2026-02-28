using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentService
{
    void Create(Student student);
    List<Student> GetAll();
    Student? GetById(int id);
    void Update(Student student);
    void Delete(int id);
}
