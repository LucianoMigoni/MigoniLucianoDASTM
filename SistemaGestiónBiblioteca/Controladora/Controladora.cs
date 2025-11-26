using Entidades;
using Modelo;

namespace Controladora
{
    public class Controladora
    {
        private readonly RepositorioLibros repositorioLibros = new();
        private readonly RepositorioPrestamos repositorioPrestamos = new();
        private readonly RepositorioSocios repositorioSocios = new();
        
        private static Controladora? instancia;

        // Patrón singleton        
        public static Controladora Instancia
        {
            get
            {
                if (instancia == null)
                    return instancia = new Controladora();

                return instancia;
            }
        }

        public IReadOnlyCollection<Libro> ListarLibros() => repositorioLibros.Listar();

        public IReadOnlyCollection<Prestamo> ListarPrestamos() => repositorioPrestamos.Listar();

        public IReadOnlyCollection<Socio> ListarSocios() => repositorioSocios.Listar();

        public string AgregarLibro(Libro libro)
        {
            if (!repositorioLibros.Listar().Any(x => x.ISBN == libro.ISBN))
            {
                repositorioLibros.Agregar(libro);
                return "Se ha agregado el libro con éxito.";
            }

            throw new ElementoEnLaBaseDeDatosException("El libro ya se encuentra en la base de datos.");
        }

        public string AgregarPrestamo(Prestamo prestamo)
        {
            repositorioPrestamos.Agregar(prestamo);
            return "Se ha agregado el préstamo con éxito.";
        }

        public string AgregarSocio(Socio socio)
        {
            if (!repositorioSocios.Listar().Any(x => x.DNI == socio.DNI))
            {
                repositorioSocios.Agregar(socio);
                return "Se ha modificado el socio con éxito.";
            }

            throw new ElementoEnLaBaseDeDatosException("El préstamo ya se encuentra en la base de datos.");
        }

        public string ModificarLibro(Libro libro, string ISBN)
        {
            if (!repositorioLibros.Listar().Any(x => x.ISBN == ISBN))
            {
                repositorioLibros.Modificar(ISBN, libro);
                return "Se ha modificado el libro con éxito.";
            }

            throw new ElementoEnLaBaseDeDatosException("El libro ya se encuentra en la base de datos.");
        }

        public string ModificarPrestamo(Prestamo prestamo, int id)
        {
            repositorioPrestamos.Modificar(id, prestamo);
            return "Se ha modificado el préstamo con éxito.";
        }

        public string ModificarSocio(Socio socio, int DNI)
        {
            if (!repositorioSocios.Listar().Any(x => x.DNI == DNI))
            {
                repositorioSocios.Modificar(DNI, socio);
                return "Se ha modificado el socio con éxito.";
            }

            throw new ElementoEnLaBaseDeDatosException("El socio ya se encuentra en la base de datos.");
        }

        public string EliminarLibro(string ISBN)
        {
            repositorioLibros.Eliminar(ISBN);
            return "Se ha eliminado el libro con éxito.";

        }

        public string DevolverPrestamo(int id)
        {
            repositorioPrestamos.Devolver(id);
            return "Se ha eliminado el préstamo con éxito.";
        }

        public string EliminarSocio(int DNI)
        {
            Socio socio = repositorioSocios.Listar().First(x => x.DNI == DNI);
            repositorioSocios.Eliminar(DNI);
            return "Se ha eliminado el socio con éxito.";
        }
    }
}
