namespace LucianoGaloMigoni_AppCRUD
{
    partial class frmBaseDatos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaseDatos));
            dgvBaseDeDatos = new DataGridView();
            btnProbarConexion = new Button();
            btnActualizar = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            panel4 = new Panel();
            panel2 = new Panel();
            panel6 = new Panel();
            btnEliminar = new Button();
            cmbPersEliminar = new ComboBox();
            label6 = new Label();
            panel5 = new Panel();
            btnModificador = new Button();
            tbEdadMod = new TextBox();
            cmbPersAMod = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            tbNombreMod = new TextBox();
            panel3 = new Panel();
            btnAgregar = new Button();
            tbEdad = new TextBox();
            label2 = new Label();
            tbNombre = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBaseDeDatos).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvBaseDeDatos
            // 
            dgvBaseDeDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaseDeDatos.BackgroundColor = Color.FromArgb(22, 153, 118);
            dgvBaseDeDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaseDeDatos.Dock = DockStyle.Fill;
            dgvBaseDeDatos.Location = new Point(8, 8);
            dgvBaseDeDatos.Margin = new Padding(8);
            dgvBaseDeDatos.Name = "dgvBaseDeDatos";
            dgvBaseDeDatos.ReadOnly = true;
            dgvBaseDeDatos.Size = new Size(588, 434);
            dgvBaseDeDatos.TabIndex = 0;
            // 
            // btnProbarConexion
            // 
            btnProbarConexion.Anchor = AnchorStyles.None;
            btnProbarConexion.BackColor = Color.FromArgb(20, 90, 160);
            btnProbarConexion.Cursor = Cursors.Hand;
            btnProbarConexion.FlatStyle = FlatStyle.Flat;
            btnProbarConexion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProbarConexion.ForeColor = Color.FromArgb(35, 150, 245);
            btnProbarConexion.Location = new Point(479, 196);
            btnProbarConexion.Name = "btnProbarConexion";
            btnProbarConexion.Size = new Size(111, 27);
            btnProbarConexion.TabIndex = 1;
            btnProbarConexion.Text = "Probar Conexión";
            btnProbarConexion.UseVisualStyleBackColor = false;
            btnProbarConexion.Click += BtnProbarConexion_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.None;
            btnActualizar.BackColor = Color.FromArgb(20, 90, 160);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.FromArgb(35, 150, 245);
            btnActualizar.Location = new Point(479, 163);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(111, 27);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(32, 32, 32);
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(dgvBaseDeDatos, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(7);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1209, 450);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(607, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(599, 444);
            panel1.TabIndex = 4;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(32, 32, 32);
            panel4.Controls.Add(btnActualizar);
            panel4.Controls.Add(btnProbarConexion);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 215);
            panel4.Name = "panel4";
            panel4.Size = new Size(599, 229);
            panel4.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(599, 215);
            panel2.TabIndex = 3;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(32, 32, 32);
            panel6.Controls.Add(btnEliminar);
            panel6.Controls.Add(cmbPersEliminar);
            panel6.Controls.Add(label6);
            panel6.Dock = DockStyle.Left;
            panel6.Location = new Point(400, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(200, 215);
            panel6.TabIndex = 2;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.None;
            btnEliminar.BackColor = Color.FromArgb(130, 13, 33);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.FromArgb(205, 29, 59);
            btnEliminar.Location = new Point(16, 150);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(160, 27);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // cmbPersEliminar
            // 
            cmbPersEliminar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersEliminar.FormattingEnabled = true;
            cmbPersEliminar.Location = new Point(121, 118);
            cmbPersEliminar.Name = "cmbPersEliminar";
            cmbPersEliminar.Size = new Size(55, 23);
            cmbPersEliminar.TabIndex = 20;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(24, 121);
            label6.Name = "label6";
            label6.Size = new Size(94, 15);
            label6.TabIndex = 19;
            label6.Text = "Pers. a eliminar:";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(32, 32, 32);
            panel5.Controls.Add(btnModificador);
            panel5.Controls.Add(tbEdadMod);
            panel5.Controls.Add(cmbPersAMod);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(tbNombreMod);
            panel5.Dock = DockStyle.Left;
            panel5.Location = new Point(200, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(200, 215);
            panel5.TabIndex = 1;
            // 
            // btnModificador
            // 
            btnModificador.Anchor = AnchorStyles.None;
            btnModificador.BackColor = Color.FromArgb(200, 160, 25);
            btnModificador.Cursor = Cursors.Hand;
            btnModificador.FlatStyle = FlatStyle.Flat;
            btnModificador.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnModificador.ForeColor = Color.FromArgb(245, 205, 35);
            btnModificador.Location = new Point(17, 150);
            btnModificador.Name = "btnModificador";
            btnModificador.Size = new Size(160, 27);
            btnModificador.TabIndex = 10;
            btnModificador.Text = "Modificar";
            btnModificador.UseVisualStyleBackColor = false;
            btnModificador.Click += BtnModificador_Click;
            // 
            // tbEdadMod
            // 
            tbEdadMod.Anchor = AnchorStyles.None;
            tbEdadMod.Location = new Point(77, 112);
            tbEdadMod.Name = "tbEdadMod";
            tbEdadMod.Size = new Size(100, 23);
            tbEdadMod.TabIndex = 18;
            // 
            // cmbPersAMod
            // 
            cmbPersAMod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersAMod.FormattingEnabled = true;
            cmbPersAMod.Location = new Point(122, 54);
            cmbPersAMod.Name = "cmbPersAMod";
            cmbPersAMod.Size = new Size(55, 23);
            cmbPersAMod.TabIndex = 17;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(17, 57);
            label5.Name = "label5";
            label5.Size = new Size(102, 15);
            label5.TabIndex = 15;
            label5.Text = "Pers. a modificar:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(17, 86);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 10;
            label4.Text = "Nombre:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(35, 115);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 12;
            label3.Text = "Edad:";
            // 
            // tbNombreMod
            // 
            tbNombreMod.Anchor = AnchorStyles.None;
            tbNombreMod.Location = new Point(77, 83);
            tbNombreMod.Name = "tbNombreMod";
            tbNombreMod.Size = new Size(100, 23);
            tbNombreMod.TabIndex = 11;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(32, 32, 32);
            panel3.Controls.Add(btnAgregar);
            panel3.Controls.Add(tbEdad);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(tbNombre);
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(200, 215);
            panel3.TabIndex = 0;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.None;
            btnAgregar.BackColor = Color.FromArgb(13, 130, 105);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.FromArgb(29, 205, 159);
            btnAgregar.Location = new Point(15, 151);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(160, 27);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += BtnAgregar_Click;
            // 
            // tbEdad
            // 
            tbEdad.Anchor = AnchorStyles.None;
            tbEdad.Location = new Point(75, 111);
            tbEdad.Name = "tbEdad";
            tbEdad.Size = new Size(100, 23);
            tbEdad.TabIndex = 8;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(33, 114);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 7;
            label2.Text = "Edad:";
            // 
            // tbNombre
            // 
            tbNombre.Anchor = AnchorStyles.None;
            tbNombre.Location = new Point(75, 82);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(100, 23);
            tbNombre.TabIndex = 6;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(15, 85);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 5;
            label1.Text = "Nombre:";
            // 
            // frmBaseDatos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(5, 5, 5);
            ClientSize = new Size(1209, 450);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1225, 489);
            Name = "frmBaseDatos";
            Text = "Aplicación Base de Datos";
            Load += frmBaseDatos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBaseDeDatos).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvBaseDeDatos;
        private Button btnProbarConexion;
        private Button btnActualizar;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Button btnAgregar;
        private TextBox tbEdad;
        private Label label2;
        private TextBox tbNombre;
        private Label label1;
        private Panel panel4;
        private Panel panel5;
        private Label label5;
        private TextBox textBox3;
        private Button button1;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private TextBox tbNombreMod;
        private ComboBox cmbPersAMod;
        private Button btnModificador;
        private TextBox tbEdadMod;
        private Panel panel6;
        private Button btnEliminar;
        private ComboBox cmbPersEliminar;
        private Label label6;
    }
}
