using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CourseService : ICourseService
{
     private readonly DataContext context = new();

    public void Create(Course course)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into courses(title, description, durationweeks)
                        values (@Title, @Description, @DurationWeeks)
                        returning courseid";

            connection.ExecuteScalar<int>(sql, course);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при добавлении курса", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from courses
                        where courseid = @id";

            connection.Execute(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении курса", ex);
        }
    }

    public List<Course> GetAll()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * from courses";

            return connection.Query<Course>(sql).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении списка курсов", ex);
        }
    }

    public Course? GetById(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * from courses
                        where courseid = @id";

            return connection.QuerySingleOrDefault<Course>(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении курса по ID", ex);
        }
    }

    public void Update(Course course)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"update courses
                        set title = @Title,
                            description = @Description,
                            durationweeks = @DurationWeeks
                        where courseid = @CourseId";

            connection.Execute(sql, course);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при обновлении курса", ex);
        }
    }
}
