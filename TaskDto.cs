using System.ComponentModel.DataAnnotations;

public class TaskDto
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; }

    public string Description { get; set; }
}
