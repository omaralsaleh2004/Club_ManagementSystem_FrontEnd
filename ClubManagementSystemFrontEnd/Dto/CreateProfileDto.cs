using System.ComponentModel.DataAnnotations;

public class CreateProfileDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a player.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Please select a player position.")]
    public string PlayerPosition { get; set; } = string.Empty;

    [Range(1, 99, ErrorMessage = "Jersey number must be between 1 and 99.")]
    public int JerseyNumber { get; set; }

    [Required(ErrorMessage = "Please select a date of birth.")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }
}