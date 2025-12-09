using System;
using System.Linq;
using System.Web.Mvc;
using RankMyWork.Models;
using RankMyWork.Models.ViewModels;

namespace RankMyWork.Controllers
{
    public class WorksController : Controller
    {
        private readonly RankMyWorkDbContext _db = new RankMyWorkDbContext();

        #region 
        [HttpGet]
        public ActionResult GetWorks(string sortType = "comprehensive", string filterType = "all", int page = 1, int pageSize = 6)
        {
            IQueryable<Work> works = _db.Works;

            
            if (filterType != "all")
            {
                works = works.Where(w => w.Type == filterType);
            }


            switch (sortType)
            {
                case "like":
                    works = works.OrderByDescending(w => w.LikeCount);
                    break;
                case "view":
                    works = works.OrderByDescending(w => w.ViewCount);
                    break;
                case "time":
                    works = works.OrderByDescending(w => w.SubmitTime);
                    break;
                default:
                    works = works.OrderByDescending(w => w.ViewCount * 0.3 + w.LikeCount * 0.7); 
                    break;
            }


            var totalCount = works.Count();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            var paginatedWorks = works.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            
            var userKey = GetUserIdentifier();

           
            var workViewModels = paginatedWorks.Select(w => new WorkViewModel
            {
                Id = w.Id,
                Title = w.Title,
                Type = w.Type,
                Url = w.Url,
                Uploader = w.Uploader,
                ViewCount = w.ViewCount,
                LikeCount = w.LikeCount,
                SubmitTime = w.SubmitTime,
                IsLiked = _db.LikeRecords.Any(l => l.WorkId == w.Id && l.UserIdentifier == userKey)
            }).ToList();

            
            return Json(new
            {
                Success = true,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Works = workViewModels
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region 
        [HttpPost]
        public ActionResult RecordView(int workId)
        {
            var work = _db.Works.Find(workId);
            if (work == null)
            {
                return Json(new { Success = false, Message = "The work does not exist" });
            }

            work.ViewCount++;
            _db.SaveChanges();

            return Json(new { Success = true, NewViewCount = work.ViewCount });
        }
        #endregion

        #region 
        [HttpPost]
        public ActionResult RecordLike(int workId)
        {
            var userKey = GetUserIdentifier();
            var work = _db.Works.Find(workId);

            if (work == null)
            {
                return Json(new { Success = false, Message = "The work does not exist" });
            }

           
            if (_db.LikeRecords.Any(l => l.WorkId == workId && l.UserIdentifier == userKey))
            {
                return Json(new { Success = false, Message = "Already liked, cannot like again" });
            }

          
            _db.LikeRecords.Add(new LikeRecord
            {
                WorkId = workId,
                UserIdentifier = userKey
            });
            work.LikeCount++;
            _db.SaveChanges();

            return Json(new { Success = true, NewLikeCount = work.LikeCount });
        }
        #endregion

        #region 
        private string GetUserIdentifier()
        {
            
            if (Session["UserKey"] == null)
            {
                Session["UserKey"] = Guid.NewGuid().ToString();
            }
            return Session["UserKey"].ToString();
        }
        #endregion

        #region 
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
        #endregion
    }
}