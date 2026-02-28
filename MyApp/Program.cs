
using Domain.Entities;
using Infrastructure.Services;
using Infrastructure.Interfaces;

// Сервисы
StudentService studentService = new();
GroupService groupService = new();
CourseService courseService = new();
MentorService mentorService = new();
StudentGroupService studentGroupService = new();
StatisticsService statisticsService = new StatisticsService();

// statisticsService.GetTotalStudentsCount();

// statisticsService.GetTotalGroupsCount();

// statisticsService.GetTotalCoursesCount();

// statisticsService.GetTotalMentorsCount();

// var startDates = statisticsService.GetAllStartDates();
// Console.WriteLine("список всех уникальных дат начала занятий:");
// foreach (var s in startDates)
// {
//     Console.WriteLine(s);
// }
while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== MENU =====");
    Console.WriteLine("1. Students");
    Console.WriteLine("2. Groups");
    Console.WriteLine("3. Courses");
    Console.WriteLine("4. Mentors");
    Console.WriteLine("5. StudentGroups");
    Console.WriteLine("0. Exit");

    Console.Write("Enter number: ");
    var choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            StudentMenu(studentService);
            break;
        case 2:
            GroupMenu(groupService);
            break;
        case 3:
            CourseMenu(courseService);
            break;
        case 4:
            MentorMenu(mentorService);
            break;
        case 5:
            StudentGroupMenu(studentGroupService);
            break;
        case 0:
            return;
    }
}



void StudentMenu(StudentService service)
{
    while (true)
    {
        Console.WriteLine("===== STUDENTS =====");
        Console.WriteLine("1. Get All");
        Console.WriteLine("2. Get By Id");
        Console.WriteLine("3. Add");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("0. Back");

        Console.Write("Enter number: ");
        var choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                GetAll();
                break;
            case 2:
                GetById();
                break;
            case 3:
                Add();
                break;
            case 4:
                Update();
                break;
            case 5:
                Delete();
                break;
            case 0:
                return;
        }
    }

    void GetAll()
    {
        var students = service.GetAll();
        foreach (var s in students)
            Console.WriteLine($"Id: {s.StudentId}, Name: {s.FullName}, Email: {s.Email}, Phone: {s.Phone}, Enrollment: {s.EnrollmentDate}");
    }

    void GetById()
    {
        Console.Write("Enter StudentId: ");
        int id = int.Parse(Console.ReadLine()!);

        var s = service.GetById(id);
        if (s == null)
        {
            Console.WriteLine("Student not found");
            return;
        }
        Console.WriteLine($"Id: {s.StudentId}, Name: {s.FullName}, Email: {s.Email}, Phone: {s.Phone}, Enrollment: {s.EnrollmentDate}");
    }

    void Add()
    {
        Console.Write("FullName: ");
        string name = Console.ReadLine()!;

        Console.Write("Email: ");
        string email = Console.ReadLine()!;

        Console.Write("Phone: ");
        string phone = Console.ReadLine()!;

        Console.Write("EnrollmentDate: ");
        DateTime date = DateTime.Parse(Console.ReadLine()!);

        service.Create(new Student
        {
            FullName = name,
            Email = email,
            Phone = phone,
            EnrollmentDate = date
        });
    }

    void Update()
    {
        Console.Write("StudentId: ");
        int id = int.Parse(Console.ReadLine()!);

        var s = service.GetById(id);
        if (s == null)
        {
            Console.WriteLine("Student not found");
            return;
        }

        Console.Write("FullName: ");
        s.FullName = Console.ReadLine()!;

        Console.Write("Email: ");
        s.Email = Console.ReadLine()!;

        Console.Write("Phone: ");
        s.Phone = Console.ReadLine()!;

        Console.Write("EnrollmentDate (yyyy-MM-dd): ");
        s.EnrollmentDate = DateTime.Parse(Console.ReadLine()!);

        service.Update(s);
    }

    void Delete()
    {
        Console.Write("StudentId: ");
        int id = int.Parse(Console.ReadLine()!);
        service.Delete(id);
    }
}


