using Microsoft.AspNetCore.Mvc;
using PideYa.Services;

namespace PideYa.Controllers;

public sealed class MenuAdminController(CatalogoProductos catalogo) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(catalogo.ObtenerTodos());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        if (!catalogo.CambiarEstado(id))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
