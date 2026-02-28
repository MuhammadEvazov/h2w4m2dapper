using System;
using System.Data;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class MentorService : IMentorService
{
     private readonly DataContext context = new();

    public void Create(Mentor mentor)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into mentors(fullname, email, phone, specialization)
                        values (@FullName, @Email, @Phone, @Specialization)
                        returning mentorid";

            connection.ExecuteScalar<int>(sql, mentor);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при добавлении наставника", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from mentors
                        where mentorid = @id";

            connection.Execute(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении наставника", ex);
        }
    }

    public List<Mentor> GetAll()
    {
        try
        {
            var connection = context.GetDbConnection();

            return connection.Query<Mentor>("select * from mentors").ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении списка наставников", ex);
        }
    }

    public Mentor? GetById(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * from mentors
                        where mentorid = @id";

            return connection.QuerySingleOrDefault<Mentor>(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении наставника по ID", ex);
        }
    }

    public void Update(Mentor mentor)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"update mentors
                        set fullname = @FullName,
                            email = @Email,
                            phone = @Phone,
                            specialization = @Specialization
                        where mentorid = @MentorId";

            connection.Execute(sql, mentor);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при обновлении наставника", ex);
        }
    }
}
