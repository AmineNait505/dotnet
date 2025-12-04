using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Misty.DataAccess.Repository;
using Misty.Models;
namespace Misty.Web.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ArtistController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ArtistController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var list = _unitOfWork.Artist.GetAll();
            return View(list);
        }

        public IActionResult Upsert(int? id)
        {
            if (id == null || id == 0)
                return View(new Artist());

            var artist = _unitOfWork.Artist.Get(x => x.Id == id);
            return View(artist);
        }

        [HttpPost]
        public IActionResult Upsert(Artist obj)
        {
            if (!ModelState.IsValid) return View(obj);

            if (obj.Id == 0)
                _unitOfWork.Artist.Add(obj);
            else
                _unitOfWork.Artist.Update(obj);

            _unitOfWork.Save();
            TempData["success"] = "Artist saved!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var artist = _unitOfWork.Artist.Get(x => x.Id == id);
            return View(artist);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int id)
        {
            var artist = _unitOfWork.Artist.Get(x => x.Id == id);
            _unitOfWork.Artist.Remove(artist);
            _unitOfWork.Save();

            TempData["success"] = "Artist deleted!";
            return RedirectToAction("Index");
        }
    }


}
