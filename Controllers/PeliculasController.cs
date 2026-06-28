
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCconBD.Models;

public class PeliculasController : Controller
{
    private readonly MVCconBDContext _context;

    public PeliculasController(MVCconBDContext context)
    {
        _context = context;
    }

    // GET: PELICULAS
    public async Task<IActionResult> Index(string buscar, int pagina = 1)
    {
        int cantidadPorPagina = 5;

        var peliculas = from p in _context.Pelicula
                        select p;

        if (!string.IsNullOrEmpty(buscar))
        {
            peliculas = peliculas.Where(p => p.Titulo.Contains(buscar));
        }

        int totalRegistros = await peliculas.CountAsync();

        var peliculasPagina = await peliculas
            .OrderBy(p => p.Id)
            .Skip((pagina - 1) * cantidadPorPagina)
            .Take(cantidadPorPagina)
            .ToListAsync();

        ViewBag.Buscar = buscar;
        ViewBag.PaginaActual = pagina;
        ViewBag.TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)cantidadPorPagina);

        return View(peliculasPagina);
    }

    // GET: PELICULAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Pelicula
            .FirstOrDefaultAsync(m => m.Id == id);
        if (pelicula == null)
        {
            return NotFound();
        }

        return View(pelicula);
    }

    // GET: PELICULAS/Create
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Titulo,Anio,Genero,Recaudacion,Director,Sinopsis,Duracion")] Pelicula pelicula)
    {
        if (ModelState.IsValid)
        {
            _context.Add(pelicula);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(pelicula);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Pelicula.FindAsync(id);
        if (pelicula == null)
        {
            return NotFound();
        }
        return View(pelicula);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Titulo,Anio,Genero,Recaudacion,Director,Sinopsis,Duracion, Calificacion")] Pelicula pelicula)
    {
        if (id != pelicula.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(pelicula);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PeliculaExists(pelicula.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(pelicula);
    }

    // GET: PELICULAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Pelicula
            .FirstOrDefaultAsync(m => m.Id == id);
        if (pelicula == null)
        {
            return NotFound();
        }

        return View(pelicula);
    }

    // POST: PELICULAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var pelicula = await _context.Pelicula.FindAsync(id);
        if (pelicula != null)
        {
            _context.Pelicula.Remove(pelicula);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PeliculaExists(int? id)
    {
        return _context.Pelicula.Any(e => e.Id == id);
    }
}
