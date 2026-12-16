using _02BibliotecaLivros.Dtos.Livro;
using _02BibliotecaLivros.Interfaces;
using _02BibliotecaLivros.Models;
using Microsoft.AspNetCore.Mvc;

namespace _02BibliotecaLivros.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LivroController : ControllerBase
{
    private readonly ILivroInterface _livroInterface;
    public LivroController(ILivroInterface livroInterface)
    {
        _livroInterface = livroInterface;
    }

    [HttpGet("ListarLivros")]
    public async Task<ActionResult<ResponseModel<List<LivroModel>>>> ListarLivros()
    {
        var livros = await _livroInterface.Listarlivros();
        return Ok(livros);
    }

    [HttpGet("ListarLivrosPorId/{idLivro}")]
    public async Task<ActionResult<ResponseModel<List<LivroModel>>>> ListarLivrosPorId(int idLivro)
    {
        var autor = await _livroInterface.BuscarlivroPorId(idLivro);
        return Ok(autor);
    }


    [HttpGet("BuscarLivroPorIdAutor/{idAutor}")]
    public async Task<ActionResult<ResponseModel<LivroModel>>> BuscarLivroPorIdAutor(int idAutor)
    {
        var autor = await _livroInterface.BuscarlivroPorIdAutor(idAutor);
        return Ok(autor);
    }

    [HttpPost("CriarLivros")]
    public async Task<ActionResult<ResponseModel<List<LivroModel>>>> CriarLivros(LivroCriacaoDto livroCriacaoDto)
    {
        var Livroses = await _livroInterface.Criarlivro(livroCriacaoDto);
        return Ok(Livroses);
    }

    [HttpPut("EditarLivro")]
    public async Task<ActionResult<ResponseModel<List<AutorModel>>>> EditarAutor(LivroEdicaoDto livroEdicaoDto)
    {
        var autores = await _livroInterface.Editarlivro(livroEdicaoDto);
        return Ok(autores);
    }

    [HttpDelete("ExcluirLivro/{idLivro}")]
    public async Task<ActionResult<ResponseModel<List<AutorModel>>>> ExcluirAutor(int idLivro)
    {
        var autores = await _livroInterface.Excluirlivro(idLivro);
        return Ok(autores);
    }
}