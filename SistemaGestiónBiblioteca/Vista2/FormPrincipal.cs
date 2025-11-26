using Controladora;
using Entidades;
using Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            RellenarDGVyCMB();


            dtpFechaPrestamo.MaxDate = DateTime.Today;
            dtpFechaDevolucion.MinDate = DateTime.Today;
        }

        private readonly RepositorioLibros repositorioLibros = new();
        private readonly RepositorioPrestamos repositorioPrestamos = new();
        private readonly RepositorioSocios repositorioSocios = new();


        // Lógica para libros

        private void BtnAgregarLibro_Click(object sender, EventArgs e)
        {
            try
            {

                if (tbAutor.Text == string.Empty)
                    throw new DatosInvalidosException("El campo Autor no puede estar vacío.");

                if (tbTitulo.Text == string.Empty)
                    throw new DatosInvalidosException("El campo Titulo no puede estar vacío.");

                Libro libro = new()
                {
                    ISBN = GenerarISBN(),
                    Autor = tbAutor.Text,
                    Estado = cmbEstado.Text,
                    Titulo = tbTitulo.Text,
                };

                LimpiarCamposLibros();
                repositorioLibros.Agregar(libro);
                RellenarDGVyCMB();
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ElementoEnLaBaseDeDatosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Elemento en base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnModificarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbAutor.Text == string.Empty)
                    throw new DatosInvalidosException("El campo Autor no puede estar vacío.");

                if (tbTitulo.Text == string.Empty)
                    throw new DatosInvalidosException("El campo Titulo no puede estar vacío.");

                Libro libro = new()
                {
                    Autor = tbAutor.Text,
                    Estado = cmbEstado.Text,
                    Titulo = tbTitulo.Text,
                };
                
                string isbn = ObtenerISBNLibro();

                if (isbn == string.Empty)
                    throw new DatosInvalidosException("Por favor, seleccione un libro a modificar.");

                LimpiarCamposLibros();
                repositorioLibros.Modificar(isbn, libro);
                RellenarDGVyCMB();
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ElementoEnLaBaseDeDatosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Elemento en base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                string isbn = ObtenerISBNLibro();

                if (isbn == string.Empty)
                    throw new DatosInvalidosException("Por favor, seleccione un libro a modificar.");

                repositorioLibros.Eliminar(isbn);
                RellenarDGVyCMB();
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ElementoEnLaBaseDeDatosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Elemento en base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAgregarSocio_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbDNI.Text))
                    throw new DatosInvalidosException("El campo DNI no puede estar vacío.");

                if (!int.TryParse(tbDNI.Text, out int dni))
                    throw new DatosInvalidosException("El DNI debe contener solo números.");

                if (string.IsNullOrWhiteSpace(tbNombreCompleto.Text))
                    throw new DatosInvalidosException("El campo Nombre no puede estar vacío.");

                if (string.IsNullOrWhiteSpace(tbEmail.Text))
                    throw new DatosInvalidosException("El campo Email no puede estar vacío.");

                try
                {
                    MailAddress ma = new(tbEmail.Text);
                }
                catch (FormatException)
                {
                    throw new DatosInvalidosException("El formato del Email ingresado no es válido (ej: usuario@dominio.com).");
                }

                if (string.IsNullOrWhiteSpace(tbTelefono.Text))
                    throw new DatosInvalidosException("El campo Teléfono no puede estar vacío.");

                if (!int.TryParse(tbTelefono.Text, out int telefono))
                    throw new DatosInvalidosException("El Teléfono debe contener solo números.");

                Socio socio = new()
                {
                    DNI = int.Parse(tbDNI.Text),
                    NombreCompleto = tbNombreCompleto.Text,
                    Email = tbEmail.Text,
                    Telefono = int.Parse(tbTelefono.Text),
                };

                LimpiarCamposSocios();
                repositorioSocios.Agregar(socio);
                RellenarDGVyCMB();
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ElementoEnLaBaseDeDatosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Elemento en base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnModificarSocio_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(tbNombreCompleto.Text))
                    throw new DatosInvalidosException("El campo Nombre no puede estar vacío.");

                if (string.IsNullOrWhiteSpace(tbEmail.Text))
                    throw new DatosInvalidosException("El campo Email no puede estar vacío.");

                if (string.IsNullOrWhiteSpace(tbTelefono.Text))
                    throw new DatosInvalidosException("El campo Teléfono no puede estar vacío.");

                if (!int.TryParse(tbTelefono.Text, out int telefono))
                    throw new DatosInvalidosException("El Teléfono debe contener solo números.");

                Socio socio = new()
                {
                    NombreCompleto = tbNombreCompleto.Text,
                    Email = tbEmail.Text,
                    Telefono = telefono
                };

                int dni = ObtenerIdSocio();

                if (dni == -1)
                    throw new DatosInvalidosException("Por favor, seleccione un socio a modificar.");

                LimpiarCamposSocios();
                repositorioSocios.Modificar(dni, socio);
                RellenarDGVyCMB();
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ElementoEnLaBaseDeDatosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Elemento en base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarSocio_Click(object sender, EventArgs e)
        {
            try
            {
                int dni = ObtenerIdSocio();

                if (dni == -1)
                    throw new DatosInvalidosException("Por favor, seleccione un socio a modificar.");

                repositorioSocios.Eliminar(dni);
                RellenarDGVyCMB();
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ElementoEnLaBaseDeDatosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Elemento en base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAgregarPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLibro.SelectedIndex == -1)
                    throw new DatosInvalidosException("Debe seleccionar un libro.");

                if (cmbSocio.SelectedIndex == -1)
                    throw new DatosInvalidosException("Debe seleccionar un socio.");

                if (dtpFechaDevolucion.Value <= dtpFechaPrestamo.Value)
                    throw new DatosInvalidosException("La fecha de devolución debe ser posterior a la de préstamo.");

                string titulo = cmbLibro.Text!.ToString()!;
                int dni = int.Parse(cmbSocio.Text!.ToString()!);

                Libro libro = repositorioLibros.ObtenerPorTitulo(titulo)!;
                if (libro.Estado == "Prestado")
                    throw new DatosInvalidosException("El libro seleccionado ya está prestado.");

                Prestamo prestamo = new()
                {
                    FechaPrestamo = DateOnly.FromDateTime(dtpFechaPrestamo.Value),
                    FechaDevolucion = DateOnly.FromDateTime(dtpFechaDevolucion.Value),
                    ISBN = libro.ISBN,
                    DNI = dni
                };

                repositorioPrestamos.Agregar(prestamo);

                libro.Estado = "Prestado";
                repositorioLibros.Modificar(libro.ISBN, libro);

                RellenarDGVyCMB();
                MessageBox.Show("Préstamo registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnModificarPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                int id = ObtenerIdPrestamo();
                if (id == -1)
                    throw new DatosInvalidosException("Debe seleccionar un préstamo.");

                Prestamo prestamo = new()
                {
                    FechaPrestamo = DateOnly.FromDateTime(dtpFechaPrestamo.Value),
                    FechaDevolucion = DateOnly.FromDateTime(dtpFechaDevolucion.Value),
                    ISBN = cmbLibro.SelectedValue!.ToString()!,
                    DNI = int.Parse(cmbSocio.SelectedValue!.ToString()!)
                };

                repositorioPrestamos.Modificar(id, prestamo);
                RellenarDGVyCMB();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDevolverPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                int id = ObtenerIdPrestamo();
                if (id == -1)
                    throw new DatosInvalidosException("Debe seleccionar un préstamo.");

                string isbn = dgvPrestamos.CurrentRow.Cells["ISBN"].Value.ToString()!;
                Libro libro = repositorioLibros.ObtenerPorISBN(isbn)!;

                repositorioPrestamos.Devolver(id);

                libro.Estado = "Disponible";
                repositorioLibros.Modificar(libro.ISBN, libro);

                RellenarDGVyCMB();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Métodos auxiliares
        private void RellenarDGVyCMB()
        {
            cmbLibro.Items.Clear();

            foreach(Libro item in Controladora.Controladora.Instancia.ListarLibros())
                cmbLibro.Items.Add(item.Titulo);

            if (cmbLibro.Items.Count > 0)
                cmbLibro.SelectedIndex = 0;
            else
                cmbLibro.SelectedIndex = -1;

            cmbSocio.Items.Clear();

            foreach (Socio item in Controladora.Controladora.Instancia.ListarSocios())
                cmbSocio.Items.Add(item.DNI);

            if (cmbSocio.Items.Count > 0)
                cmbSocio.SelectedIndex = 0;
            else
                cmbSocio.SelectedIndex = -1;

            cmbEstado.SelectedIndex = 0;

            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = Controladora.Controladora.Instancia.ListarPrestamos();

            dgvLibros.DataSource = null;
            dgvLibros.DataSource = Controladora.Controladora.Instancia.ListarLibros();

            dgvSocios.DataSource = null;
            dgvSocios.DataSource = Controladora.Controladora.Instancia.ListarSocios();
        }

        private string ObtenerISBNLibro()
        {
            try
            {
                if (dgvLibros.CurrentRow == null)
                    return string.Empty;

                object? valor = dgvLibros.CurrentRow.Cells["ISBN"].Value;
                if (valor == null || valor == DBNull.Value)
                    return string.Empty;

                return valor.ToString()!;
            }
            catch
            {
                return string.Empty;
            }
        }

        private int ObtenerIdSocio()
        {
            if (dgvSocios.CurrentRow?.Cells["DNI"].Value is int dni)
                return dni;
            return -1;
        }

        private int ObtenerIdPrestamo()
        {
            if (dgvPrestamos.CurrentRow?.Cells["ID"].Value is int id)
                return id;
            return -1;
        }

        private string GenerarISBN()
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new();
            string nuevoISBN;

            do
            {
                StringBuilder sb = new();

                for (int i = 0; i < 20; i++)
                {
                    int index = random.Next(caracteres.Length);
                    sb.Append(caracteres[index]);
                }

                nuevoISBN = sb.ToString();

            } while (repositorioLibros.ExisteISBN(nuevoISBN));

            return nuevoISBN;
        }

        private void LimpiarCamposLibros()
        {
            tbAutor.Clear();
            tbTitulo.Clear();
            cmbEstado.SelectedIndex = 0;
        }

        private void LimpiarCamposSocios()
        {
            tbDNI.Clear();
            tbNombreCompleto.Clear();
            tbEmail.Clear();
            tbTelefono.Clear();
        }
    }
}
