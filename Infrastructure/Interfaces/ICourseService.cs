using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICourseService
{
    void Create(Course course);
    List<Course> GetAll();
    Course? GetById(int id);
    void Update(Course course);
    void Delete(int id);
}
