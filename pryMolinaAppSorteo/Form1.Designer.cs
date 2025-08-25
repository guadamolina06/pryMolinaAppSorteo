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
            btnRegistrar = new Button();
            lblNombreDelSorteo = new Label();
            lblFechaSorteo = new Label();
            lblCantidaDeParticipantes = new Label();
            txtNombreSorteo = new TextBox();
            txtCantParticipantes = new TextBox();
            dtpFecha = new DateTimePicker();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(128, 128, 255);
            btnRegistrar.Location = new Point(202, 218);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(215, 56);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // lblNombreDelSorteo
            // 
            lblNombreDelSorteo.AutoSize = true;
            lblNombreDelSorteo.ForeColor = SystemColors.ControlLightLight;
            lblNombreDelSorteo.Location = new Point(34, 29);
            lblNombreDelSorteo.Name = "lblNombreDelSorteo";
            lblNombreDelSorteo.Size = new Size(106, 15);
            lblNombreDelSorteo.TabIndex = 1;
            lblNombreDelSorteo.Text = "Nombre del sorteo";
            // 
            // lblFechaSorteo
            // 
            lblFechaSorteo.AutoSize = true;
            lblFechaSorteo.ForeColor = Color.White;
            lblFechaSorteo.Location = new Point(34, 99);
            lblFechaSorteo.Name = "lblFechaSorteo";
            lblFechaSorteo.Size = new Size(93, 15);
            lblFechaSorteo.TabIndex = 2;
            lblFechaSorteo.Text = "Fecha del sorteo";
            lblFechaSorteo.Click += label1_Click;
            // 
            // lblCantidaDeParticipantes
            // 
            lblCantidaDeParticipantes.AutoSize = true;
            lblCantidaDeParticipantes.ForeColor = Color.White;
            lblCantidaDeParticipantes.Location = new Point(34, 172);
            lblCantidaDeParticipantes.Name = "lblCantidaDeParticipantes";
            lblCantidaDeParticipantes.Size = new Size(142, 15);
            lblCantidaDeParticipantes.TabIndex = 3;
            lblCantidaDeParticipantes.Text = "Cantidad de participantes";
            // 
            // txtNombreSorteo
            // 
            txtNombreSorteo.Location = new Point(202, 29);
            txtNombreSorteo.Name = "txtNombreSorteo";
            txtNombreSorteo.Size = new Size(215, 23);
            txtNombreSorteo.TabIndex = 4;
            // 
            // txtCantParticipantes
            // 
            txtCantParticipantes.Location = new Point(202, 164);
            txtCantParticipantes.Name = "txtCantParticipantes";
            txtCantParticipantes.Size = new Size(72, 23);
            txtCantParticipantes.TabIndex = 6;
            txtCantParticipantes.TextChanged += txtCantParticipantes_TextChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(198, 99);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(219, 23);
            dtpFecha.TabIndex = 7;
            // 
            // frmAppSorteo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(465, 320);
            Controls.Add(dtpFecha);
            Controls.Add(txtCantParticipantes);
            Controls.Add(txtNombreSorteo);
            Controls.Add(lblCantidaDeParticipantes);
            Controls.Add(lblFechaSorteo);
            Controls.Add(lblNombreDelSorteo);
            Controls.Add(btnRegistrar);
            Name = "frmAppSorteo";
            Text = "AppSorteo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Label lblNombreDelSorteo;
        private Label lblFechaSorteo;
        private Label lblCantidaDeParticipantes;
        private TextBox txtNombreSorteo;
        private TextBox txtCantParticipantes;
        private DateTimePicker dtpFecha;
    }
}
