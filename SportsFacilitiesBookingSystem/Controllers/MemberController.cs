using System.Linq;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class MemberController : Controller
    {
        private SportsFacilitiesBookingSystemContext db =
            new SportsFacilitiesBookingSystemContext();

        public ActionResult Dashboard()
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId = (int)Session["MemberID"];

            var member =
                db.Members.FirstOrDefault(
                    m => m.MemberID == memberId);

            if (member == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            ViewBag.MemberName =
                member.FirstName + " " + member.LastName;

            ViewBag.BookingCount =
                db.Bookings.Count(
                    b => b.MemberID == memberId);

            ViewBag.ReviewCount =
                db.Reviews.Count(
                    r => r.MemberID == memberId);

            ViewBag.PaymentCount =
                db.Payments.Count(
                    p => p.Booking.MemberID == memberId);

            return View(member);
        }

        public ActionResult Profile()
        {
            if (Session["MemberID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int memberId = (int)Session["MemberID"];

            var member =
                db.Members.Find(memberId);

            if (member == null)
            {
                return HttpNotFound();
            }

            return View(member);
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