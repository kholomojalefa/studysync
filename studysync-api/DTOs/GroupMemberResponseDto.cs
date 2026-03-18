namespace StudySync.DTOs
{
    public class GroupMemberResponseDto
    {
        public int GroupId { get; set; }
        public UserResponseDto User{ get; set; } = null;
        public DateTime JoinedAt { get; set; }
    }
}
