using System.ComponentModel.DataAnnotations;

namespace DevSecOpsTaskManagementAPI.DTOs
{
    public class CreateTaskDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Todo";

        [Required]
        public string Priority { get; set; } = "Medium";

        [Required]
        public int UserId { get; set; }
    }
}