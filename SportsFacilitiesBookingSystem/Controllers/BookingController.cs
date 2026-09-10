using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly SportsFacilitiesBookingSystemContext db =
        new SportsFacilitiesBookingSystemContext();

    // =========================
    // GET: Booking
    // =========================
    public ActionResult Index()
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId = Convert.ToInt32(Session["MemberID"]);

            var bookings = db.Bookings
                .Include(b => b.Member)
                .Include(b => b.Facility)
                .Where(b => b.MemberID == memberId)
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            return View(bookings);
        }


        // =========================================================
        // GET: Booking/Details/5
        // =========================================================
        public ActionResult Details(int? id)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!id.HasValue)
            {
                return HttpNotFound();
            }

            int memberId = Convert.ToInt32(Session["MemberID"]);

            var booking = db.Bookings
                .Include(b => b.Member)
                .Include(b => b.Facility)
                .FirstOrDefault(b =>
                    b.BookingID == id.Value &&
                    b.MemberID == memberId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            return View(booking);
        }


        // =========================================================
        // GET: Booking/Create
        //
        // facilityId = normal facility booking
        // eventId    = event booking
        // =========================================================
        public ActionResult Create(int? facilityId, int? eventId)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }


            // =====================================================
            // EVENT BOOKING
            // =====================================================
            if (eventId.HasValue)
            {
                var eventItem = db.Events
                    .Include("Facility")
                    .Include("Sport")
                    .FirstOrDefault(e => e.EventID == eventId.Value);

                if (eventItem == null)
                {
                    return HttpNotFound();
                }

                // Event must have a facility
                if (!eventItem.FacilityID.HasValue)
                {
                    TempData["Error"] =
                        "This event does not have a facility assigned.";

                    return RedirectToAction("Details",
                        "Event",
                        new { id = eventItem.EventID });
                }

                // Event status check
                if (eventItem.Status == "Cancelled")
                {
                    TempData["Error"] =
                        "This event has been cancelled.";

                    return RedirectToAction("Details",
                        "Event",
                        new { id = eventItem.EventID });
                }

                // Send event information to the view
                ViewBag.EventID = eventItem.EventID;
                ViewBag.EventName = eventItem.EventName;
                ViewBag.EventDescription = eventItem.Description;
                ViewBag.EventDate = eventItem.EventDate;
                ViewBag.EventStartTime = eventItem.StartTime;
                ViewBag.EventEndTime = eventItem.EndTime;
                ViewBag.EventRegistrationFee =
                    eventItem.RegistrationFee.GetValueOrDefault();

                ViewBag.IsEventBooking = true;

                // Automatically select the facility
                ViewBag.FacilityID = eventItem.FacilityID.Value;

                return View();
            }


            // =====================================================
            // NORMAL FACILITY BOOKING
            // =====================================================

            var facilities = db.Facilities
                .Where(f => f.Status == "Available")
                .OrderBy(f => f.FacilityName)
                .ToList();

            ViewBag.FacilityID = new SelectList(
                facilities,
                "FacilityID",
                "FacilityName",
                facilityId
            );

            ViewBag.IsEventBooking = false;

            return View();
        }


        // =========================================================
        // POST: Booking/Create
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            Booking booking,
            int? eventId)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);

            booking.MemberID = memberId;


            // =====================================================
            // CHECK IF THIS IS AN EVENT BOOKING
            // =====================================================

            Event eventItem = null;

            if (eventId.HasValue)
            {
                eventItem = db.Events
                    .Include("Facility")
                    .FirstOrDefault(e =>
                        e.EventID == eventId.Value);

                if (eventItem == null)
                {
                    return HttpNotFound();
                }

                if (eventItem.Status == "Cancelled")
                {
                    ModelState.AddModelError(
                        "",
                        "This event has been cancelled."
                    );
                }

                // Event automatically determines facility
                if (eventItem.FacilityID.HasValue)
                {
                    booking.FacilityID =
                        eventItem.FacilityID.Value;
                }
                else
                {
                    ModelState.AddModelError(
                        "",
                        "This event does not have a facility assigned."
                    );
                }
            }


            // =====================================================
            // VALIDATE FACILITY
            // =====================================================

            var facility = db.Facilities
                .FirstOrDefault(f =>
                    f.FacilityID == booking.FacilityID);

            if (facility == null)
            {
                ModelState.AddModelError(
                    "FacilityID",
                    "Please select a valid facility."
                );
            }


            // =====================================================
            // VALIDATE DATE
            // =====================================================

            if (!booking.BookingDate.HasValue)
            {
                ModelState.AddModelError(
                    "BookingDate",
                    "Please select a booking date."
                );
            }
            else
            {
                DateTime selectedDate =
                    booking.BookingDate.Value.Date;

                if (selectedDate < DateTime.Today)
                {
                    ModelState.AddModelError(
                        "BookingDate",
                        "Booking date cannot be in the past."
                    );
                }

                // For event booking, date must match event date
                if (eventItem != null &&
                    eventItem.EventDate.HasValue)
                {
                    if (selectedDate !=
                        eventItem.EventDate.Value.Date)
                    {
                        ModelState.AddModelError(
                            "BookingDate",
                            "The booking date must match the event date."
                        );
                    }
                }
            }


            // =====================================================
            // VALIDATE TIME
            // =====================================================

            if (!booking.StartTime.HasValue ||
                !booking.EndTime.HasValue)
            {
                ModelState.AddModelError(
                    "",
                    "Please select both start time and end time."
                );
            }
            else
            {
                // End time
                if (booking.EndTime.Value <=
                    booking.StartTime.Value)
                {
                    ModelState.AddModelError(
                        "EndTime",
                        "End time must be later than start time."
                    );
                }


                // =================================================
                // EVENT TIME
                // =================================================

                if (eventItem != null)
                {
                    if (eventItem.StartTime.HasValue &&
                        booking.StartTime.Value !=
                        eventItem.StartTime.Value)
                    {
                        ModelState.AddModelError(
                            "StartTime",
                            "The booking start time must match the event time."
                        );
                    }

                    if (eventItem.EndTime.HasValue &&
                        booking.EndTime.Value !=
                        eventItem.EndTime.Value)
                    {
                        ModelState.AddModelError(
                            "EndTime",
                            "The booking end time must match the event time."
                        );
                    }
                }


                // =================================================
                // FACILITY OPENING/CLOSING
                // Only relevant to normal facility booking
                // =================================================

                if (eventItem == null && facility != null)
                {
                    if (facility.OpeningTime.HasValue &&
                        booking.StartTime.Value <
                        facility.OpeningTime.Value)
                    {
                        ModelState.AddModelError(
                            "StartTime",
                            "The selected start time is before the facility opening time."
                        );
                    }

                    if (facility.ClosingTime.HasValue &&
                        booking.EndTime.Value >
                        facility.ClosingTime.Value)
                    {
                        ModelState.AddModelError(
                            "EndTime",
                            "The selected end time is after the facility closing time."
                        );
                    }
                }


                // =================================================
                // CHECK OVERLAPPING BOOKINGS
                // =================================================

                if (booking.BookingDate.HasValue)
                {
                    DateTime selectedDate =
                        booking.BookingDate.Value.Date;

                    bool alreadyBooked =
                        db.Bookings.Any(b =>
                            b.FacilityID ==
                            booking.FacilityID &&

                            b.BookingDate.HasValue &&

                            DbFunctions.TruncateTime(
                                b.BookingDate.Value) ==
                            selectedDate &&

                            b.BookingStatus !=
                            "Cancelled" &&

                            b.StartTime.HasValue &&
                            b.EndTime.HasValue &&

                            booking.StartTime.Value <
                            b.EndTime.Value &&

                            booking.EndTime.Value >
                            b.StartTime.Value
                        );

                    if (alreadyBooked)
                    {
                        ModelState.AddModelError(
                            "",
                            "This facility is already booked for the selected date and time."
                        );
                    }
                }


                // =================================================
                // CALCULATE PRICE
                // =================================================

                if (eventItem != null)
                {
                    // EVENT BOOKING
                    // Use RegistrationFee

                    booking.TotalAmount =
                        eventItem.RegistrationFee
                        .GetValueOrDefault();
                }
                else if (facility != null)
                {
                    // NORMAL FACILITY BOOKING
                    // Use PricePerHour

                    double hours =
                        (booking.EndTime.Value -
                         booking.StartTime.Value)
                        .TotalHours;

                    decimal price =
                        facility.PricePerHour
                        .GetValueOrDefault();

                    booking.TotalAmount =
                        price * (decimal)hours;
                }
            }


            // =====================================================
            // SAVE
            // =====================================================

            if (ModelState.IsValid)
            {
                // Generate BookingID
                // because BookingID is not IDENTITY

                int nextBookingID =
                    db.Bookings
                        .Select(b => (int?)b.BookingID)
                        .Max() ?? 0;

                booking.BookingID =
                    nextBookingID + 1;

                booking.BookingStatus =
                    "Pending";

                db.Bookings.Add(booking);

                db.SaveChanges();

                return RedirectToAction(
                    "Create",
                    "Payment",
                    new
                    {
                        bookingId =
                            booking.BookingID
                    }
                );
            }


            // =====================================================
            // IF VALIDATION FAILS
            // RELOAD EVENT INFORMATION
            // =====================================================

            if (eventItem != null)
            {
                ViewBag.IsEventBooking = true;

                ViewBag.EventID =
                    eventItem.EventID;

                ViewBag.EventName =
                    eventItem.EventName;

                ViewBag.EventDescription =
                    eventItem.Description;

                ViewBag.EventDate =
                    eventItem.EventDate;

                ViewBag.EventStartTime =
                    eventItem.StartTime;

                ViewBag.EventEndTime =
                    eventItem.EndTime;

                ViewBag.EventRegistrationFee =
                    eventItem.RegistrationFee
                        .GetValueOrDefault();

                ViewBag.FacilityID =
                    eventItem.FacilityID;

                return View(booking);
            }


            // =====================================================
            // NORMAL FACILITY BOOKING
            // =====================================================

            var facilities =
                db.Facilities
                    .Where(f =>
                        f.Status == "Available")
                    .OrderBy(f =>
                        f.FacilityName)
                    .ToList();

            ViewBag.FacilityID =
                new SelectList(
                    facilities,
                    "FacilityID",
                    "FacilityName",
                    booking.FacilityID
                );

            ViewBag.IsEventBooking = false;

            return View(booking);
        }


       
