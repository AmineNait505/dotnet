using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Misty.DataAccess.Repository;
using Misty.Models;

namespace Misty.Web.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class GenreController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public GenreController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var list = _unitOfWork.Genre.GetAll();
            return View(list);
        }

        public IActionResult Upsert(int? id)
        {
            if (id == null || id == 0)
                return View(new Genre());

            var genre = _unitOfWork.Genre.Get(x => x.Id == id);
            return View(genre);
        }

        [HttpPost]
        public IActionResult Upsert(Genre obj)
        {
            if (!ModelState.IsValid) return View(obj);

            if (obj.Id == 0)
                _unitOfWork.Genre.Add(obj);
            else
                _unitOfWork.Genre.Update(obj);

            _unitOfWork.Save();
            TempData["success"] = "Genre saved!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var genre = _unitOfWork.Genre.Get(x => x.Id == id);
            return View(genre);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int id)
        {
            var genre = _unitOfWork.Genre.Get(x => x.Id == id);
            _unitOfWork.Genre.Remove(genre);
            _unitOfWork.Save();

            TempData["success"] = "Genre deleted!";
            return RedirectToAction("Index");
        }
    }


}
