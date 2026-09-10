using System;
using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class InquiryController : Controller
    {
        private readonly SportsFacilitiesBookingSystemContext db =
            new SportsFacilitiesBookingSystemContext();

        // ==========================================
        // CREATE INQUIRY PAGE
        // Guest + Member
        // ==========================================
        public ActionResult Create()
        {
            return View();
        }

        // ==========================================
        // SAVE INQUIRY
        // Guest + Member
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Inquiry inquiry)
        {
            if (ModelState.IsValid)
            {
                // INQUIRY table does not use IDENTITY,
                // so generate the next InquiryID manually.
                int nextId = db.Inquiries
                    .Select(i => (int?)i.InquiryID)
                    .Max() ?? 0;

                inquiry.InquiryID = nextId + 1;

                // Set automatically by the system
                inquiry.InquiryDate = DateTime.Now;
                inquiry.Status = "Open";

                db.Inquiries.Add(inquiry);
                db.SaveChanges();

                TempData["Success"] =
                    "Your inquiry has been sent successfully.";

                return RedirectToAction("ThankYou");
            }

            return View(inquiry);
        }

        // ==========================================
        // THANK YOU PAGE
        // ==========================================
        public ActionResult ThankYou()
        {
            return View();
        }

        // ==========================================
        // INQUIRY LIST
        // ==========================================
        public ActionResult Index()
        {
            var inquiries = db.Inquiries
                .OrderByDescending(i => i.InquiryDate)
                .ToList();

            return View(inquiries);
        }

        // ==========================================
        // INQUIRY DETAILS
        // ==========================================
        public ActionResult Details(int id)
        {
            var inquiry = db.Inquiries
                .FirstOrDefault(i => i.InquiryID == id);

            if (inquiry == null)
            {
                return HttpNotFound();
            }

            return View(inquiry);
        }

        // ==========================================
        // DISPOSE DATABASE CONNECTION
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