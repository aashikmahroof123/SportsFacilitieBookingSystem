using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class FacilityController : Controller
    {
        private readonly SportsFacilitiesBookingSystemContext db =
            new SportsFacilitiesBookingSystemContext();

        // GET: Facility
        public ActionResult Index()
        {
            var facilities = db.Facilities
                .Where(f => f.Status == "Available")
                .OrderBy(f => f.FacilityName)
                .ToList();

            return View(facilities);
        }

        // GET: Facility/Details/5
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(
                    System.Net.HttpStatusCode.BadRequest);
            }

            var facility = db.Facilities
                .FirstOrDefault(f => f.FacilityID == id.Value);

            if (facility == null)
            {
                return HttpNotFound();
            }

            return View(facility);
        }

        // GET: Facility/Search
        [HttpGet]
        public ActionResult Search()
        {
            ViewBag.Sports = new SelectList(
                db.Sports
                    .OrderBy(s => s.SportName)
                    .ToList(),
                "SportID",
                "SportName"
            );

            return View();
        }

        // POST: Facility/Search
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Search(
            int? sportId,
            string facilityType,
            string location,
            DateTime? bookingDate,
            TimeSpan? startTime,
            TimeSpan? endTime)
        {
            ViewBag.Sports = new SelectList(
                db.Sports
                    .OrderBy(s => s.SportName)
                    .ToList(),
                "SportID",
                "SportName",
                sportId
            );

            var facilities = db.Facilities
                .Where(f => f.Status == "Available")
                .AsQueryable();

            // Sport filter
            if (sportId.HasValue)
            {
                facilities = facilities.Where(f =>
                    f.FacilitySports.Any(fs =>
                        fs.SportID == sportId.Value));
            }

            // Facility type filter
            if (!string.IsNullOrWhiteSpace(facilityType))
            {
                facilities = facilities.Where(f =>
                    f.FacilityType.Contains(facilityType));
            }

            // Location filter
            if (!string.IsNullOrWhiteSpace(location))
            {
                facilities = facilities.Where(f =>
                    f.Location.Contains(location));
            }

            var result = facilities.ToList();

            // Validate time
            if (startTime.HasValue &&
                endTime.HasValue &&
                endTime.Value <= startTime.Value)
            {
                ModelState.AddModelError(
                    "",
                    "End time must be later than start time."
                );
            }

            // Check booking availability
            if (bookingDate.HasValue &&
                startTime.HasValue &&
                endTime.HasValue &&
                endTime.Value > startTime.Value)
            {
                DateTime selectedDate = bookingDate.Value.Date;

                result = result
                    .Where(f => !db.Bookings.Any(b =>
                        b.FacilityID == f.FacilityID &&
                        b.BookingDate.HasValue &&
                        DbFunctions.TruncateTime(b.BookingDate.Value)
                            == selectedDate &&
                        b.BookingStatus != "Cancelled" &&
                        b.StartTime.HasValue &&
                        b.EndTime.HasValue &&
                        startTime.Value < b.EndTime.Value &&
                        endTime.Value > b.StartTime.Value
                    ))
                    .ToList();
            }

            ViewBag.BookingDate = bookingDate;
            ViewBag.StartTime = startTime;
            ViewBag.EndTime = endTime;

            return View("SearchResults", result);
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