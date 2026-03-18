using StudySync.DTOs;
using StudySync.Models;

namespace StudySync.Interfaces
{
    public interface IGroupService
    {
        List<GroupResponseDto> GetAllGroups();
        GroupResponseDto CreateGroup(CreateGroupDto dto);
        GroupResponseDto? GetGroupById(int id);
        GroupMember AddMember(int groupId, AddGroupMmemberDto dto);
        List<GroupMemberResponseDto> GetGroupMembers(int groupId);
    }
}
