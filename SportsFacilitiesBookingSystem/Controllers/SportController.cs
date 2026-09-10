using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class SportController : Controller
    {
        private SportsFacilitiesBookingSystemContext db =
    new SportsFacilitiesBookingSystemContext();

        public ActionResult Index()
        {
            var sports = db.Sports
                .OrderBy(s => s.SportName)
                .ToList();

            return View(sports);
        }

        public ActionResult Details(int id)
        {
            var sport = db.Sports
                .FirstOrDefault(s => s.SportID == id);

            if (sport == null)
            {
                return HttpNotFound();
            }

            return View(sport);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }


}
