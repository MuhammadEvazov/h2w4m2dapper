using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly DataContext context = new();
    public void Create(Student student)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into students(FullName, Email, Phone, EnrollmentDate)
                    values (@FullName, @Email, @Phone, @EnrollmentDate)
                    returning StudentId";

            connection.ExecuteScalar<int>(sql, student);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при добавлении студента", ex);
        }
    }


    public void Delete(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from students
                    where studentid = @id";

            connection.Execute(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении студента", ex);
        }
    }

    public List<Student> GetAll()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * from students";

            var students = connection.Query<Student>(sql).ToList();

            return students;
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении списка студентов", ex);
        }
    }
    public Student? GetById(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * 
                    from students
                    where studentid = @id";

            var student = connection.QuerySingleOrDefault<Student>(sql, new { id });

            return student;
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении студента по ID", ex);
        }
    }

    public void Update(Student student)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"update students
                    set fullname = @FullName,
                        email = @Email,
                        phone = @Phone,
                        enrollmentdate = @EnrollmentDate
                    where studentid = @StudentId";

            connection.Execute(sql, student);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при обновлении студента", ex);
        }
    }
}
