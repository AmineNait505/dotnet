using Microsoft.AspNetCore.Mvc;
using Misty.DataAccess.Repository;
using Misty.Models;

public class HomeController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // MAIN HOME PAGE
    public IActionResult Index()
    {
        var albums = _unitOfWork.Album.GetAll("Artist,Genre")
            .Take(6); // show latest 6 albums

        return View(albums);
    }

    // LIST OF ALBUMS
    public IActionResult Albums()
    {
        var albums = _unitOfWork.Album.GetAll("Artist,Genre");
        return View(albums);
    }

    // ALBUM DETAILS
    public IActionResult Details(int id)
    {
        var album = _unitOfWork.Album.Get(x => x.Id == id, "Artist,Genre");

        if (album == null)
            return NotFound();

        return View(album);
    }
}
