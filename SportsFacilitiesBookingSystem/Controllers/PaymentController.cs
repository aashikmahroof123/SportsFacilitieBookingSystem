
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class PaymentController : Controller
    {
        private readonly SportsFacilitiesBookingSystemContext db =
            new SportsFacilitiesBookingSystemContext();


        // ==========================================
        // PAYMENT INDEX
        // ==========================================

        public ActionResult Index()
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);

            var payments = db.Payments
                .Include(p => p.Booking)
                .Include(p => p.PaymentMethod)
                .Where(p =>
                    p.Booking != null &&
                    p.Booking.MemberID == memberId)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            return View(payments);
        }


        // ==========================================
        // PAYMENT DETAILS
        // ==========================================

        public ActionResult Details(int id)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);

            var payment = db.Payments
                .Include(p => p.Booking)
                .Include(p => p.PaymentMethod)
                .FirstOrDefault(p =>
                    p.PaymentID == id &&
                    p.Booking.MemberID == memberId);

            if (payment == null)
            {
                return HttpNotFound();
            }

            return View(payment);
        }


        // ==========================================
        // CREATE PAYMENT - GET
        // ==========================================

        [HttpGet]
        public ActionResult Create(int? bookingId)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!bookingId.HasValue)
            {
                TempData["Error"] =
                    "Please select a booking before making payment.";

                return RedirectToAction("Index", "Booking");
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);

            var booking = db.Bookings
                .Include(b => b.Facility)
                .FirstOrDefault(b =>
                    b.BookingID == bookingId.Value &&
                    b.MemberID == memberId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            // Already paid
            bool alreadyPaid = db.Payments.Any(p =>
                p.BookingID == booking.BookingID &&
                p.PaymentStatus == "Paid");

            if (alreadyPaid)
            {
                TempData["Error"] =
                    "Payment has already been completed for this booking.";

                return RedirectToAction(
                    "Details",
                    "Booking",
                    new { id = booking.BookingID });
            }

            ViewBag.BookingID =
                booking.BookingID;

            ViewBag.Amount =
                booking.TotalAmount;

            ViewBag.FacilityName =
                booking.Facility != null
                    ? booking.Facility.FacilityName
                    : "Sports Facility";

            ViewBag.BookingDate =
                booking.BookingDate;

            ViewBag.StartTime =
                booking.StartTime;

            ViewBag.EndTime =
                booking.EndTime;

            ViewBag.PaymentMethodID =
                new SelectList(
                    db.PaymentMethods
                        .Where(p => p.Status == "Active")
                        .ToList(),
                    "PaymentMethodID",
                    "MethodName");

            return View();
        }


        // ==========================================
        // CREATE PAYMENT - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            int BookingID,
            int? PaymentMethodID)
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId =
                Convert.ToInt32(Session["MemberID"]);


            // Find booking belonging to logged-in member

            var booking = db.Bookings
                .Include(b => b.Facility)
                .FirstOrDefault(b =>
                    b.BookingID == BookingID &&
                    b.MemberID == memberId);

            if (booking == null)
            {
                return HttpNotFound();
            }


            // Payment method is required

            if (!PaymentMethodID.HasValue)
            {
                ModelState.AddModelError(
                    "PaymentMethodID",
                    "Please select a payment method.");
            }


            // Check whether payment already exists

            bool alreadyPaid = db.Payments.Any(p =>
                p.BookingID == BookingID &&
                p.PaymentStatus == "Paid");

            if (alreadyPaid)
            {
                TempData["Error"] =
                    "Payment has already been completed for this booking.";

                return RedirectToAction(
                    "Details",
                    "Booking",
                    new { id = BookingID });
            }


            // Check selected payment method

            PaymentMethod paymentMethod = null;

            if (PaymentMethodID.HasValue)
            {
                paymentMethod =
                    db.PaymentMethods.FirstOrDefault(p =>
                        p.PaymentMethodID ==
                        PaymentMethodID.Value &&
                        p.Status == "Active");

                if (paymentMethod == null)
                {
                    ModelState.AddModelError(
                        "PaymentMethodID",
                        "The selected payment method is not available.");
                }
            }


            if (!ModelState.IsValid)
            {
                ViewBag.BookingID =
                    booking.BookingID;

                ViewBag.Amount =
                    booking.TotalAmount;

                ViewBag.FacilityName =
                    booking.Facility != null
                        ? booking.Facility.FacilityName
                        : "Sports Facility";

                ViewBag.BookingDate =
                    booking.BookingDate;

                ViewBag.StartTime =
                    booking.StartTime;

                ViewBag.EndTime =
                    booking.EndTime;

                ViewBag.PaymentMethodID =
                    new SelectList(
                        db.PaymentMethods
                            .Where(p => p.Status == "Active")
                            .ToList(),
                        "PaymentMethodID",
                        "MethodName",
                        PaymentMethodID);

                return View();
            }


            // ==========================================
            // GENERATE PAYMENT ID
            // ==========================================

            int nextPaymentID =
                db.Payments
                    .Select(p => (int?)p.PaymentID)
                    .Max() ?? 0;

            nextPaymentID++;


            // ==========================================
            // CREATE PAYMENT
            // ==========================================

            Payment payment = new Payment
            {
                PaymentID = nextPaymentID,

                BookingID = booking.BookingID,

                PaymentDate = DateTime.Now,

                Amount =
                    booking.TotalAmount.GetValueOrDefault(),

                PaymentStatus = "Paid",

                PaymentMethodID =
                    PaymentMethodID.Value
            };


            // Add payment

            db.Payments.Add(payment);


            // Confirm booking

            booking.BookingStatus = "Confirmed";


            // Save everything

            db.SaveChanges();


            // Go to booking details

            return RedirectToAction(
                "Details",
                "Booking",
                new { id = booking.BookingID });
        }


        // ==========================================
        // DISPOSE
        // ==========================================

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

