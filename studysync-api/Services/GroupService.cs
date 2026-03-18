using StudySync.DTOs;
using StudySync.Interfaces;
using StudySync.Models;

namespace StudySync.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly IUserRepository _userRepository;

        public GroupService(IGroupRepository groupRepository, IUserRepository userRepository)
        {
            _groupRepository = groupRepository;
            _userRepository = userRepository;
        }

        public List<GroupResponseDto> GetAllGroups()
        {
            return _groupRepository.GetAllGroups()
                .Select(g => MapToDto(g))
                .ToList();
        }

        public GroupResponseDto CreateGroup(CreateGroupDto dto)
        {
            var group = new Group 
            {  
                Name = dto.Name,
                Description = dto.Description,
            };

            var created = _groupRepository.CreateGroup(group);
            return MapToDto(created);
        }

        public GroupResponseDto? GetGroupById(int id)
        {
            var group = _groupRepository.GetGroupById(id);

            if (group == null)
                return null;

            return MapToDto(group);
        }

        public GroupMember AddMember(int groupId, AddGroupMmemberDto dto)
        {
            if (!_userRepository.UserExists(dto.UserId))
                throw new Exception("User not found");

            if (_groupRepository.MemberExists(groupId, dto.UserId))
                throw new Exception("User is already a member of this group");

            var member = new GroupMember
            {
                GroupId = groupId,
                UserId = dto.UserId,
            };

            return _groupRepository.AddMember(member);
        }

        public List<GroupMemberResponseDto> GetGroupMembers(int groupId)
        {
            return _groupRepository.GetGroupMembers(groupId)
                .Select(gm => new GroupMemberResponseDto
                {
                    GroupId = gm.GroupId,
                    JoinedAt = gm.JoinedAt,
                    User = new UserResponseDto 
                    { 
                        Id = gm.User.Id,
                        Name = gm.User.Name,
                        Email = gm.User.Email,
                        CreatedAt = gm.User.CreatedAt,
                    }
                }).ToList();               
        }

        private GroupResponseDto MapToDto(Group group)
        {
            return new GroupResponseDto
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description,
                CreatedAt = group.CreatedAt
            };
        }
    }
}
