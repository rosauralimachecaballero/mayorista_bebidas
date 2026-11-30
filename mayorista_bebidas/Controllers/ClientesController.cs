using mayorista_bebidas.Models;
using mayorista_bebidas.Services;
using Microsoft.AspNetCore.Mvc;

namespace mayorista_bebidas.Controllers;

public class ClientesController : Controller
{
    private readonly ClienteService _clienteService;

    public ClientesController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(bool soloActivos = false)
    {
        ViewBag.SoloActivos = soloActivos;
        var clientes = await _clienteService.ObtenerTodosAsync(soloActivos);
        return View(clientes);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Cliente { Activo = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nombre))
        {
            ModelState.AddModelError(nameof(cliente.Nombre), "El nombre es obligatorio.");
        }

        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        await _clienteService.CrearAsync(cliente);
        TempData["Mensaje"] = "Cliente creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var cliente = await _clienteService.ObtenerPorIdAsync(id);
        if (cliente is null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente cliente)
    {
        if (id != cliente.Id)
        {
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(cliente.Nombre))
        {
            ModelState.AddModelError(nameof(cliente.Nombre), "El nombre es obligatorio.");
        }

        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        var actualizado = await _clienteService.ActualizarAsync(cliente);
        if (!actualizado)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Cliente actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _clienteService.ObtenerPorIdAsync(id);
        if (cliente is null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dioBaja = await _clienteService.DarBajaLogicaAsync(id);
        if (!dioBaja)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Cliente dado de baja lógica correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Habilitar(int id, bool soloActivos = false)
    {
        var habilitado = await _clienteService.HabilitarAsync(id);
        if (!habilitado)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Cliente habilitado nuevamente.";
        return RedirectToAction(nameof(Index), new { soloActivos });
    }
}
