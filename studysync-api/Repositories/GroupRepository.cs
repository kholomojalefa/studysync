using Microsoft.EntityFrameworkCore;
using StudySync.Data;
using StudySync.DTOs;
using StudySync.Interfaces;
using StudySync.Models;

namespace StudySync.Repositories
{
    public class GroupRepository : IGroupRepository
    {
        private readonly StudySyncDbContext _context;

        public GroupRepository(StudySyncDbContext context)
        {
            _context = context;
        }

        public List<Group> GetAllGroups() 
        { 
            return _context.Groups.ToList(); 
        }

        public Group CreateGroup(Group group)
        {
            _context.Groups.Add(group);
            _context.SaveChanges();
            return group;
        }

        public Group? GetGroupById(int id)
        {
            return _context.Groups.FirstOrDefault(g => g.Id == id);
        }

        public GroupMember AddMember(GroupMember member)
        {
            _context.GroupMembers.Add(member);
            _context.SaveChanges();
            return member;
        }

        public List<GroupMember> GetGroupMembers(int groupId)
        {
            return _context.GroupMembers
                .Include(gm => gm.User)
                .Where(gm => gm.GroupId == groupId)
                .ToList();
        }

        public bool MemberExists(int groupId, int userId)
        {
            return _context.GroupMembers
                .Any(gm => gm.GroupId == groupId && gm.UserId == userId);
        }
    }
}
