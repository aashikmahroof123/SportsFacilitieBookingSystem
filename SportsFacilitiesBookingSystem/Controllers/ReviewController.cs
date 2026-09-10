using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class ReviewController : Controller
    {
        private readonly SportsFacilitiesBookingSystemContext db =
            new SportsFacilitiesBookingSystemContext();

        // =====================================================
        // GUEST + MEMBER
        // VIEW AND SEARCH REVIEWS
        // =====================================================
        [HttpGet]
        public ActionResult Index(int? rating)
        {
            var reviews = db.Reviews
                .Include("Member")
                .Include("Facility")
                .AsQueryable();

            // Search reviews by rating
            if (rating.HasValue)
            {
                reviews = reviews.Where(r =>
                    r.Rating == rating.Value);
            }

            var result = reviews
                .OrderByDescending(r => r.ReviewDate)
                .ToList();

            // Keep selected rating in the page
            ViewBag.SelectedRating = rating;

            return View(result);
        }


        // =====================================================
        // GUEST + MEMBER
        // REVIEW DETAILS
        // =====================================================
        public ActionResult Details(int id)
        {
            var review = db.Reviews
                .Include("Member")
                .Include("Facility")
                .FirstOrDefault(r => r.ReviewID == id);

            if (review == null)
            {
                return HttpNotFound();
            }

            return View(review);
        }


        // =====================================================
        // MEMBER ONLY
        // CREATE REVIEW PAGE
        // =====================================================
        public ActionResult Create()
        {
            // Member must be logged in
            if (Session["MemberID"] == null)
            {
                TempData["Error"] =
                    "Please login as a member to submit a review.";

                return RedirectToAction("Login", "Account");
            }

            // Show available facilities
            ViewBag.FacilityID = new SelectList(
                db.Facilities
                    .Where(f => f.Status == "Available")
                    .OrderBy(f => f.FacilityName)
                    .ToList(),
                "FacilityID",
                "FacilityName"
            );

            return View();
        }


        // =====================================================
        // MEMBER ONLY
        // SAVE REVIEW
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Review review)
        {
            // Member must be logged in
            if (Session["MemberID"] == null)
            {
                TempData["Error"] =
                    "Please login as a member to submit a review.";

                return RedirectToAction("Login", "Account");
            }

            // Automatically get logged-in member
            review.MemberID =
                Convert.ToInt32(Session["MemberID"]);


            // =================================================
            // VALIDATE RATING
            // =================================================
            if (!review.Rating.HasValue ||
                review.Rating.Value < 1 ||
                review.Rating.Value > 5)
            {
                ModelState.AddModelError(
                    "Rating",
                    "Please select a rating between 1 and 5."
                );
            }


            // =================================================
            // VALIDATE FACILITY
            // =================================================
            if (!review.FacilityID.HasValue ||
                review.FacilityID.Value <= 0)
            {
                ModelState.AddModelError(
                    "FacilityID",
                    "Please select a facility."
                );
            }


            // =================================================
            // SAVE
            // =================================================
            if (ModelState.IsValid)
            {
                // Generate ReviewID automatically
                int nextReviewID = db.Reviews
                    .Select(r => (int?)r.ReviewID)
                    .Max() ?? 0;

                review.ReviewID = nextReviewID + 1;

                // Automatically set review date
                review.ReviewDate = DateTime.Now;

                db.Reviews.Add(review);
                db.SaveChanges();

                TempData["Success"] =
                    "Your review has been submitted successfully.";

                return RedirectToAction("Index");
            }


            // =================================================
            // RELOAD FACILITIES IF VALIDATION FAILS
            // =================================================
            ViewBag.FacilityID = new SelectList(
                db.Facilities
                    .Where(f => f.Status == "Available")
                    .OrderBy(f => f.FacilityName)
                    .ToList(),
                "FacilityID",
                "FacilityName",
                review.FacilityID
            );

            return View(review);
        }


        // =====================================================
        // DISPOSE
        // =====================================================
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