using System;
using System.Linq;
using System.Web.Mvc;
using RankMyWork.Models;

namespace RankMyWork.Controllers
{
    public class HomeController : Controller
    {
        private readonly RankMyWorkDbContext _db = new RankMyWorkDbContext();

        public ActionResult Index()
        {
            InitTestData();
            return View();
        }


        public ActionResult Ranking()
        {
            return View();
        }


        public ActionResult Submit()
        {
            return View();
        }

      
        private void InitTestData()
        {
            if (_db.Works.Count() == 0)
            {
                _db.Works.AddRange(new[]
                {
            new Work
            {
                Title = "New Zealand Lakeside Photography",
                Type = "image",
                Url = "https://th.bing.com/th/id/R.5bc3c4fee51d97a51b3ef39b5ce5ace0?rik=jwKcN7MvTX5sMw&pid=ImgRaw&r=0", 
                Uploader = "Alice",
                SubmitTime = DateTime.Now.AddDays(-1)
            },
            new Work
            {
                Title = "Creative animated short film",
                Type = "video",
                Url = "https://player.bilibili.com/player.html?isOutside=true&aid=31750902&bvid=BV1SW411r7j8&cid=55526654&p=1",
                Uploader = "Bob",
                SubmitTime = DateTime.Now.AddDays(-2)
            },
            new Work
            {
                Title = "Popular fighting game",
                Type = "image",
                Url = "https://th.bing.com/th/id/R.2af4651a2b9b4bc52158df485f019912?rik=X8%2bMNOKZvRGhFQ&riu=http%3a%2f%2fossweb-img.qq.com%2fimages%2fchanpin%2ftgclub%2fpublic%2fa20150630yyrsy%2fnaruto_16_b.jpg&ehk=iULt18vtjb%2ffYpci68eJSgpGb2j4XtDL4GILjZ8j3sY%3d&risl=&pid=ImgRaw&r=0", 
                Uploader = "Charlie",
                SubmitTime = DateTime.Now.AddDays(-3)
            },
            new Work
            {
                Title = "Guitar singing and playing video",
                Type = "video",
                Url = "https://player.bilibili.com/player.html?isOutside=true&aid=663220841&bvid=BV16a4y1Q71h&cid=1326568174&p=1",
                Uploader = "David",
                SubmitTime = DateTime.Now.AddDays(-4)
            },
            new Work
            {
                Title = "Famous animated works",
                Type = "image",
                Url = "https://tse3.mm.bing.net/th/id/OIP.7jRy99Zo5kFPYPlrmkGiYwHaID?rs=1&pid=ImgDetMain&o=7&rm=3", 
                Uploader = "Ella",
                SubmitTime = DateTime.Now.AddDays(-5)
            },
             new Work
            {
                Title = "Travel vlog1",
                Type = "video",
                Url = "https://player.bilibili.com/player.html?isOutside=true&aid=115525225027386&bvid=BV1bzCcBoE26&cid=33888143917&p=1",
                Uploader = "Admn",
                SubmitTime = DateTime.Now.AddDays(-6)
            },
              new Work
            {
                Title = "Travel vlog2",
                Type = "video",
                Url = "https://player.bilibili.com/player.html?isOutside=true&aid=113216227118937&bvid=BV1H5xie8EJZ&cid=26051084586&p=1",
                Uploader = "Paul",
                SubmitTime = DateTime.Now.AddDays(-7)
            },
             new Work
            {
                Title = "Good meal",
                Type = "video",
                Url = "https://player.bilibili.com/player.html?isOutside=true&aid=115569969858348&bvid=BV1LuygBAEYJ&cid=34087829784&p=1",
                Uploader = "Frank",
                SubmitTime = DateTime.Now.AddDays(-8)
            },
            new Work
            {
                Title = "Travel vlog3",
                Type = "video",
                Url = "https://player.bilibili.com/player.html?isOutside=true&aid=115303564517238&bvid=BV1CrHwzUEJa&cid=32789758293&p=1",
                Uploader = "Frank",
                SubmitTime = DateTime.Now.AddDays(-9)
            },
            new Work
            {
                Title = "Funny photo",
                Type = "image",
                Url = "https://p3-sign.toutiaoimg.com/tos-cn-i-6w9my0ksvp/cfc31837593b4d24923b27f2854be451~tplv-tt-origin-web:gif.jpeg?_iz=58558&from=article.pc_detail&lk3s=953192f4&x-expires=1765446714&x-signature=1avk3nfpzWb7LO%2Fy%2BAzfF2j8ZfA%3D",
                Uploader = "Paul",
                SubmitTime = DateTime.Now.AddDays(-10)
            }
            });
                _db.SaveChanges();
            }
        }
    }
}
