namespace StudySync.Models
{
    public class GroupMember
    {
        public int UserId { get; set; }
        public int GroupId { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        //Navigation properties
        public User User { get; set; } = null!;
        public Group Group { get; set; } = null!;
    }
}
