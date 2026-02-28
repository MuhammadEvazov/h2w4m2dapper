using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class StudentGroupService : IStudentGroupService
{
    private readonly DataContext context = new();

    public void AddStudentToGroup(StudentGroup studentGroup)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"insert into studentgroups(studentid, groupid, status)
                        values (@StudentId, @GroupId, @Status)
                        returning studentgroupid";

            connection.ExecuteScalar<int>(sql, studentGroup);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при добавлении студента в группу", ex);
        }
    }

    public List<StudentGroup> GetStudentsByGroup(int groupId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select s.studentid,
                               s.fullname,
                               s.email,
                               s.phone,
                               s.enrollmentdate
                        from students s
                        join studentgroups sg 
                            on s.studentid = sg.studentid
                        where sg.groupid = @groupId";

            return connection.Query<StudentGroup>(sql, new { groupId }).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении списка студентов группы", ex);
        }
    }

    public void UpdateStudentStatus(StudentGroup studentGroup)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"update studentgroups
                        set status = @Status
                        where studentid = @StudentId
                        and groupid = @GroupId";

            connection.Execute(sql, studentGroup);
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при обновлении статуса студента", ex);
        }
    }

    public void DeleteStudentFromGroup(int studentId, int groupId)
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"delete from studentgroups
                        where studentid = @studentId
                        and groupid = @groupId";

            connection.Execute(sql, new { studentId, groupId });
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при удалении студента из группы", ex);
        }
    }

}
