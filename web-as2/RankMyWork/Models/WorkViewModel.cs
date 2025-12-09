using System;

namespace RankMyWork.Models.ViewModels
{
   
    public class WorkViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public string Uploader { get; set; }
        public int ViewCount { get; set; }
        public int LikeCount { get; set; }
        public DateTime SubmitTime { get; set; }
        public bool IsLiked { get; set; } 
    }
}