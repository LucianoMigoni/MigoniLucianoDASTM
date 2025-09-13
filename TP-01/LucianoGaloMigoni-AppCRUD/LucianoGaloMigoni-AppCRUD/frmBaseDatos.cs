using LucianoGaloMigoni_AppCRUD.DB;

namespace LucianoGaloMigoni_AppCRUD
{
    public partial class frmBaseDatos : Form
    {
        public frmBaseDatos()
        {
            InitializeComponent();
        }

        private void frmBaseDatos_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void BtnProbarConexion_Click(object sender, EventArgs e)
        {
            PeopleDB oPeople = new();

            if (oPeople.Ok())
                MessageBox.Show("Conectado a la base de datos. ✔", "Conexión", MessageBoxButtons.OK);
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            PeopleDB oPeopleDB = new();

            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(tbNombre.Text))
                {
                    MessageBox.Show("El nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(tbEdad.Text, out int edad) || edad <= 0)
                {
                    MessageBox.Show("Ingrese una edad válida (número mayor a 0).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                oPeopleDB.Add(tbNombre.Text.Trim(), edad);
                RefreshData();

                // Limpio los campos
                tbNombre.Clear();
                tbEdad.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ha ocurrido un error al agregar una persona: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnModificador_Click(object sender, EventArgs e)
        {
            PeopleDB oPeopleDB = new();

            try
            {
                // Validaciones de selección
                if (cmbPersAMod.SelectedItem is null)
                {
                    MessageBox.Show("Seleccione una persona para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(tbNombreMod.Text))
                {
                    MessageBox.Show("El nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(tbEdadMod.Text, out int edad) || edad <= 0)
                {
                    MessageBox.Show("Ingrese una edad válida (número mayor a 0).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Obtengo ID desde el ComboBox
                int id = int.Parse(cmbPersAMod.SelectedItem.ToString()!.Split(") ")[0]);

                oPeopleDB.Update(tbNombreMod.Text.Trim(), edad, id);
                RefreshData();

                // Limpio los campos
                tbNombreMod.Clear();
                tbEdadMod.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ha ocurrido un error al modificar la persona: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            PeopleDB oPeopleDB = new();

            try
            {
                if (cmbPersEliminar.SelectedItem is not null)
                {
                    int id = int.Parse(cmbPersEliminar.SelectedItem.ToString()!.Split(") ")[0]);
                    oPeopleDB.Delete(id);
                    RefreshData();
                }
                else
                {
                    MessageBox.Show("Seleccione una persona para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ha ocurrido un error al eliminar la persona: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Métodos auxiliares
        private void RefreshData()
        {
            PeopleDB oPeopleDB = new();
            CargarDatosCMB();
            dgvBaseDeDatos.DataSource = oPeopleDB.Get();
        }

        private void CargarDatosCMB()
        {
            PeopleDB oPeopleDB = new();
            cmbPersAMod.Items.Clear();
            cmbPersEliminar.Items.Clear();

            List<PeopleDB.People> listaPersonas = oPeopleDB.Get();

            foreach (PeopleDB.People persona in listaPersonas)
            {
                string display = $"{persona.Id}) {persona.Nombre}";
                cmbPersAMod.Items.Add(display);
                cmbPersEliminar.Items.Add(display);
            }
        }
    }
}
