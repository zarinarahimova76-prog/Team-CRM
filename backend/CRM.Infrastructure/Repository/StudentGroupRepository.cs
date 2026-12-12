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

    public async Task<List<StudentGroup>> GetGroups()
    {
        return await appDbContext1.StudentGroups.ToListAsync();
    }

    public async Task<bool> UpdateGroup(StudentGroup group)
{
        var group1 = await appDbContext1.StudentGroups.FirstOrDefaultAsync(x => x.Id == group.Id);
        if (group1 != null)
        {
            group1.Name = group.Name;
            group1.Description = group.Description;
            group1.StartDate = group.StartDate;
            group1.EndDate = group.EndDate;
            group1.IsActive = group.IsActive;   
        }

        var res = await appDbContext1.SaveChangesAsync();
        return res > 0;
    }
}

