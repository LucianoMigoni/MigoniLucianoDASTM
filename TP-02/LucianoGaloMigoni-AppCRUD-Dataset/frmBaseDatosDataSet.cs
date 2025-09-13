namespace LucianoGaloMigoni_AppCRUD_Dataset
{
    public partial class frmBaseDatosDataSet : Form
    {
        public frmBaseDatosDataSet()
        {
            InitializeComponent();
            CargarDatos();
        }

        // Método para cargar o refrescar los datos en el DataGridView
        private void CargarDatos()
        {
            try
            {
                dsCrudTableAdapters.PersonasTableAdapter ta = new();
                dsCrud.PersonasDataTable dt = ta.GetData();
                dgvCRUD.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los datos:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        // Validación de campos de texto
        private bool ValidarEntradas()
        {
            if (string.IsNullOrWhiteSpace(tbNombre.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(tbEdad.Text, out int edad))
            {
                MessageBox.Show("La edad debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (edad < 0 || edad > 120)
            {
                MessageBox.Show("La edad debe estar entre 0 y 120.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas()) return;

            try
            {
                dsCrudTableAdapters.PersonasTableAdapter ta = new();
                ta.Add(tbNombre.Text.Trim(), int.Parse(tbEdad.Text));
                CargarDatos();
                tbNombre.Clear();
                tbEdad.Clear();

                MessageBox.Show("Registro agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetId()
        {
            try
            {
                if (dgvCRUD.CurrentRow != null)
                {
                    return Convert.ToInt32(dgvCRUD.CurrentRow.Cells[0].Value);
                }
            }
            catch { }
            return null;
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas()) return;

            try
            {
                int? ID = GetId();
                if (ID == null)
                {
                    MessageBox.Show("Debes seleccionar un registro para modificar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dsCrudTableAdapters.PersonasTableAdapter ta = new();
                ta.Edit(tbNombre.Text.Trim(), int.Parse(tbEdad.Text), (int)ID);

                CargarDatos();

                MessageBox.Show("Registro modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al modificar:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DgvCRUD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int? ID = GetId();
            if (ID == null) return;

            try
            {
                dsCrudTableAdapters.PersonasTableAdapter ta = new();
                dsCrud.PersonasDataTable dt = ta.GetDataByID((int)ID);

                if (dt.Rows.Count > 0)
                {
                    dsCrud.PersonasRow row = (dsCrud.PersonasRow)dt.Rows[0];
                    tbNombre.Text = row.name;
                    tbEdad.Text = row.age.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar fila:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            int? ID = GetId();
            if (ID == null)
            {
                MessageBox.Show("Debes seleccionar un registro para eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("¿Seguro que deseas eliminar este registro?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.No) return;

            try
            {
                dsCrudTableAdapters.PersonasTableAdapter ta = new();
                ta.Delete1((int)ID);

                tbNombre.Clear();
                tbEdad.Clear();
                CargarDatos();

                MessageBox.Show("Registro eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
