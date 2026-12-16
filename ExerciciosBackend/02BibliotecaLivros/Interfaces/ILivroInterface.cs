using System;
using _02BibliotecaLivros.Dtos.Livro;
using _02BibliotecaLivros.Models;

namespace _02BibliotecaLivros.Interfaces;

public interface ILivroInterface
{
    Task<ResponseModel<List<LivroModel>>> Listarlivros();
    Task<ResponseModel<LivroModel>> BuscarlivroPorId(int idLivro);
    Task<ResponseModel<List<LivroModel>>> BuscarlivroPorIdAutor(int idAutor);
    Task<ResponseModel<List<LivroModel>>> Criarlivro(LivroCriacaoDto livro);
    Task<ResponseModel<List<LivroModel>>> Editarlivro(LivroEdicaoDto livroEdicaoDto);
    Task<ResponseModel<List<LivroModel>>> Excluirlivro(int idLivro);
}
