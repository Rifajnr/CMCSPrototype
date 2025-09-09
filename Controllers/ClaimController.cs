using System.Collections.Generic;

using CMCSPrototype.Models;
using Microsoft.AspNetCore.Mvc;

namespace CMCSPrototype.Controllers
{
    public class ClaimController : Controller
    {
        private static List<Claim> claims = new List<Claim>();

        // Show all claims
        public ActionResult Index()
        {
            return View(claims);
        }

        // Show claim submission form
        public ActionResult Create()
        {
            return View();
        }

        // Handle form POST
        [HttpPost]
        public ActionResult Create(Claim claim)
        {
            if (ModelState.IsValid)
            {
                claim.ClaimID = claims.Count + 1;
                claims.Add(claim);
                return RedirectToAction("Index");
            }
            return View(claim);
        }

        // Approve claim
        public ActionResult Approve(int id)
        {
            var claim = claims.Find(c => c.ClaimID == id);
            if (claim != null) claim.Status = "Approved";
            return RedirectToAction("Index");
        }

        // Reject claim
        public ActionResult Reject(int id)
        {
            var claim = claims.Find(c => c.ClaimID == id);
            if (claim != null) claim.Status = "Rejected";
            return RedirectToAction("Index");
        }
    }
}
