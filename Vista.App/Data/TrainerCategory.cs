using System.ComponentModel.DataAnnotations;

namespace Vista.App.Data;

public class TrainerCategory
{
    // The composite key is configured in TrainersDbContext.
    [Required]
    public int TrainerId { get; set; }

    [Required]
    [MaxLength(15)]
    public string CategoryCode { get; set; } = null!;

    public Trainer? Trainer { get; set; }
    public Category? Category { get; set; }
}
