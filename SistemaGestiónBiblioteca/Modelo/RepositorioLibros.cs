using Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioLibros
    {

        private static RepositorioLibros? instancia;
        private readonly Context context = new();

        public RepositorioLibros() { }

        public static RepositorioLibros Instancia
        {
            get
            {
                instancia ??= new RepositorioLibros();
                return instancia;
            }
        }

        public void Agregar(Libro libro)
        {
            context.Libros.Add(libro);
            context.SaveChanges();
        }

        public void Modificar(string ISBN, Libro libro)
        {
            Libro? libroExistente = context.Libros.FirstOrDefault(l => l.ISBN == ISBN);

            if (libroExistente != null)
            {
                libroExistente.Titulo = libro.Titulo;
                libroExistente.Autor = libro.Autor;
                libroExistente.Estado = libro.Estado;

                context.SaveChanges();
            }
        }

        public void Eliminar(string ISBN)
        {
            var prestamosAsociados = context.Prestamos.Where(p => p.ISBN == ISBN).ToList();
            if (prestamosAsociados.Count != 0)
            {
                context.Prestamos.RemoveRange(prestamosAsociados);
            }

            Libro? libroExistente = context.Libros.FirstOrDefault(l => l.ISBN == ISBN);
            if (libroExistente != null)
            {
                context.Libros.Remove(libroExistente);
            }

            context.SaveChanges();
        }

        public IReadOnlyCollection<Libro> Listar()
        {
            return context.Libros
                .AsNoTracking()
                .ToList()
                .AsReadOnly();
        }

        public bool ExisteISBN(string isbn)
        {
            return context.Libros.Any(l => l.ISBN == isbn);
        }

        public Libro? ObtenerPorTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                return null;

            string t = titulo.Trim();

            return context.Libros
                .AsNoTracking()
                .FirstOrDefault(l => l.Titulo == t);
        }

        public Libro? ObtenerPorISBN(string isbn)
        {
            return context.Libros.FirstOrDefault(l => l.ISBN == isbn);
        }
    }
}