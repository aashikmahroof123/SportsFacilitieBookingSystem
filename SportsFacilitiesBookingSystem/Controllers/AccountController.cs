
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using SportsFacilitiesBookingSystem.Models;

namespace SportsFacilitiesBookingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "SportsFacilitiesBookingSystem"
            ].ConnectionString;

        // REGISTER
        public ActionResult Register()
        {
            ViewBag.Sports = GetSports();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Member member, int[] selectedSports)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Sports = GetSports();
                return View(member);
            }

            if (EmailAlreadyExists(member.Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "This email address is already registered."
                );

                ViewBag.Sports = GetSports();
                return View(member);
            }

            int memberID = GetNextMemberID();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO MEMBER
                    (
                        MemberID,
                        FirstName,
                        LastName,
                        Email,
                        Phone,
                        Address,
                        Password
                    )
                    VALUES
                    (
                        @MemberID,
                        @FirstName,
                        @LastName,
                        @Email,
                        @Phone,
                        @Address,
                        @Password
                    )";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MemberID", memberID);
                    command.Parameters.AddWithValue("@FirstName", member.FirstName ?? "");
                    command.Parameters.AddWithValue("@LastName", member.LastName ?? "");
                    command.Parameters.AddWithValue("@Email", member.Email ?? "");
                    command.Parameters.AddWithValue("@Phone", member.Phone ?? "");
                    command.Parameters.AddWithValue("@Address", member.Address ?? "");
                    command.Parameters.AddWithValue("@Password", member.Password ?? "");

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }

            // Save selected sports
            if (selectedSports != null)
            {
                foreach (int sportID in selectedSports)
                {
                    int memberSportID = GetNextMemberSportID();

                    using (SqlConnection connection =
                           new SqlConnection(connectionString))
                    {
                        string query = @"
                            INSERT INTO MEMBERSPORT
                            (
                                MemberSportID,
                                MemberID,
                                SportID
                            )
                            VALUES
                            (
                                @MemberSportID,
                                @MemberID,
                                @SportID
                            )";

                        using (SqlCommand command =
                               new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue(
                                "@MemberSportID",
                                memberSportID);

                            command.Parameters.AddWithValue(
                                "@MemberID",
                                memberID);

                            command.Parameters.AddWithValue(
                                "@SportID",
                                sportID);

                            connection.Open();
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }

            TempData["Success"] =
                "Your account has been created successfully. Please sign in.";

            return RedirectToAction("Login");
        }

        // LOGIN
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error =
                    "Please enter your email and password.";

                return View();
            }

            int memberID = 0;
            string firstName = "";

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MemberID, FirstName
                    FROM MEMBER
                    WHERE Email = @Email
                    AND Password = @Password";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            memberID = Convert.ToInt32(
                                reader["MemberID"]);

                            firstName =
                                reader["FirstName"].ToString();
                        }
                    }
                }
            }

            if (memberID > 0)
            {
                Session["MemberID"] = memberID;
                Session["MemberName"] = firstName;
                Session["MemberEmail"] = email;

                TempData["Success"] =
                    "Welcome back, " + firstName + "! You are now logged in.";

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error =
                "Invalid email or password.";

            return View();
        }

        // LOGOUT
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            TempData["Message"] =
                "You have been logged out successfully.";

            return RedirectToAction("Index", "Home");
        }

        // GET SPORTS
        private List<SelectListItem> GetSports()
        {
            List<SelectListItem> sports =
                new List<SelectListItem>();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT SportID, SportName
                    FROM SPORT
                    ORDER BY SportName";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sports.Add(
                                new SelectListItem
                                {
                                    Value = reader["SportID"].ToString(),
                                    Text = reader["SportName"].ToString()
                                }
                            );
                        }
                    }
                }
            }

            return sports;
        }

        // CHECK EMAIL
        private bool EmailAlreadyExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM MEMBER
                    WHERE Email = @Email";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    connection.Open();

                    int count = Convert.ToInt32(
                        command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        // NEXT MEMBER ID
        private int GetNextMemberID()
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT ISNULL(MAX(MemberID), 0) + 1
                    FROM MEMBER";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    connection.Open();

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }

        // NEXT MEMBER SPORT ID
        private int GetNextMemberSportID()
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT ISNULL(MAX(MemberSportID), 0) + 1
                    FROM MEMBERSPORT";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    connection.Open();

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }
    }
}

