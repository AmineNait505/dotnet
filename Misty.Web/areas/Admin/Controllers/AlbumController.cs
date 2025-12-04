using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Misty.Models;
using Misty.DataAccess.Repository;

namespace Misty.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AlbumController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public AlbumController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public IActionResult Index()
        {
            var list = _unitOfWork.Album.GetAll(includeProperties: "Artist,Genre");
            return View(list);
        }

        public IActionResult Upsert(int? id)
        {
            // Populate dropdowns
            ViewBag.Artists = _unitOfWork.Artist.GetAll().Select(x =>
                new SelectListItem { Text = x.Name, Value = x.Id.ToString() });

            ViewBag.Genres = _unitOfWork.Genre.GetAll().Select(x =>
                new SelectListItem { Text = x.Name, Value = x.Id.ToString() });

            if (id == null || id == 0)
                return View(new Album());

            var album = _unitOfWork.Album.Get(x => x.Id == id);
            return View(album);
        }

        [HttpPost]
        public IActionResult Upsert(Album obj, IFormFile? file)
        {
            // Validation
            if (!ModelState.IsValid)
            {
                // Repopulate dropdowns on validation fail
                ViewBag.Artists = _unitOfWork.Artist.GetAll().Select(x =>
                  new SelectListItem { Text = x.Name, Value = x.Id.ToString() });

                ViewBag.Genres = _unitOfWork.Genre.GetAll().Select(x =>
                  new SelectListItem { Text = x.Name, Value = x.Id.ToString() });

                return View(obj);
            }

            //----------------------------------------------
            // FILE UPLOAD
            //----------------------------------------------
            if (file != null)
            {
                var folder = Path.Combine(_env.WebRootPath, "images/albums");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string fullPath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                obj.CoverImageUrl = "/images/albums/" + fileName;
            }

            //----------------------------------------------
            // ADD OR UPDATE
            //----------------------------------------------
            if (obj.Id == 0)
                _unitOfWork.Album.Add(obj);
            else
                _unitOfWork.Album.Update(obj);

            _unitOfWork.Save();

            TempData["success"] = "Album saved successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var album = _unitOfWork.Album.Get(x => x.Id == id);
            if (album == null) return NotFound();

            return View(album);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int id)
        {
            var album = _unitOfWork.Album.Get(x => x.Id == id);
            if (album == null) return NotFound();

            _unitOfWork.Album.Remove(album);
            _unitOfWork.Save();

            TempData["success"] = "Album deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
