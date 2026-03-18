using StudySync.DTOs;
using StudySync.Models;

namespace StudySync.Interfaces
{
    public interface IGroupRepository
    {
        List<Group> GetAllGroups();
        Group CreateGroup(Group group);
        Group? GetGroupById(int id);
        GroupMember AddMember(GroupMember member);
        List<GroupMember> GetGroupMembers(int groupId);
        bool MemberExists(int groupId, int userId);
    }
}
