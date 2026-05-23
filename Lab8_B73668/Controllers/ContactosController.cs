using Lab8_B73668.Data;
using Lab8_B73668.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab8_B73668.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactosController : ControllerBase
{
    private readonly AppDbContext _contexto;

    public ContactosController(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Contacto>>> ListarContactos()
    {
        var contactos = await _contexto.Contactos
            .AsNoTracking()
            .OrderBy(contacto => contacto.Id)
            .ToListAsync();

        return Ok(contactos);
    }
}
