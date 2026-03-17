using Microsoft.AspNetCore.Mvc;
using TesteApi.Data;
using TesteApi.Models;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutoController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_context.Produtos.ToList());
    }

    [HttpPost]
    public IActionResult Post(Produto produto)
    {
        if (produto.Preco <= 0)
            return BadRequest("Preço deve ser maior que zero");

        _context.Produtos.Add(produto);
        _context.SaveChanges();

        return Ok(produto);
    
    }
}