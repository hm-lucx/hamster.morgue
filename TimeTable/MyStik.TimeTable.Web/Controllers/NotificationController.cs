using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web.Mvc;
using Lib.Net.Http.WebPush;
using Lib.Net.Http.WebPush.Authentication;
using MyStik.TimeTable.Web.Models;
using Newtonsoft.Json;

namespace MyStik.TimeTable.Web.Controllers
{
    public class NotificationModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string Url { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public string Room { get; set; }
        public string Lecturer { get; set; }

        public string originDate { get; set; }

        public string originTime { get; set; }

        public string newDate { get; set; }

        public string newTime { get; set; }
        
        public string changeDate { get; set; }

        public string changeTime { get; set; }
    }

    public class NotificationController : BaseController
    {
        public ActionResult PersonalMessage()
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            ViewBag.Culture = culture;

            var model = new NotificationModel()
            {
                originDate = DateTime.Now.ToShortDateString(),
                newDate = DateTime.Now.ToShortDateString(),
                changeDate = DateTime.Now.ToShortDateString(),
                originTime = DateTime.Now.ToShortTimeString(),
                newTime = DateTime.Now.ToShortTimeString(),
                changeTime = DateTime.Now.ToShortTimeString(),
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult PersonalMessage(NotificationModel model)
        {
            return RedirectToAction("Index", "Home");
        }
    }
}