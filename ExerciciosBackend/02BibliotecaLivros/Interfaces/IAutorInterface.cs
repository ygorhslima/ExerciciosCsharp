using System;
using _02BibliotecaLivros.Dtos.Autor;
using _02BibliotecaLivros.Models;

namespace _02BibliotecaLivros.Interfaces;

/// <summary>
/// retorna todos os métodos relacionado aos autores que serão utilizados pelo service 
/// </summary>
public interface IAutorInterface
{
    Task<ResponseModel<List<AutorModel>>> ListarAutores();
    Task<ResponseModel<AutorModel>> BuscarAutorPorId(int idAutor);
    Task<ResponseModel<AutorModel>> BuscarAutorPorIdLivro(int idLivro);
    Task<ResponseModel<List<AutorModel>>> CriarAutor(AutorCriacaoDto autor);
    Task<ResponseModel<List<AutorModel>>> EditarAutor(AutorEdicaoDto autorEdicaoDto);
    Task<ResponseModel<List<AutorModel>>> ExcluirAutor(int idAutor);
}