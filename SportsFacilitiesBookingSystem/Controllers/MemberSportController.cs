using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class MemberSportController : Controller
    {
        private SportsFacilitiesBookingSystemContext db =
            new SportsFacilitiesBookingSystemContext();

        public ActionResult Index()
        {
            var data = db.MemberSports
                .Include("Member")
                .Include("Sport")
                .ToList();

            return View(data);
        }

        public ActionResult Create()
        {
            ViewBag.MemberID = new SelectList(
                db.Members,
                "MemberID",
                "FirstName");

            ViewBag.SportID = new SelectList(
                db.Sports,
                "SportID",
                "SportName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MemberSport memberSport)
        {
            if (ModelState.IsValid)
            {
                db.MemberSports.Add(memberSport);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.MemberID = new SelectList(
                db.Members,
                "MemberID",
                "FirstName",
                memberSport.MemberID);

            ViewBag.SportID = new SelectList(
                db.Sports,
                "SportID",
                "SportName",
                memberSport.SportID);

            return View(memberSport);
        }
    }
}