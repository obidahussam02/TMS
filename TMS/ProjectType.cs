namespace TMS
{
    public class ProjectType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int code { get; set; }
        public ICollection<Project> Projects { get; set; }
        
    }
}