// =========================================================
// GET: Booking/Edit/5
// =========================================================
public ActionResult Edit(int? id)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!id.HasValue)
            {
                return HttpNotFound();
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);

            // Find the booking belonging to the logged-in member
            var booking =
                db.Bookings
                    .Include(b => b.Facility)
                    .FirstOrDefault(b =>
                        b.BookingID == id.Value &&
                        b.MemberID == memberId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            // Cancelled bookings cannot be edited
            if (booking.BookingStatus == "Cancelled")
            {
                TempData["Error"] =
                    "Cancelled bookings cannot be edited.";

                return RedirectToAction(
                    "Details",
                    new
                    {
                        id = booking.BookingID
                    });
            }

            // =====================================================
            // SEND FACILITY INFORMATION TO EDIT VIEW
            // =====================================================

            if (booking.Facility != null)
            {
                ViewBag.FacilityName =
                    booking.Facility.FacilityName;

                ViewBag.FacilityType =
                    booking.Facility.FacilityType;

                ViewBag.Location =
                    booking.Facility.Location;

                ViewBag.OpeningTime =
                    booking.Facility.OpeningTime;

                ViewBag.ClosingTime =
                    booking.Facility.ClosingTime;
            }

            return View(booking);
        }


    
// =========================================================
// POST: Booking/Edit/5
// =========================================================
[HttpPost]
[ValidateAntiForgeryToken]
public ActionResult Edit(Booking booking)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);

            // =====================================================
            // FIND EXISTING BOOKING
            // =====================================================

            var existingBooking =
                db.Bookings.FirstOrDefault(b =>
                    b.BookingID == booking.BookingID &&
                    b.MemberID == memberId);

            if (existingBooking == null)
            {
                return HttpNotFound();
            }

            // =====================================================
            // CANCELLED BOOKING CHECK
            // =====================================================

            if (existingBooking.BookingStatus == "Cancelled")
            {
                TempData["Error"] =
                    "Cancelled bookings cannot be edited.";

                return RedirectToAction(
                    "Details",
                    new
                    {
                        id = existingBooking.BookingID
                    });
            }

            // =====================================================
            // GET FACILITY FROM EXISTING BOOKING
            // =====================================================

            var facility =
                db.Facilities.FirstOrDefault(f =>
                    f.FacilityID ==
                    existingBooking.FacilityID);

            if (facility == null)
            {
                ModelState.AddModelError(
                    "",
                    "The facility for this booking could not be found."
                );
            }

            // =====================================================
            // VALIDATE BOOKING DATE
            // =====================================================

            if (!booking.BookingDate.HasValue)
            {
                ModelState.AddModelError(
                    "BookingDate",
                    "Please select a booking date."
                );
            }
            else if (
                booking.BookingDate.Value.Date <
                DateTime.Today)
            {
                ModelState.AddModelError(
                    "BookingDate",
                    "Booking date cannot be in the past."
                );
            }

            // =====================================================
            // VALIDATE START AND END TIME
            // =====================================================

            if (!booking.StartTime.HasValue ||
                !booking.EndTime.HasValue)
            {
                ModelState.AddModelError(
                    "",
                    "Please select both start time and end time."
                );
            }
            else
            {
                // =================================================
                // END TIME MUST BE AFTER START TIME
                // =================================================

                if (booking.EndTime.Value <=
                    booking.StartTime.Value)
                {
                    ModelState.AddModelError(
                        "EndTime",
                        "End time must be later than start time."
                    );
                }

                // =================================================
                // CHECK OPENING TIME
                // =================================================

                if (facility != null &&
                    facility.OpeningTime.HasValue &&
                    booking.StartTime.Value <
                    facility.OpeningTime.Value)
                {
                    ModelState.AddModelError(
                        "StartTime",
                        "The selected start time is before the facility opening time."
                    );
                }

                // =================================================
                // CHECK CLOSING TIME
                // =================================================

                if (facility != null &&
                    facility.ClosingTime.HasValue &&
                    booking.EndTime.Value >
                    facility.ClosingTime.Value)
                {
                    ModelState.AddModelError(
                        "EndTime",
                        "The selected end time is after the facility closing time."
                    );
                }

                // =================================================
                // CHECK OVERLAPPING BOOKINGS
                // =================================================

                if (booking.BookingDate.HasValue)
                {
                    DateTime selectedDate =
                        booking.BookingDate.Value.Date;

                    bool alreadyBooked =
                        db.Bookings.Any(b =>
                            b.BookingID !=
                            existingBooking.BookingID &&

                            b.FacilityID ==
                            existingBooking.FacilityID &&

                            b.BookingDate.HasValue &&

                            DbFunctions.TruncateTime(
                                b.BookingDate.Value) ==
                            selectedDate &&

                            b.BookingStatus !=
                            "Cancelled" &&

                            b.StartTime.HasValue &&
                            b.EndTime.HasValue &&

                            booking.StartTime.Value <
                            b.EndTime.Value &&

                            booking.EndTime.Value >
                            b.StartTime.Value
                        );

                    if (alreadyBooked)
                    {
                        ModelState.AddModelError(
                            "",
                            "This facility is already booked for the selected date and time."
                        );
                    }
                }
            }

            // =====================================================
            // SAVE CHANGES
            // =====================================================

            if (ModelState.IsValid)
            {
                // Update booking date
                existingBooking.BookingDate =
                    booking.BookingDate;

                // Update start time
                existingBooking.StartTime =
                    booking.StartTime;

                // Update end time
                existingBooking.EndTime =
                    booking.EndTime;

                // =================================================
                // RECALCULATE TOTAL AMOUNT
                // =================================================

                if (facility != null &&
                    booking.StartTime.HasValue &&
                    booking.EndTime.HasValue)
                {
                    double hours =
                        (
                            booking.EndTime.Value -
                            booking.StartTime.Value
                        ).TotalHours;

                    decimal pricePerHour =
                        facility.PricePerHour
                            .GetValueOrDefault();

                    existingBooking.TotalAmount =
                        pricePerHour *
                        (decimal)hours;
                }

                // =================================================
                // SAVE TO DATABASE
                // =================================================

                db.SaveChanges();

                TempData["Success"] =
                    "Booking details updated successfully.";

                return RedirectToAction(
                    "Details",
                    new
                    {
                        id =
                            existingBooking.BookingID
                    });
            }

            // =====================================================
            // IF VALIDATION FAILS
            // RELOAD FACILITY INFORMATION
            // =====================================================

            if (facility != null)
            {
                ViewBag.FacilityName =
                    facility.FacilityName;

                ViewBag.FacilityType =
                    facility.FacilityType;

                ViewBag.Location =
                    facility.Location;

                ViewBag.OpeningTime =
                    facility.OpeningTime;

                ViewBag.ClosingTime =
                    facility.ClosingTime;
            }

            return View(booking);
        }


        // =========================================================
        // POST: Booking/Cancel/5
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);

            var booking =
                db.Bookings.FirstOrDefault(b =>
                    b.BookingID == id &&
                    b.MemberID == memberId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            booking.BookingStatus =
                "Cancelled";

            db.SaveChanges();

            TempData["Success"] =
                "Your booking has been cancelled successfully.";

            return RedirectToAction("Index");
        }
        // =========================================================
        // DISPOSE
        // =========================================================
        protected override void Dispose(
            bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}


