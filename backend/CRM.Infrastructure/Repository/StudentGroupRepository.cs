using CRM.Domain.Entities;
using CRM.Domain.Interfaces;
using CRM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repository;

public class StudentGroupRepository(AppDbContext appDbContext):IStudentGroupRepository
{
    private AppDbContext appDbContext1 = appDbContext;

    public async Task<bool> AddGroup(StudentGroup group)
    {
        appDbContext1.StudentGroups.Add(group);
        var res = await appDbContext1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteGroup(int id)
    {
        var author = await appDbContext1.StudentGroups.FirstOrDefaultAsync(x=>x.Id==id);
        if (author != null)
        {
            appDbContext1.StudentGroups.Remove(author);
        }
        var res = await appDbContext1.SaveChangesAsync();
        return res>0;
    }

    public async Task<StudentGroup> GetGroupById(int id)
    {
        var res = await appDbContext1.StudentGroups.FirstOrDefaultAsync(x=>x.Id==id);
        if (res == null)
        {
            return null!;
        }
        return res;
    }

    public Task<List<StudentGroup>> GetGroups()
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateGroup(StudentGroup group)
    {
        throw new NotImplementedException();
    }

}