void GroupMenu(GroupService service)
{
    while (true)
    {
        Console.WriteLine("===== GROUPS =====");
        Console.WriteLine("1. Get All");
        Console.WriteLine("2. Get By Id");
        Console.WriteLine("3. Add");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("0. Back");

        var choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                GetAll();
                break;
            case 2:
                GetById();
                break;
            case 3:
                Add();
                break;
            case 4:
                Update();
                break;
            case 5:
                Delete();
                break;
            case 0:
                return;
        }
    }

    void GetAll()
    {
        var groups = service.GetAll();

        foreach (var g in groups)
            Console.WriteLine($"Id: {g.GroupId}, Name: {g.GroupName}, CourseId: {g.CourseId}, MentorId: {g.MentorId}, Start: {g.StartDate}, End: {g.EndDate}");
    }

    void GetById()
    {
        Console.Write("GroupId: ");
        int id = int.Parse(Console.ReadLine()!);

        var g = service.GetById(id);

        if (g == null)
        {
            Console.WriteLine("Group not found");
            return;
        }

        Console.WriteLine($"Id: {g.GroupId}, Name: {g.GroupName}, CourseId: {g.CourseId}, MentorId: {g.MentorId}, Start: {g.StartDate}, End: {g.EndDate}");
    }

    void Add()
    {
        Console.Write("GroupName: ");
        string name = Console.ReadLine()!;

        Console.Write("CourseId: ");
        int courseId = int.Parse(Console.ReadLine()!);

        Console.Write("MentorId: ");
        int mentorId = int.Parse(Console.ReadLine()!);

        Console.Write("StartDate (yyyy-MM-dd): ");
        DateTime start = DateTime.Parse(Console.ReadLine()!);

        Console.Write("EndDate (yyyy-MM-dd): ");
        DateTime end = DateTime.Parse(Console.ReadLine()!);

        service.Create(new Groupp
        {
            GroupName = name,
            CourseId = courseId,
            MentorId = mentorId,
            StartDate = start,
            EndDate = end
        });
    }

    void Update()
    {
        Console.Write("GroupId: ");
        int id = int.Parse(Console.ReadLine()!);

        var g = service.GetById(id);
        if (g == null)
        {
            Console.WriteLine("Group not found");
            return;
        }

        Console.Write("GroupName: ");
        g.GroupName = Console.ReadLine()!;

        Console.Write("CourseId: ");
        g.CourseId = int.Parse(Console.ReadLine()!);

        Console.Write("MentorId: ");
        g.MentorId = int.Parse(Console.ReadLine()!);

        Console.Write("StartDate (yyyy-MM-dd): ");
        g.StartDate = DateTime.Parse(Console.ReadLine()!);

        Console.Write("EndDate (yyyy-MM-dd): ");
        g.EndDate = DateTime.Parse(Console.ReadLine()!);

        service.Update(g);
    }

    void Delete()
    {
        Console.Write("GroupId: ");
        int id = int.Parse(Console.ReadLine()!);

        service.Delete(id);
    }
}

void CourseMenu(CourseService service)
{
    while (true)
    {
        Console.WriteLine("===== COURSES =====");
        Console.WriteLine("1. Get All");
        Console.WriteLine("2. Get By Id");
        Console.WriteLine("3. Add");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("0. Back");

        var choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                GetAll();
                break;
            case 2:
                GetById();
                break;
            case 3:
                Add();
                break;
            case 4:
                Update();
                break;
            case 5:
                Delete();
                break;
            case 0:
                return;
        }
    }

    void GetAll()
    {
        var courses = service.GetAll();
        foreach (var c in courses)
            Console.WriteLine($"Id: {c.CourseId}, Title: {c.Title}, Description: {c.Description}, DurationWeeks: {c.DurationWeeks}");
    }

    void GetById()
    {
        Console.Write("CourseId: ");
        int id = int.Parse(Console.ReadLine()!);

        var c = service.GetById(id);
        if (c == null)
        {
            Console.WriteLine("Course not found");
            return;
        }

        Console.WriteLine($"Id: {c.CourseId}, Title: {c.Title}, Description: {c.Description}, DurationWeeks: {c.DurationWeeks}");
    }

    void Add()
    {
        Console.Write("Title: ");
        string title = Console.ReadLine()!;

        Console.Write("Description: ");
        string desc = Console.ReadLine()!;

        Console.Write("DurationWeeks: ");
        int dur = int.Parse(Console.ReadLine()!);

        service.Create(new Course
        {
            Title = title,
            Description = desc,
            DurationWeeks = dur
        });
    }

    void Update()
    {
        Console.Write("CourseId: ");
        int id = int.Parse(Console.ReadLine()!);

        var c = service.GetById(id);
        if (c == null)
        {
            Console.WriteLine("Course not found");
            return;
        }

        Console.Write("Title: ");
        c.Title = Console.ReadLine()!;

        Console.Write("Description: ");
        c.Description = Console.ReadLine()!;

        Console.Write("DurationWeeks: ");
        c.DurationWeeks = int.Parse(Console.ReadLine()!);

        service.Update(c);
    }

    void Delete()
    {
        Console.Write("CourseId: ");
        int id = int.Parse(Console.ReadLine()!);
        service.Delete(id);
    }
}

