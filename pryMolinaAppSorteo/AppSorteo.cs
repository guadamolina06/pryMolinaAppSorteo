namespace pryMolinaAppSorteo
{
    public partial class frmAppSorteo : Form
    {
        public frmAppSorteo()
        {
            InitializeComponent();
        }

        string[] DatosSorteo = new string[3];
        int i = 0;


        private void txtNombreSorteo_TextChanged(object sender, EventArgs e)
        {
            if (txtNombreSorteo.Text != "")
            {
                dtpFecha.Enabled = true;
            }
            else
            {
                dtpFecha.Enabled = false;
            }
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            if (dtpFecha.Value > DateTime.Now)
            {
                nudCantParti.Enabled = true;
            }
            else
            {
                nudCantParti.Enabled = false;
            }
        }

        private void nudCantParti_ValueChanged(object sender, EventArgs e)
        {
            if (nudCantParti.Value > 1)
            {
                btnRegistrar.Enabled = true;
            }
            else
            {
                btnRegistrar.Enabled = false;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Creacion del archivo de texto
            StreamWriter objGrabar = new StreamWriter("./Sorteos.txt", true);
            objGrabar.WriteLine("Nombre del sorteo: " + txtNombreSorteo.Text + " - Fecha del sorteo: " + dtpFecha.Text + " - Cantidad de participantes: " + nudCantParti.Value);
            objGrabar.Close();




            // Registro de datos del sorteo

            if (i < 3)
            {
                DatosSorteo[i] = "Nombre del sorteo: " + txtNombreSorteo.Text + " - Fecha del sorteo: " + dtpFecha.Text + " - Cantidad de participantes: " + nudCantParti.Value;
                i++;
                MessageBox.Show("Sorteo registrado con exito");
                txtNombreSorteo.Clear();
                dtpFecha.Value = DateTime.Now;
                nudCantParti.Value = 1;
                txtNombreSorteo.Focus();
            }
            else
            {
                MessageBox.Show("No se pueden registrar mas sorteos");
                btnRegistrar.Enabled = false;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
           // se cierra el formulario
            Close();
        }
    }
}
