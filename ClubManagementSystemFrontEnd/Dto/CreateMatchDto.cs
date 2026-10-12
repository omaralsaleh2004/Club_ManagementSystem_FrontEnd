
using System.ComponentModel.DataAnnotations;

namespace ClubManagementSystemFrontEnd.Dto
{
    public class CreateMatchDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a home team.")]
        public int HomeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select an away team.")]
        public int AwayId { get; set; }

        [Required(ErrorMessage = "Please enter the match location.")]
        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a match date.")]
        public DateTime? Date { get; set; }
    }
}
