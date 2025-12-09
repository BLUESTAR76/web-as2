using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RankMyWork.Models
{
    [Table("Works")] 
    public class Work
    {
        [Key] 
        public int Id { get; set; } 

        [Required(ErrorMessage = "The title of the work cannot be empty")]
        [StringLength(100, ErrorMessage = "The title cannot exceed 100 characters")]
        public string Title { get; set; } 

        [Required(ErrorMessage = "The type of work cannot be empty")]
        [StringLength(10, ErrorMessage = "The type must be image/video")]
        public string Type { get; set; } 

        [Required(ErrorMessage = "The work link cannot be empty")]
        public string Url { get; set; } 

        [Required(ErrorMessage = "The submitter cannot be empty")]
        [StringLength(50, ErrorMessage = "The contributor's name cannot exceed 50 characters.")]
        public string Uploader { get; set; } 

        public int ViewCount { get; set; } = 0; 

        public int LikeCount { get; set; } = 0; 

        [DataType(DataType.DateTime)]
        public DateTime SubmitTime { get; set; } = DateTime.Now; 
    }
}