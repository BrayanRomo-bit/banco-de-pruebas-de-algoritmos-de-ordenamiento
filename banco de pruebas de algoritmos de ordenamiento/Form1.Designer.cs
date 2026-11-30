namespace banco_de_pruebas_de_algoritmos_de_ordenamiento
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel tlpPrincipal;
        private FlowLayoutPanel flpControles;
        private Label lblTamano;
        private ComboBox cmbTamano;
        private Label lblCondicion;
        private ComboBox cmbCondicion;
        private Button btnEjecutar;
        private Button btnCancelar;
        private Button btnLimpiar;
        private TabControl tabContenido;
        private TabPage tabResultados;
        private DataGridView dgvResultados;
        private DataGridViewTextBoxColumn colAlgoritmo;
        private DataGridViewTextBoxColumn colTamano;
        private DataGridViewTextBoxColumn colCondicion;
        private DataGridViewTextBoxColumn colTiempoMs;
        private DataGridViewTextBoxColumn colCpuMs;
        private DataGridViewTextBoxColumn colIntercambios;
        private DataGridViewTextBoxColumn colEstado;
        private TabPage tabGrafica;
        private TableLayoutPanel tlpGrafica;
        private FlowLayoutPanel flpFiltroGrafica;
        private Label lblFiltroTamano;
        private ComboBox cmbFiltroTamanoGrafica;
        private Label lblFiltroCondicion;
        private ComboBox cmbFiltroCondicionGrafica;
        private Panel pnlGrafica;
        private TableLayoutPanel tlpEstado;
        private Label lblEstado;
        private ProgressBar progressBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tlpPrincipal = new TableLayoutPanel();
            flpControles = new FlowLayoutPanel();
            lblTamano = new Label();
            cmbTamano = new ComboBox();
            lblCondicion = new Label();
            cmbCondicion = new ComboBox();
            btnEjecutar = new Button();
            btnCancelar = new Button();
            btnLimpiar = new Button();
            tabContenido = new TabControl();
            tabResultados = new TabPage();
            dgvResultados = new DataGridView();
            colAlgoritmo = new DataGridViewTextBoxColumn();
            colTamano = new DataGridViewTextBoxColumn();
            colCondicion = new DataGridViewTextBoxColumn();
            colTiempoMs = new DataGridViewTextBoxColumn();
            colCpuMs = new DataGridViewTextBoxColumn();
            colIntercambios = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            tabGrafica = new TabPage();
            tlpGrafica = new TableLayoutPanel();
            flpFiltroGrafica = new FlowLayoutPanel();
            lblFiltroTamano = new Label();
            cmbFiltroTamanoGrafica = new ComboBox();
            lblFiltroCondicion = new Label();
            cmbFiltroCondicionGrafica = new ComboBox();
            pnlGrafica = new Panel();
            tlpEstado = new TableLayoutPanel();
            lblEstado = new Label();
            progressBar = new ProgressBar();
            tlpPrincipal.SuspendLayout();
            flpControles.SuspendLayout();
            tabContenido.SuspendLayout();
            tabResultados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            tabGrafica.SuspendLayout();
            tlpGrafica.SuspendLayout();
            flpFiltroGrafica.SuspendLayout();
            tlpEstado.SuspendLayout();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.ColumnCount = 1;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPrincipal.Controls.Add(flpControles, 0, 0);
            tlpPrincipal.Controls.Add(tabContenido, 0, 1);
            tlpPrincipal.Controls.Add(tlpEstado, 0, 2);
            tlpPrincipal.Dock = DockStyle.Fill;
            tlpPrincipal.Location = new Point(0, 0);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.Padding = new Padding(12);
            tlpPrincipal.RowCount = 3;
            tlpPrincipal.RowStyles.Add(new RowStyle());
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.RowStyles.Add(new RowStyle());
            tlpPrincipal.Size = new Size(960, 620);
            tlpPrincipal.TabIndex = 0;
            // 
            // flpControles
            // 
            flpControles.AutoSize = true;
            flpControles.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpControles.Controls.Add(lblTamano);
            flpControles.Controls.Add(cmbTamano);
            flpControles.Controls.Add(lblCondicion);
            flpControles.Controls.Add(cmbCondicion);
            flpControles.Controls.Add(btnEjecutar);
            flpControles.Controls.Add(btnCancelar);
            flpControles.Controls.Add(btnLimpiar);
            flpControles.Dock = DockStyle.Fill;
            flpControles.Location = new Point(15, 15);
            flpControles.Margin = new Padding(3, 3, 3, 10);
            flpControles.Name = "flpControles";
            flpControles.Size = new Size(930, 38);
            flpControles.TabIndex = 0;
            // 
            // lblTamano
            // 
            lblTamano.AutoSize = true;
            lblTamano.Location = new Point(3, 10);
            lblTamano.Margin = new Padding(3, 10, 4, 3);
            lblTamano.Name = "lblTamano";
            lblTamano.Size = new Size(67, 21);
            lblTamano.TabIndex = 0;
            lblTamano.Text = "Tamano:";
            // 
            // cmbTamano
            // 
            cmbTamano.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTamano.FormattingEnabled = true;
            cmbTamano.Items.AddRange(new object[] { "Todos (10k, 50k, 100k)", "10000", "50000", "100000" });
            cmbTamano.Location = new Point(77, 6);
            cmbTamano.Margin = new Padding(3, 6, 14, 3);
            cmbTamano.Name = "cmbTamano";
            cmbTamano.Size = new Size(175, 29);
            cmbTamano.TabIndex = 1;
            // 
            // lblCondicion
            // 
            lblCondicion.AutoSize = true;
            lblCondicion.Location = new Point(269, 10);
            lblCondicion.Margin = new Padding(3, 10, 4, 3);
            lblCondicion.Name = "lblCondicion";
            lblCondicion.Size = new Size(83, 21);
            lblCondicion.TabIndex = 2;
            lblCondicion.Text = "Condicion:";
            // 
            // cmbCondicion
            // 
            cmbCondicion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCondicion.FormattingEnabled = true;
            cmbCondicion.Items.AddRange(new object[] { "Todas", "Aleatorio", "Ordenado", "Inverso" });
            cmbCondicion.Location = new Point(359, 6);
            cmbCondicion.Margin = new Padding(3, 6, 18, 3);
            cmbCondicion.Name = "cmbCondicion";
            cmbCondicion.Size = new Size(130, 29);
            cmbCondicion.TabIndex = 3;
            // 
            // btnEjecutar
            // 
            btnEjecutar.BackColor = Color.FromArgb(37, 99, 235);
            btnEjecutar.Cursor = Cursors.Hand;
            btnEjecutar.FlatAppearance.BorderSize = 0;
            btnEjecutar.FlatStyle = FlatStyle.Flat;
            btnEjecutar.ForeColor = Color.White;
            btnEjecutar.Location = new Point(510, 3);
            btnEjecutar.Margin = new Padding(3, 3, 8, 3);
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Size = new Size(132, 32);
            btnEjecutar.TabIndex = 4;
            btnEjecutar.Text = "Ejecutar pruebas";
            btnEjecutar.UseVisualStyleBackColor = false;
            btnEjecutar.Click += btnEjecutar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(241, 243, 245);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Enabled = false;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.FromArgb(33, 37, 41);
            btnCancelar.Location = new Point(653, 3);
            btnCancelar.Margin = new Padding(3, 3, 8, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(96, 32);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(241, 243, 245);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(33, 37, 41);
            btnLimpiar.Location = new Point(760, 3);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(90, 32);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // tabContenido
            // 
            tabContenido.Controls.Add(tabResultados);
            tabContenido.Controls.Add(tabGrafica);
            tabContenido.Dock = DockStyle.Fill;
            tabContenido.Location = new Point(15, 66);
            tabContenido.Name = "tabContenido";
            tabContenido.SelectedIndex = 0;
            tabContenido.Size = new Size(930, 496);
            tabContenido.TabIndex = 1;
            tabContenido.SelectedIndexChanged += tabContenido_SelectedIndexChanged;
            // 
            // tabResultados
            // 
            tabResultados.BackColor = Color.White;
            tabResultados.Controls.Add(dgvResultados);
            tabResultados.Location = new Point(4, 30);
            tabResultados.Name = "tabResultados";
            tabResultados.Padding = new Padding(6);
            tabResultados.Size = new Size(922, 462);
            tabResultados.TabIndex = 0;
            tabResultados.Text = "Tabla de rendimiento";
            // 
            // dgvResultados
            // 
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dgvResultados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.BackgroundColor = Color.White;
            dgvResultados.BorderStyle = BorderStyle.None;
            dgvResultados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResultados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 243, 245);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle2.Padding = new Padding(6, 8, 6, 8);
            dgvResultados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvResultados.ColumnHeadersHeight = 36;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { colAlgoritmo, colTamano, colCondicion, colTiempoMs, colCpuMs, colIntercambios, colEstado });
            dgvResultados.Dock = DockStyle.Fill;
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.GridColor = Color.FromArgb(233, 236, 239);
            dgvResultados.Location = new Point(6, 6);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.RowTemplate.Height = 30;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.Size = new Size(910, 450);
            dgvResultados.TabIndex = 0;
            // 
            // colAlgoritmo
            // 
            colAlgoritmo.FillWeight = 24F;
            colAlgoritmo.HeaderText = "Algoritmo";
            colAlgoritmo.MinimumWidth = 6;
            colAlgoritmo.Name = "colAlgoritmo";
            colAlgoritmo.ReadOnly = true;
            // 
            // colTamano
            // 
            colTamano.FillWeight = 14F;
            colTamano.HeaderText = "Registros";
            colTamano.MinimumWidth = 6;
            colTamano.Name = "colTamano";
            colTamano.ReadOnly = true;
            // 
            // colCondicion
            // 
            colCondicion.FillWeight = 16F;
            colCondicion.HeaderText = "Condicion";
            colCondicion.MinimumWidth = 6;
            colCondicion.Name = "colCondicion";
            colCondicion.ReadOnly = true;
            // 
            // colTiempoMs
            // 
            colTiempoMs.FillWeight = 16F;
            colTiempoMs.HeaderText = "Tiempo (ms)";
            colTiempoMs.MinimumWidth = 6;
            colTiempoMs.Name = "colTiempoMs";
            colTiempoMs.ReadOnly = true;
            // 
            // colCpuMs
            // 
            colCpuMs.FillWeight = 16F;
            colCpuMs.HeaderText = "CPU (ms)";
            colCpuMs.MinimumWidth = 6;
            colCpuMs.Name = "colCpuMs";
            colCpuMs.ReadOnly = true;
            colIntercambios.FillWeight = 16F;
            colIntercambios.HeaderText = "Intercambios";
            colIntercambios.MinimumWidth = 6;
            colIntercambios.Name = "colIntercambios";
            colIntercambios.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.FillWeight = 14F;
            colEstado.HeaderText = "Verificacion";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // tabGrafica
            // 
            tabGrafica.BackColor = Color.White;
            tabGrafica.Controls.Add(tlpGrafica);
            tabGrafica.Location = new Point(4, 29);
            tabGrafica.Name = "tabGrafica";
            tabGrafica.Padding = new Padding(8);
            tabGrafica.Size = new Size(922, 463);
            tabGrafica.TabIndex = 1;
            tabGrafica.Text = "Grafica de tiempos";
            // 
            // tlpGrafica
            // 
            tlpGrafica.ColumnCount = 1;
            tlpGrafica.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGrafica.Controls.Add(flpFiltroGrafica, 0, 0);
            tlpGrafica.Controls.Add(pnlGrafica, 0, 1);
            tlpGrafica.Dock = DockStyle.Fill;
            tlpGrafica.Location = new Point(8, 8);
            tlpGrafica.Name = "tlpGrafica";
            tlpGrafica.RowCount = 2;
            tlpGrafica.RowStyles.Add(new RowStyle());
            tlpGrafica.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGrafica.Size = new Size(906, 447);
            tlpGrafica.TabIndex = 0;
            // 
            // flpFiltroGrafica
            // 
            flpFiltroGrafica.AutoSize = true;
            flpFiltroGrafica.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFiltroGrafica.Controls.Add(lblFiltroTamano);
            flpFiltroGrafica.Controls.Add(cmbFiltroTamanoGrafica);
            flpFiltroGrafica.Controls.Add(lblFiltroCondicion);
            flpFiltroGrafica.Controls.Add(cmbFiltroCondicionGrafica);
            flpFiltroGrafica.Dock = DockStyle.Fill;
            flpFiltroGrafica.Location = new Point(3, 3);
            flpFiltroGrafica.Name = "flpFiltroGrafica";
            flpFiltroGrafica.Size = new Size(900, 35);
            flpFiltroGrafica.TabIndex = 0;
            // 
            // lblFiltroTamano
            // 
            lblFiltroTamano.AutoSize = true;
            lblFiltroTamano.Location = new Point(3, 8);
            lblFiltroTamano.Margin = new Padding(3, 8, 4, 3);
            lblFiltroTamano.Name = "lblFiltroTamano";
            lblFiltroTamano.Size = new Size(78, 21);
            lblFiltroTamano.TabIndex = 0;
            lblFiltroTamano.Text = "Registros:";
            // 
            // cmbFiltroTamanoGrafica
            // 
            cmbFiltroTamanoGrafica.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroTamanoGrafica.FormattingEnabled = true;
            cmbFiltroTamanoGrafica.Items.AddRange(new object[] { "10000", "50000", "100000" });
            cmbFiltroTamanoGrafica.Location = new Point(88, 4);
            cmbFiltroTamanoGrafica.Margin = new Padding(3, 4, 14, 3);
            cmbFiltroTamanoGrafica.Name = "cmbFiltroTamanoGrafica";
            cmbFiltroTamanoGrafica.Size = new Size(120, 29);
            cmbFiltroTamanoGrafica.TabIndex = 1;
            cmbFiltroTamanoGrafica.SelectedIndexChanged += FiltroGrafica_SelectedIndexChanged;
            // 
            // lblFiltroCondicion
            // 
            lblFiltroCondicion.AutoSize = true;
            lblFiltroCondicion.Location = new Point(225, 8);
            lblFiltroCondicion.Margin = new Padding(3, 8, 4, 3);
            lblFiltroCondicion.Name = "lblFiltroCondicion";
            lblFiltroCondicion.Size = new Size(83, 21);
            lblFiltroCondicion.TabIndex = 2;
            lblFiltroCondicion.Text = "Condicion:";
            // 
            // cmbFiltroCondicionGrafica
            // 
            cmbFiltroCondicionGrafica.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroCondicionGrafica.FormattingEnabled = true;
            cmbFiltroCondicionGrafica.Items.AddRange(new object[] { "Aleatorio", "Ordenado", "Inverso" });
            cmbFiltroCondicionGrafica.Location = new Point(315, 4);
            cmbFiltroCondicionGrafica.Margin = new Padding(3, 4, 3, 3);
            cmbFiltroCondicionGrafica.Name = "cmbFiltroCondicionGrafica";
            cmbFiltroCondicionGrafica.Size = new Size(130, 29);
            cmbFiltroCondicionGrafica.TabIndex = 3;
            cmbFiltroCondicionGrafica.SelectedIndexChanged += FiltroGrafica_SelectedIndexChanged;
            // 
            // pnlGrafica
            // 
            pnlGrafica.BackColor = Color.White;
            pnlGrafica.Dock = DockStyle.Fill;
            pnlGrafica.Location = new Point(3, 44);
            pnlGrafica.Name = "pnlGrafica";
            pnlGrafica.Size = new Size(900, 400);
            pnlGrafica.TabIndex = 1;
            pnlGrafica.Paint += pnlGrafica_Paint;
            pnlGrafica.Resize += pnlGrafica_Resize;
            // 
            // tlpEstado
            // 
            tlpEstado.AutoSize = true;
            tlpEstado.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpEstado.ColumnCount = 2;
            tlpEstado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEstado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tlpEstado.Controls.Add(lblEstado, 0, 0);
            tlpEstado.Controls.Add(progressBar, 1, 0);
            tlpEstado.Dock = DockStyle.Fill;
            tlpEstado.Location = new Point(15, 575);
            tlpEstado.Margin = new Padding(3, 10, 3, 3);
            tlpEstado.Name = "tlpEstado";
            tlpEstado.RowCount = 1;
            tlpEstado.RowStyles.Add(new RowStyle());
            tlpEstado.Size = new Size(930, 30);
            tlpEstado.TabIndex = 2;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.ForeColor = Color.FromArgb(73, 80, 87);
            lblEstado.Location = new Point(3, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(704, 30);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Listo para ejecutar pruebas.";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.Dock = DockStyle.Fill;
            progressBar.Location = new Point(713, 3);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(214, 24);
            progressBar.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(960, 620);
            Controls.Add(tlpPrincipal);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(760, 480);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Banco de pruebas de algoritmos de ordenamiento";
            FormClosing += Form1_FormClosing;
            tlpPrincipal.ResumeLayout(false);
            tlpPrincipal.PerformLayout();
            flpControles.ResumeLayout(false);
            flpControles.PerformLayout();
            tabContenido.ResumeLayout(false);
            tabResultados.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            tabGrafica.ResumeLayout(false);
            tlpGrafica.ResumeLayout(false);
            tlpGrafica.PerformLayout();
            flpFiltroGrafica.ResumeLayout(false);
            flpFiltroGrafica.PerformLayout();
            tlpEstado.ResumeLayout(false);
            tlpEstado.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
