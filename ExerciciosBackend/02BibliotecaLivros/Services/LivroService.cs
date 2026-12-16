using System;
using _02BibliotecaLivros.Data;
using _02BibliotecaLivros.Dtos.Livro;
using _02BibliotecaLivros.Interfaces;
using _02BibliotecaLivros.Models;
using Microsoft.EntityFrameworkCore;

namespace _02BibliotecaLivros.Services;

public class LivroService : ILivroInterface
{
    private readonly AppDbContext _context;

    public LivroService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResponseModel<LivroModel>> BuscarlivroPorId(int idLivro)
    {
        var resposta = new ResponseModel<LivroModel>();
        try
        {
            var livro = await _context.Livros
                .Include(l => l.Autor)
                .FirstOrDefaultAsync(livroBanco => livroBanco.Id == idLivro);

            if (livro == null)
            {
                resposta.Mensagem = "Nenhum registro localizado";
                return resposta;
            }

            resposta.Dados = livro;
            resposta.Mensagem = "Livro localizado";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> BuscarlivroPorIdAutor(int idAutor)
    {
        var resposta = new ResponseModel<List<LivroModel>>();
        try
        {
            var autorExiste = await _context.Autores.AnyAsync(a => a.Id == idAutor);
            if (!autorExiste)
            {
                resposta.Mensagem = "Nenhum autor localizado";
                return resposta;
            }

            var livros = await _context.Livros
                .Include(l => l.Autor)
                .Where(l => l.AutorId == idAutor)
                .ToListAsync();

            resposta.Dados = livros;
            resposta.Mensagem = "Livros localizados";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> Criarlivro(LivroCriacaoDto livroCriacaoDto)
    {
        var resposta = new ResponseModel<List<LivroModel>>();
        try
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.Id == livroCriacaoDto.AutorId);
            if (autor == null)
            {
                resposta.Mensagem = "Nenhum autor localizado para vincular ao livro";
                return resposta;
            }

            var livro = new LivroModel
            {
                Titulo = livroCriacaoDto.Titulo,
                AutorId = autor.Id
            };

            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros.Include(l => l.Autor).ToListAsync();
            resposta.Mensagem = "Livro criado com sucesso";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> Editarlivro(LivroEdicaoDto livroEdicaoDto)
    {
        var resposta = new ResponseModel<List<LivroModel>>();
        try
        {
            var livro = await _context.Livros.FirstOrDefaultAsync(livroBanco => livroBanco.Id == livroEdicaoDto.Id);
            if (livro == null)
            {
                resposta.Mensagem = "Nenhum livro localizado";
                return resposta;
            }

            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.Id == livroEdicaoDto.AutorId);
            if (autor == null)
            {
                resposta.Mensagem = "Nenhum autor localizado";
                return resposta;
            }

            livro.Titulo = livroEdicaoDto.Titulo;
            livro.AutorId = autor.Id;

            _context.Livros.Update(livro);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros.Include(l => l.Autor).ToListAsync();
            resposta.Mensagem = "Livro editado com sucesso";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> Excluirlivro(int idLivro)
    {
        var resposta = new ResponseModel<List<LivroModel>>();
        try
        {
            var livro = await _context.Livros.FirstOrDefaultAsync(livroBanco => livroBanco.Id == idLivro);
            if (livro == null)
            {
                resposta.Mensagem = "Nenhum livro identificado";
                return resposta;
            }

            _context.Remove(livro);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros.ToListAsync();
            resposta.Mensagem = "Livro excluído com sucesso";
            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> Listarlivros()
    {
        var resposta = new ResponseModel<List<LivroModel>>();
        try
        {
            var livros = await _context.Livros.Include(l => l.Autor).ToListAsync();
            resposta.Dados = livros;
            resposta.Mensagem = "Todos os livros foram coletados!";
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