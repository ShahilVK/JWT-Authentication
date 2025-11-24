namespace TaskAuthApi.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public Guid CreatedBy { get; set; } // optional: who created it
    }
}
