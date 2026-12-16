using _02BibliotecaLivros.Data;
using _02BibliotecaLivros.Dtos.Autor;
using _02BibliotecaLivros.Interfaces;
using _02BibliotecaLivros.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace _02BibliotecaLivros.Services;

public class AutorService : IAutorInterface
{
    // com esta configuração é possível se conectar ao banco e ter acesso as tabelas criadas
    private readonly AppDbContext _context;
    public AutorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResponseModel<AutorModel>> BuscarAutorPorId(int idAutor)
    {
        var resposta = new ResponseModel<AutorModel>();
        try
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(autorBanco => autorBanco.Id == idAutor);

            if (autor == null)
            {
                resposta.Mensagem = "Nenhum registro localizado";
                return resposta;
            }
            resposta.Dados = autor;
            resposta.Mensagem = "Autor localizado";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<AutorModel>> BuscarAutorPorIdLivro(int idLivro)
    {
        var resposta = new ResponseModel<AutorModel>();
        try
        {
            var livro = await _context.Livros
                .Include(a => a.Autor)
                .FirstOrDefaultAsync(livroBanco => livroBanco.Id == idLivro);

            if (livro == null)
            {
                resposta.Mensagem = "Nenhum registro localizado";
                return resposta;
            }
            resposta.Dados = livro.Autor;
            resposta.Mensagem = "Autor localizado";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<AutorModel>>> CriarAutor(AutorCriacaoDto autorCriacaoDto)
    {
        var resposta = new ResponseModel<List<AutorModel>>();
        try
        {
            var autor = new AutorModel()
            {
                Nome = autorCriacaoDto.Nome,
                Sobrenome = autorCriacaoDto.Sobrenome
            };

            _context.Add(autor);
            // salvando alterações do banco
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Autores.ToListAsync();
            resposta.Mensagem = "Autor criado com sucesso";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<AutorModel>>> EditarAutor(AutorEdicaoDto autorEdicaoDto)
    {
        var resposta = new ResponseModel<List<AutorModel>>();
        try
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(autorBanco => autorBanco.Id == autorEdicaoDto.Id);
            if (autor == null)
            {
                resposta.Mensagem = "Nenhum autor localizado";
                return resposta;
            }
            autor.Nome = autorEdicaoDto.Nome;
            autor.Sobrenome = autorEdicaoDto.Sobrenome;

            _context.Update(autor);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Autores.ToListAsync();
            resposta.Mensagem = "Autor editado com sucesso";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }
    
    public async Task<ResponseModel<List<AutorModel>>> ExcluirAutor(int idAutor)
    {
        var resposta = new ResponseModel<List<AutorModel>>();
        try
        {
            var autor = _context.Autores.FirstOrDefault(autorBanco => autorBanco.Id == idAutor);
            if (autor == null)
            {
                resposta.Mensagem = "Nenhum autor localizado";
                return resposta;
            }
            _context.Remove(autor);

            await _context.SaveChangesAsync();
            // criando uma lista para dentro da resposta.Dados
            resposta.Dados = await _context.Autores.ToListAsync();
            resposta.Mensagem = "Autor removido com sucesso";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }
    
    public async Task<ResponseModel<List<AutorModel>>> ListarAutores()
    {
        var resposta = new ResponseModel<List<AutorModel>>();
        try
        {
            var autores = await _context.Autores.ToListAsync();
            resposta.Dados = autores;
            resposta.Mensagem = "Todos os autores foram coletados!";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }
}
