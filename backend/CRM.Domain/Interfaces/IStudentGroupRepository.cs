using CRM.Domain.Entities;
namespace CRM.Domain.Interfaces;

public interface IStudentGroupRepository
{
    Task<List<StudentGroup>> GetGroups();
    Task<StudentGroup> GetGroupById(int id);
    Task<bool> AddGroup(StudentGroup group);
    Task<bool> UpdateGroup(StudentGroup group);
    Task<bool> DeleteGroup(int id);
}
