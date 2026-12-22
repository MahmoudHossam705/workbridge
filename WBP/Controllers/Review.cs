using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;
using WBP.Services;

namespace WBP.Controllers
{
    public class ReviewController : Controller
    {
        private readonly AppDbContext db;

        public ReviewController(AppDbContext context)
        {
            db = context;
        }

        private int? ResolveReviewFreelancerId(Review? review)
        {
            var fid = NotificationHelper.GetFreelancerId(review);
            if (fid.HasValue) return fid.Value;

            var contractId = NotificationHelper.TryGetIntProp(review, "ContractID", "Contract_ID");
            if (contractId.HasValue)
                return NotificationHelper.ResolveFromContract(db, contractId.Value, HttpContext.Session.GetInt32("FreelancerID"));

            return HttpContext.Session.GetInt32("FreelancerID");
        }

        // All Review
        public IActionResult AllReview()
        {
            var reviews = db.Reviews.ToList();
            return View(reviews);
        }

        // Add - Get
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // Add - Post
        [HttpPost]
        public IActionResult Add(Review review)
        {
            if (ModelState.IsValid)
            {
                db.Reviews.Add(review);
                db.SaveChanges();

                int? targetFid = ResolveReviewFreelancerId(review);
                int? rating = NotificationHelper.GetRating(review);
                string msg = rating.HasValue
                    ? $"New review #{review.ReviewID} received ({rating.Value}/5)"
                    : $"New review #{review.ReviewID} received";

                NotificationHelper.Create(db, targetFid, msg, "Review");

                return RedirectToAction("AllReview");
            }

            return View(review);
        }

        // Details
        public IActionResult Details(int id)
        {
            var review = db.Reviews.FirstOrDefault(r => r.ReviewID == id);
            if (review == null) return NotFound();

            return View(review);
        }

        // Edit - Get
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var review = db.Reviews.FirstOrDefault(r => r.ReviewID == id);
            if (review == null) return NotFound();

            return View(review);
        }

        // Edit - Post
        [HttpPost]
        public IActionResult Edit(Review review)
        {
            var oldReview = db.Reviews
                .AsNoTracking()
                .FirstOrDefault(r => r.ReviewID == review.ReviewID);

            db.Reviews.Update(review);
            db.SaveChanges();

            int? targetFid = ResolveReviewFreelancerId(review) ?? ResolveReviewFreelancerId(oldReview);
            NotificationHelper.Create(db, targetFid, $"Review #{review.ReviewID} was updated", "Review");

            return RedirectToAction("AllReview");
        }

        // Remove
        public IActionResult Remove(int id)
        {
            var review = db.Reviews.FirstOrDefault(r => r.ReviewID == id);
            if (review == null) return NotFound();

            int? targetFid = ResolveReviewFreelancerId(review);
            int reviewId = review.ReviewID;

            db.Reviews.Remove(review);
            db.SaveChanges();

            NotificationHelper.Create(db, targetFid, $"Review #{reviewId} was removed", "Review");

            return RedirectToAction("AllReview");
        }
    }
}