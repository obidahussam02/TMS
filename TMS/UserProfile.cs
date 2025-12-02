using System.ComponentModel.DataAnnotations.Schema;

namespace TMS
{
    public class UserProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public int? DeparmentId { get; set; }
        [ForeignKey("DeparmentId")]
        public Deparment Deparment { get; set; }
    }
}
