using System;
using System.Text.RegularExpressions;
using Dapper;
using Infrastructure.Context;

namespace Infrastructure.Services;

public class StatisticsService
{
    private readonly DataContext context = new();

    public void GetTotalStudentsCount()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select count(StudentId)
                        from students";

            var result = connection.ExecuteScalar<int>(sql);


            Console.WriteLine($"Oбщее количество студентов в учебном центре: {result}");
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении количество студентов ", ex);
        }
    }

    public void GetTotalGroupsCount()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select distinct count(GroupName)
                        from groups";

            var result = connection.ExecuteScalar<int>(sql);


            Console.WriteLine($"Oбщее количество уникальных групп: {result}");
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении количество уникальных групп ", ex);
        }
    }

    public void GetTotalCoursesCount()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select distinct count(title)
                        from courses";

            var result = connection.ExecuteScalar<int>(sql);


            Console.WriteLine($"Oбщее количество различных курсов: {result}");
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении количество различных курсов. ", ex);
        }
    }


    public void GetTotalMentorsCount()
    {
        try
        {
            var connection = context.GetDbConnection();

            var sql = @"select distinct count(FullName)
                        from mentors";

            var result = connection.ExecuteScalar<int>(sql);


            Console.WriteLine($"Oбщее количество наставников: {result}");
        }
        catch (Exception ex)
        {
            throw new Exception("Ошибка при получении количество наставников. ", ex);
        }
    }

    public List<DateTime> GetAllStartDates()
{
    try
    {
        var connection = context.GetDbConnection();

        var sql = @"select distinct startdate
                    from groups
                    order by startdate";

        var dates = connection.Query<DateTime>(sql).ToList();
        return dates;
    }
    catch (Exception ex)
    {
        throw new Exception("Ошибка при получении всех дат начала занятий", ex);
    }
}
}
