using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace TMS
{
    public class User
    {
        public int Id { get; set; }
        [MaxLength(200)]
        [MinLength(3)]
        public string Name { get; set; }
        [MaxLength(200)]
       
        [Required]
        public string? Email { get; set; }
       
       public string Password { get; set; }
        [MaxLength(200)]
        public string UserName { get; set; }
        public bool IsActive { get; set; }
       

        public ICollection<UserRole>UserRoles { get; set; }
        public ICollection<Project> Projects { get; set; }
        public ICollection<TaskApp> Tasks { get; set; }
        


    }
}
