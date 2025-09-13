namespace LucianoGaloMigoni_AppCRUD_Dataset
{
    partial class frmBaseDatosDataSet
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaseDatosDataSet));
            btnRefrescar = new FontAwesome.Sharp.IconButton();
            lblNombre = new Label();
            tbNombre = new TextBox();
            label1 = new Label();
            tbEdad = new TextBox();
            btnAgregar = new FontAwesome.Sharp.IconButton();
            btnModificar = new FontAwesome.Sharp.IconButton();
            btnEliminar = new FontAwesome.Sharp.IconButton();
            dgvCRUD = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCRUD).BeginInit();
            SuspendLayout();
            // 
            // btnRefrescar
            // 
            btnRefrescar.Anchor = AnchorStyles.None;
            btnRefrescar.BackColor = Color.FromArgb(80, 140, 200);
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderSize = 0;
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.ForeColor = SystemColors.MenuText;
            btnRefrescar.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            btnRefrescar.IconColor = SystemColors.MenuText;
            btnRefrescar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRefrescar.IconSize = 32;
            btnRefrescar.ImageAlign = ContentAlignment.MiddleLeft;
            btnRefrescar.Location = new Point(684, 402);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Padding = new Padding(4, 0, 0, 0);
            btnRefrescar.Size = new Size(104, 36);
            btnRefrescar.TabIndex = 19;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.TextAlign = ContentAlignment.MiddleLeft;
            btnRefrescar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += BtnRefrescar_Click;
            // 
            // lblNombre
            // 
            lblNombre.Anchor = AnchorStyles.None;
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(230, 230, 230);
            lblNombre.Location = new Point(516, 12);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(73, 21);
            lblNombre.TabIndex = 20;
            lblNombre.Text = "Nombre";
            // 
            // tbNombre
            // 
            tbNombre.Anchor = AnchorStyles.None;
            tbNombre.Font = new Font("Segoe UI", 12F);
            tbNombre.Location = new Point(516, 36);
            tbNombre.MaxLength = 50;
            tbNombre.Multiline = true;
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(272, 31);
            tbNombre.TabIndex = 21;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(516, 76);
            label1.Name = "label1";
            label1.Size = new Size(48, 21);
            label1.TabIndex = 22;
            label1.Text = "Edad";
            // 
            // tbEdad
            // 
            tbEdad.Anchor = AnchorStyles.None;
            tbEdad.Font = new Font("Segoe UI", 12F);
            tbEdad.Location = new Point(516, 100);
            tbEdad.MaxLength = 50;
            tbEdad.Multiline = true;
            tbEdad.Name = "tbEdad";
            tbEdad.Size = new Size(272, 31);
            tbEdad.TabIndex = 23;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.None;
            btnAgregar.BackColor = Color.FromArgb(80, 140, 200);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = SystemColors.MenuText;
            btnAgregar.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            btnAgregar.IconColor = SystemColors.MenuText;
            btnAgregar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAgregar.IconSize = 32;
            btnAgregar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgregar.Location = new Point(516, 149);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Padding = new Padding(8, 0, 0, 0);
            btnAgregar.Size = new Size(127, 36);
            btnAgregar.TabIndex = 24;
            btnAgregar.Text = "Agregar";
            btnAgregar.TextAlign = ContentAlignment.MiddleLeft;
            btnAgregar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += BtnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Anchor = AnchorStyles.None;
            btnModificar.BackColor = Color.FromArgb(220, 170, 80);
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = SystemColors.MenuText;
            btnModificar.IconChar = FontAwesome.Sharp.IconChar.Pen;
            btnModificar.IconColor = SystemColors.MenuText;
            btnModificar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnModificar.IconSize = 32;
            btnModificar.ImageAlign = ContentAlignment.MiddleLeft;
            btnModificar.Location = new Point(661, 149);
            btnModificar.Name = "btnModificar";
            btnModificar.Padding = new Padding(8, 0, 0, 0);
            btnModificar.Size = new Size(127, 36);
            btnModificar.TabIndex = 25;
            btnModificar.Text = "Modificar";
            btnModificar.TextAlign = ContentAlignment.MiddleLeft;
            btnModificar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += BtnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.None;
            btnEliminar.BackColor = Color.FromArgb(200, 80, 90);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = SystemColors.MenuText;
            btnEliminar.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnEliminar.IconColor = SystemColors.MenuText;
            btnEliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEliminar.IconSize = 32;
            btnEliminar.ImageAlign = ContentAlignment.MiddleLeft;
            btnEliminar.Location = new Point(516, 201);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Padding = new Padding(8, 0, 0, 0);
            btnEliminar.Size = new Size(127, 36);
            btnEliminar.TabIndex = 26;
            btnEliminar.Text = "Eliminar";
            btnEliminar.TextAlign = ContentAlignment.MiddleLeft;
            btnEliminar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // dgvCRUD
            // 
            dgvCRUD.AllowUserToAddRows = false;
            dgvCRUD.AllowUserToDeleteRows = false;
            dgvCRUD.AllowUserToResizeColumns = false;
            dgvCRUD.AllowUserToResizeRows = false;
            dgvCRUD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCRUD.BackgroundColor = Color.FromArgb(36, 36, 40);
            dgvCRUD.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCRUD.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCRUD.ColumnHeadersHeight = 35;
            dgvCRUD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCRUD.Location = new Point(8, 12);
            dgvCRUD.Margin = new Padding(40);
            dgvCRUD.MaximumSize = new Size(0, 1400);
            dgvCRUD.MultiSelect = false;
            dgvCRUD.Name = "dgvCRUD";
            dgvCRUD.ReadOnly = true;
            dgvCRUD.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvCRUD.ScrollBars = ScrollBars.Vertical;
            dgvCRUD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCRUD.Size = new Size(498, 426);
            dgvCRUD.TabIndex = 27;
            dgvCRUD.CellClick += DgvCRUD_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 20);
            ClientSize = new Size(800, 450);
            Controls.Add(dgvCRUD);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregar);
            Controls.Add(label1);
            Controls.Add(tbEdad);
            Controls.Add(lblNombre);
            Controls.Add(tbNombre);
            Controls.Add(btnRefrescar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(816, 489);
            MinimumSize = new Size(816, 489);
            Name = "Form1";
            Text = "Aplicación CRUD Dataset";
            ((System.ComponentModel.ISupportInitialize)dgvCRUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FontAwesome.Sharp.IconButton btnRefrescar;
        private Label lblNombre;
        private TextBox tbNombre;
        private Label label1;
        private TextBox tbEdad;
        private FontAwesome.Sharp.IconButton btnAgregar;
        private FontAwesome.Sharp.IconButton btnModificar;
        private FontAwesome.Sharp.IconButton btnEliminar;
        private DataGridView dgvCRUD;
    }
}
