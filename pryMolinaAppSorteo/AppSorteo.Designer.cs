namespace pryMolinaAppSorteo
{
    partial class frmAppSorteo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAppSorteo));
            btnRegistrar = new Button();
            lblNombreDelSorteo = new Label();
            lblFechaSorteo = new Label();
            lblCantidaDeParticipantes = new Label();
            txtNombreSorteo = new TextBox();
            dtpFecha = new DateTimePicker();
            nudCantParti = new NumericUpDown();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantParti).BeginInit();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.WhiteSmoke;
            btnRegistrar.Enabled = false;
            btnRegistrar.Location = new Point(274, 298);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(111, 44);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lblNombreDelSorteo
            // 
            lblNombreDelSorteo.AutoSize = true;
            lblNombreDelSorteo.BackColor = Color.Transparent;
            lblNombreDelSorteo.ForeColor = SystemColors.ActiveCaptionText;
            lblNombreDelSorteo.Location = new Point(39, 39);
            lblNombreDelSorteo.Name = "lblNombreDelSorteo";
            lblNombreDelSorteo.Size = new Size(135, 20);
            lblNombreDelSorteo.TabIndex = 1;
            lblNombreDelSorteo.Text = "Nombre del sorteo";
            // 
            // lblFechaSorteo
            // 
            lblFechaSorteo.AutoSize = true;
            lblFechaSorteo.ForeColor = Color.Black;
            lblFechaSorteo.Location = new Point(39, 132);
            lblFechaSorteo.Name = "lblFechaSorteo";
            lblFechaSorteo.Size = new Size(118, 20);
            lblFechaSorteo.TabIndex = 2;
            lblFechaSorteo.Text = "Fecha del sorteo";
            // 
            // lblCantidaDeParticipantes
            // 
            lblCantidaDeParticipantes.AutoSize = true;
            lblCantidaDeParticipantes.ForeColor = Color.Black;
            lblCantidaDeParticipantes.Location = new Point(39, 229);
            lblCantidaDeParticipantes.Name = "lblCantidaDeParticipantes";
            lblCantidaDeParticipantes.Size = new Size(180, 20);
            lblCantidaDeParticipantes.TabIndex = 3;
            lblCantidaDeParticipantes.Text = "Cantidad de participantes";
            // 
            // txtNombreSorteo
            // 
            txtNombreSorteo.Location = new Point(240, 39);
            txtNombreSorteo.Margin = new Padding(3, 4, 3, 4);
            txtNombreSorteo.Name = "txtNombreSorteo";
            txtNombreSorteo.Size = new Size(215, 27);
            txtNombreSorteo.TabIndex = 4;
            txtNombreSorteo.TextChanged += txtNombreSorteo_TextChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Enabled = false;
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(240, 132);
            dtpFecha.Margin = new Padding(3, 4, 3, 4);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(100, 27);
            dtpFecha.TabIndex = 7;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // nudCantParti
            // 
            nudCantParti.Enabled = false;
            nudCantParti.Location = new Point(240, 227);
            nudCantParti.Name = "nudCantParti";
            nudCantParti.Size = new Size(71, 27);
            nudCantParti.TabIndex = 8;
            nudCantParti.ValueChanged += nudCantParti_ValueChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(108, 298);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(111, 44);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // frmAppSorteo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(464, 378);
            Controls.Add(btnCancelar);
            Controls.Add(nudCantParti);
            Controls.Add(dtpFecha);
            Controls.Add(txtNombreSorteo);
            Controls.Add(lblCantidaDeParticipantes);
            Controls.Add(lblFechaSorteo);
            Controls.Add(lblNombreDelSorteo);
            Controls.Add(btnRegistrar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmAppSorteo";
            Text = "AppSorteo";
            ((System.ComponentModel.ISupportInitialize)nudCantParti).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Label lblNombreDelSorteo;
        private Label lblFechaSorteo;
        private Label lblCantidaDeParticipantes;
        private TextBox txtNombreSorteo;
        private DateTimePicker dtpFecha;
        private NumericUpDown nudCantParti;
        private Button btnCancelar;
    }
}
