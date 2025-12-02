using System.ComponentModel.DataAnnotations.Schema;

namespace TMS
{
    public class Activitylog
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public int  OldStatusId { get; set; }
        [ForeignKey("OldStatusId")]
        public TaskStatus oldstatus { get; set; }
        public int  NewStatusId { get; set; }
        [ForeignKey("NewStatusId")]
        public TaskStatus NewStatus { get; set; }
       
        public int  UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

    }
}
