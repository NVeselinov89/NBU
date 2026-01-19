using Microsoft.AspNet.Identity;
using petstagram.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace petstagram.Controllers
{
    [Authorize]
    public class PetsController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        [AllowAnonymous]
        public ActionResult Index(string sort = null)
        {
            var pets = _context.Pets
                .Include(p => p.User)
                .Include(p => p.Likes)
                .AsQueryable();

            switch (sort)
            {
                case "oldest":
                    pets = pets.OrderBy(p => p.Id);
                    break;
                case "name_asc":
                    pets = pets.OrderBy(p => p.Name);
                    break;
                case "name_desc":
                    pets = pets.OrderByDescending(p => p.Name);
                    break;
                case "age_asc":
                    pets = pets.OrderBy(p => p.Age);
                    break;
                case "age_desc":
                    pets = pets.OrderByDescending(p => p.Age);
                    break;
                default:
                    pets = pets.OrderByDescending(p => p.Id);
                    sort = null;
                    break;
            }

            ViewBag.CurrentSort = sort;
            return View(pets.ToList());
        }

        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var pet = _context.Pets
                .Include(p => p.User)
                .Include(p => p.Likes)
                .Include(p => p.Comments.Select(c => c.User))
                .FirstOrDefault(p => p.Id == id.Value);

            if (pet == null)
                return HttpNotFound();

            return View(pet);
        }

        public ActionResult Create()
        {
            return View(new Pet());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Pet model, HttpPostedFileBase image)
        {
            ModelState.Remove("UserId");
            model.UserId = User.Identity.GetUserId();

            if (!ModelState.IsValid)
                return View(model);

            if (image != null && image.ContentLength > 0)
            {
                var uploads = Server.MapPath("~/Content/Images/pets");
                if (!System.IO.Directory.Exists(uploads))
                    System.IO.Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(image.FileName);
                var fullPath = System.IO.Path.Combine(uploads, fileName);
                image.SaveAs(fullPath);

                model.ImageUrl = "/Content/Images/pets/" + fileName;
            }

            if (string.IsNullOrWhiteSpace(model.Slug))
                model.Slug = Slugify(model.Name);

            _context.Pets.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize]
        public JsonResult ToggleLike(int petId)
        {
            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Json(new { success = false, message = "User not logged in" });

            var pet = _context.Pets.Include(p => p.Likes).FirstOrDefault(p => p.Id == petId);
            if (pet == null)
                return Json(new { success = false, message = "Pet not found" });

            var existingLike = pet.Likes.FirstOrDefault(l => l.UserId == userId);
            bool liked;
            if (existingLike != null)
            {
                _context.Likes.Remove(existingLike);
                liked = false;
            }
            else
            {
                _context.Likes.Add(new Like { PetId = petId, UserId = userId, CreatedAt = DateTime.UtcNow });
                liked = true;
            }
            _context.SaveChanges();

            var likesCount = _context.Likes.Count(l => l.PetId == petId);
            return Json(new { success = true, likesCount = likesCount, liked = liked });
        }

        [HttpPost]
        [Authorize]
        public JsonResult AddComment(int petId, string text)
        {
            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Json(new { success = false });

            var comment = new Comment
            {
                PetId = petId,
                UserId = userId,
                Text = text,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                id = comment.Id,
                text = comment.Text,
                userName = User.Identity.GetUserName(),
                createdAt = comment.CreatedAt.ToLocalTime().ToString("g")
            });
        }

        [HttpPost]
        [Authorize]
        public JsonResult DeleteComment(int commentId)
        {
            var userId = User.Identity.GetUserId();
            var comment = _context.Comments.FirstOrDefault(c => c.Id == commentId);

            if (comment == null)
                return Json(new { success = false, message = "Comment not found." });

            if (comment.UserId != userId)
                return Json(new { success = false, message = "You can only delete your own comments." });

            _context.Comments.Remove(comment);
            _context.SaveChanges();

            return Json(new { success = true });
        }
        private string Slugify(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            text = text.ToLowerInvariant();
            var sb = new System.Text.StringBuilder();

            foreach (var c in text)
            {
                if (char.IsLetterOrDigit(c))
                    sb.Append(c);
                else if (char.IsWhiteSpace(c) || c == '-')
                    sb.Append('-');
            }

            return sb.ToString().Trim('-');
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();

            base.Dispose(disposing);
        }
    }
}
