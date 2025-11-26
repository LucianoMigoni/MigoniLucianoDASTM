using Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class Context : DbContext
    {
        private readonly string conexion = "Data Source=DESKTOP-8O58N7P\\SQLEXPRESS;Initial Catalog=BibliotecaDB;Integrated Security=True;Persist Security Info=False;Pooling=False;Encrypt=False";

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
        public DbSet<Socio> Socios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options) 
            => options.UseSqlServer(conexion);
    }
}