using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using MyStik.TimeTable.Data;
using MyStik.TimeTable.DataServices;
using MyStik.TimeTable.Web.Helpers;
using MyStik.TimeTable.Web.Models;
using MyStik.TimeTable.Web.Services;

namespace MyStik.TimeTable.Web.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [HandleError]
    public class BaseController : Controller
    {
        /// <summary>
        /// 
        /// </summary>
        protected readonly TimeTableDbContext Db = new TimeTableDbContext();
        /// <summary>
        /// 
        /// </summary>
        protected readonly ActivityService ActivityService;

        /// <summary>
        /// 
        /// </summary>
        protected readonly SemesterService SemesterService;

        protected readonly MemberService MemberService;

        /// <summary>
        /// 
        /// </summary>
        protected readonly CascadingDeleteService DeleteService;

        protected readonly StudentService StudentService;

        /// <summary>
        /// 
        /// </summary>
        protected IdentifyConfig.ApplicationUserManager _userManager;

        /// <summary>
        /// 
        /// </summary>
        protected ApplicationUser _appUser;

        /// <summary>
        /// 
        /// </summary>
        public class SelectionHelper
        {
            /// <summary>
            /// 
            /// </summary>
            public string Text { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public int Value { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected BaseController()
        {
            ActivityService = new ActivityService(Db);
            SemesterService = new SemesterService(Db);
            DeleteService = new CascadingDeleteService(Db);
            StudentService = new StudentService(Db);
            MemberService = new MemberService(Db);
        }

        /// <summary>
        /// 
        /// </summary>
        public IdentifyConfig.ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? 
                    (_userManager = HttpContext.GetOwinContext().GetUserManager<IdentifyConfig.ApplicationUserManager>());
            }
            protected set { _userManager = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ApplicationUser AppUser
        {
            get { return _appUser ?? (_appUser = UserManager.FindByName(User.Identity.Name)); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected ApplicationUser GetCurrentUser()
        {
            return UserManager.FindByName(User.Identity.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="callback"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        protected override IAsyncResult BeginExecuteCore(AsyncCallback callback, object state)
        {
            string cultureName = null;

            // Attempt to read the culture cookie from Request
            var cultureCookie = Request.Cookies["_culture"];
            if (cultureCookie != null)
                cultureName = cultureCookie.Value;
            else
                cultureName = Request.UserLanguages != null && Request.UserLanguages.Length > 0 ?
                        Request.UserLanguages[0] :  // obtain it from HTTP header AcceptLanguages
                        null;
            // Validate culture name
            cultureName = CultureHelper.GetImplementedCulture(cultureName); // This is safe

            // Modify current thread's cultures            
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(cultureName);
            Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;

            return base.BeginExecuteCore(callback, state);
        }
    }
}