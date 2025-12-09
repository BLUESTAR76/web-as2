using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RankMyWork.Models
{
    [Table("LikeRecords")]
    public class LikeRecord
    {
        [Key]
        public int Id { get; set; }

        public int WorkId { get; set; } 

        [ForeignKey("WorkId")]
        public virtual Work Work { get; set; } 

        [Required]
        [StringLength(50)]
        public string UserIdentifier { get; set; } 

        [DataType(DataType.DateTime)]
        public DateTime LikeTime { get; set; } = DateTime.Now; 
    }
}