void MentorMenu(MentorService service)
{
    while (true)
    {
        Console.WriteLine("===== MENTORS =====");
        Console.WriteLine("1. Get All");
        Console.WriteLine("2. Get By Id");
        Console.WriteLine("3. Add");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("0. Back");

        var choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                GetAll();
                break;
            case 2:
                GetById();
                break;
            case 3:
                Add();
                break;
            case 4:
                Update();
                break;
            case 5:
                Delete();
                break;
            case 0:
                return;
        }
    }

    void GetAll()
    {
        var mentors = service.GetAll();
        foreach (var m in mentors)
            Console.WriteLine($"Id: {m.MentorId}, Name: {m.FullName}, Email: {m.Email}, Phone: {m.Phone}, Specialization: {m.Specialization}");
    }

    void GetById()
    {
        Console.Write("MentorId: ");
        int id = int.Parse(Console.ReadLine()!);

        var m = service.GetById(id);
        if (m == null)
        {
            Console.WriteLine("Mentor not found");
            return;
        }
        Console.WriteLine($"Id: {m.MentorId}, Name: {m.FullName}, Email: {m.Email}, Phone: {m.Phone}, Specialization: {m.Specialization}");
    }

    void Add()
    {
        Console.Write("FullName: ");
        string name = Console.ReadLine()!;

        Console.Write("Email: ");
        string email = Console.ReadLine()!;

        Console.Write("Phone: ");
        string phone = Console.ReadLine()!;

        Console.Write("Specialization: ");
        string spec = Console.ReadLine()!;

        service.Create(new Mentor
        {
            FullName = name,
            Email = email,
            Phone = phone,
            Specialization = spec
        });
    }

    void Update()
    {
        Console.Write("MentorId: ");
        int id = int.Parse(Console.ReadLine()!);

        var m = service.GetById(id);
        if (m == null)
        {
            Console.WriteLine("Mentor not found");
            return;
        }

        Console.Write("FullName: ");
        m.FullName = Console.ReadLine()!;

        Console.Write("Email: ");
        m.Email = Console.ReadLine()!;

        Console.Write("Phone: ");
        m.Phone = Console.ReadLine()!;

        Console.Write("Specialization: ");
        m.Specialization = Console.ReadLine()!;

        service.Update(m);
    }

    void Delete()
    {
        Console.Write("MentorId: ");
        int id = int.Parse(Console.ReadLine()!);
        service.Delete(id);
    }
}

void StudentGroupMenu(StudentGroupService service)
{
    while (true)
    {
        Console.WriteLine("===== STUDENT GROUPS =====");
        Console.WriteLine("1. Add Student to Group");
        Console.WriteLine("2. Get Students by Group");
        Console.WriteLine("3. Update Student Status");
        Console.WriteLine("4. Delete Student from Group");
        Console.WriteLine("0. Back");

        var choice = int.Parse(Console.ReadLine()!);

        switch (choice)
        {
            case 1:
                AddStudentToGroup();
                break;
            case 2:
                GetStudentsByGroup();
                break;
            case 3:
                UpdateStudentStatus();
                break;
            case 4:
                DeleteStudentFromGroup();
                break;
            case 0:
                return;
        }
    }

    void AddStudentToGroup()
    {
        Console.Write("StudentId: ");
        int studentId = int.Parse(Console.ReadLine()!);

        Console.Write("GroupId: ");
        int groupId = int.Parse(Console.ReadLine()!);

        Console.Write("Status: ");
        string status = Console.ReadLine()!;

        service.AddStudentToGroup(new StudentGroup
        {
            StudentId = studentId,
            GroupId = groupId,
            Status = status
        });
    }

    void GetStudentsByGroup()
    {
        Console.Write("GroupId: "); 
        int groupId = int.Parse(Console.ReadLine()!);

        var list = service.GetStudentsByGroup(groupId);
        foreach (var sg in list)
            Console.WriteLine($"StudentId: {sg.StudentId}, GroupId: {sg.GroupId}, Status: {sg.Status}");
    }

    void UpdateStudentStatus()
    {
        Console.Write("StudentId: "); 
        int studentId = int.Parse(Console.ReadLine()!);

        Console.Write("GroupId: "); 
        int groupId = int.Parse(Console.ReadLine()!);
        
        Console.Write("New Status: "); 
        string status = Console.ReadLine()!;

        service.UpdateStudentStatus(new StudentGroup { StudentId = studentId, GroupId = groupId, Status = status });
    }

    void DeleteStudentFromGroup()
    {
        Console.Write("StudentId: "); 
        int studentId = int.Parse(Console.ReadLine()!);

        Console.Write("GroupId: "); 
        int groupId = int.Parse(Console.ReadLine()!);

        service.DeleteStudentFromGroup(studentId, groupId);
    }
}