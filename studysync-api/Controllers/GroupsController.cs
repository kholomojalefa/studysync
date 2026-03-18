using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySync.DTOs;
using StudySync.Interfaces;

namespace StudySync.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpGet]
        public IActionResult GetAllGroups()
        {
            var groups = _groupService.GetAllGroups();
            return Ok(groups);
        }

        [HttpPost]
        public IActionResult CreateGroup([FromBody] CreateGroupDto dto)
        {
            var group = _groupService.CreateGroup(dto);
            return CreatedAtAction(nameof(GetAllGroups), new { id = group.Id }, group);
        }

        [HttpPost("{groupId}/members")]
        public IActionResult AddMember(int groupId, [FromBody] AddGroupMmemberDto dto)
        {
            try
            {
                var member = _groupService.AddMember(groupId, dto);
                return Ok(member);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{groupId}/members")]
        public IActionResult GetGroupMembers(int groupId)
        {
            var members = _groupService.GetGroupMembers(groupId);
            return Ok(members);
        }
    }
}
