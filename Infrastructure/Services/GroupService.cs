using System;
using System.Text.RegularExpressions;
using Dapper;
using Infrastructure.Context;
using Domain.Entities;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class GroupService : IGroupService
{
    private readonly DataContext context = new();

    public void Create(Groupp group)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into groups(groupname, courseid, mentorid, startdate, enddate)
                        values (@GroupName, @CourseId, @MentorId, @StartDate, @EndDate)
                        returning groupid";

            connection.ExecuteScalar<int>(sql, group);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при создании группы", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from groups
                        where groupid = @id";

            connection.Execute(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении группы", ex);
        }
    }

    public List<Groupp> GetAll()
    {
        try
        {
            var connection = context.GetDbConnection();

           
            var groups = connection.Query<Groupp>("select * from groups").ToList();

            return groups;
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении списка групп", ex);
        }
    }

    public Groupp? GetById(int id)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select * from groups
                        where groupid = @id";

            return connection.QuerySingleOrDefault<Groupp>(sql, new { id });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении группы по ID", ex);
        }
    }

    public void Update(Groupp group)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"update groups
                        set groupname = @GroupName,
                            courseid = @CourseId,
                            mentorid = @MentorId,
                            startdate = @StartDate,
                            enddate = @EndDate
                        where groupid = @GroupId";

            connection.Execute(sql, group);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при обновлении группы", ex);
        }
    }
}
