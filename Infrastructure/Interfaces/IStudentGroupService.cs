using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentGroupService
{
    void AddStudentToGroup(StudentGroup studentgroup);
    List<StudentGroup> GetStudentsByGroup(int groupId);
    void UpdateStudentStatus(StudentGroup studentGroup);
    void DeleteStudentFromGroup(int studentId, int groupId);
}
