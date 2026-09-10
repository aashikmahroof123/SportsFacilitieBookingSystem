using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class EventController : Controller
    {
        private readonly SportsFacilitiesBookingSystemContext db =
            new SportsFacilitiesBookingSystemContext();

        // GET: Event
        // Shows all events and allows searching by event type/sport
        public ActionResult Index(int? sportId)
        {
            // Event Type / Sport dropdown
            ViewBag.Sports = new SelectList(
                db.Sports
                    .OrderBy(s => s.SportName)
                    .ToList(),
                "SportID",
                "SportName",
                sportId
            );

            var events = db.Events
                .Include("Sport")
                .Where(e => e.Status != "Cancelled")
                .AsQueryable();

            // Search by Event Type
            if (sportId.HasValue)
            {
                events = events.Where(e => e.SportID == sportId.Value);
            }

            events = events.OrderBy(e => e.EventDate);

            return View(events.ToList());
        }


        // GET: Event/Details/5
        public ActionResult Details(int id)
        {
            var eventItem = db.Events
                .Include("Sport")
                .FirstOrDefault(e => e.EventID == id);

            if (eventItem == null)
            {
                return HttpNotFound();
            }

            return View(eventItem);
        }


        // GET: Event/Create
        public ActionResult Create()
        {
            ViewBag.FacilityID = new SelectList(
                db.Facilities
                    .Where(f => f.Status == "Available")
                    .OrderBy(f => f.FacilityName),
                "FacilityID",
                "FacilityName"
            );

            ViewBag.SportID = new SelectList(
                db.Sports
                    .OrderBy(s => s.SportName),
                "SportID",
                "SportName"
            );

            return View();
        }


        // POST: Event/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Event eventItem)
        {
            if (ModelState.IsValid)
            {
                db.Events.Add(eventItem);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.FacilityID = new SelectList(
                db.Facilities
                    .Where(f => f.Status == "Available")
                    .OrderBy(f => f.FacilityName),
                "FacilityID",
                "FacilityName",
                eventItem.FacilityID
            );

            ViewBag.SportID = new SelectList(
                db.Sports
                    .OrderBy(s => s.SportName),
                "SportID",
                "SportName",
                eventItem.SportID
            );

            return View(eventItem);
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