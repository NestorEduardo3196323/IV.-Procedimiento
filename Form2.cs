using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GestionParticipantes_3196323
{
    public partial class Form2 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;

        public Form2()
        {
            InitializeComponent();

            conexion cn = new conexion();
            cn.conec();
            sCn  = cn.cadena;
            conn = new SqlConnection(sCn);
            conn.Open();
        }

        // ── BOTÓN INSERTAR ───────────────────────────
        private void insertar2_Click(object sender, EventArgs e)
        {
            try
            {
                string inserparticipante;
                inserparticipante  = "INSERT INTO Participantes(Codigo,Nombres,Apellidos,Edad)";
                inserparticipante += " VALUES(@carnet,@nombre,@apellido,@edad)";

                insert1 = new SqlCommand(inserparticipante, conn);
                insert1.Parameters.Add(new SqlParameter("@carnet",   SqlDbType.VarChar));
                insert1.Parameters["@carnet"].Value   = textcod2.Text;
                insert1.Parameters.Add(new SqlParameter("@nombre",   SqlDbType.VarChar));
                insert1.Parameters["@nombre"].Value   = textnom2.Text;
                insert1.Parameters.Add(new SqlParameter("@apellido", SqlDbType.VarChar));
                insert1.Parameters["@apellido"].Value = textapel2.Text;
                insert1.Parameters.Add(new SqlParameter("@edad",     SqlDbType.Int));
                insert1.Parameters["@edad"].Value     = int.Parse(textedad2.Text);

                insert1.ExecuteNonQuery();

                textcod2.Text  = "";
                textnom2.Text  = "";
                textapel2.Text = "";
                textedad2.Text = "";

                MessageBox.Show("Registro agregado");
                conn.Close();
            }
            catch
            {
                MessageBox.Show("Error");
            }
        }

        // ── BOTÓN BUSCAR → abre Form1 ────────────────
        private void buscar2_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}
