namespace GestionParticipantes_3196323
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCodigo   = new System.Windows.Forms.Label();
            this.lblNombre   = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblEdad     = new System.Windows.Forms.Label();
            this.textcod2    = new System.Windows.Forms.TextBox();
            this.textnom2    = new System.Windows.Forms.TextBox();
            this.textapel2   = new System.Windows.Forms.TextBox();
            this.textedad2   = new System.Windows.Forms.TextBox();
            this.insertar2   = new System.Windows.Forms.Button();
            this.buscar2     = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblCodigo
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(30, 32);
            this.lblCodigo.Name     = "lblCodigo";
            this.lblCodigo.Text     = "Codigo:";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(30, 67);
            this.lblNombre.Name     = "lblNombre";
            this.lblNombre.Text     = "Nombre:";

            // lblApellido
            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new System.Drawing.Point(30, 102);
            this.lblApellido.Name     = "lblApellido";
            this.lblApellido.Text     = "Apellido:";

            // lblEdad
            this.lblEdad.AutoSize = true;
            this.lblEdad.Location = new System.Drawing.Point(30, 137);
            this.lblEdad.Name     = "lblEdad";
            this.lblEdad.Text     = "Edad:";

            // textcod2
            this.textcod2.Location = new System.Drawing.Point(110, 29);
            this.textcod2.Name     = "textcod2";
            this.textcod2.Size     = new System.Drawing.Size(150, 22);

            // textnom2
            this.textnom2.Location = new System.Drawing.Point(110, 64);
            this.textnom2.Name     = "textnom2";
            this.textnom2.Size     = new System.Drawing.Size(150, 22);

            // textapel2
            this.textapel2.Location = new System.Drawing.Point(110, 99);
            this.textapel2.Name     = "textapel2";
            this.textapel2.Size     = new System.Drawing.Size(150, 22);

            // textedad2
            this.textedad2.Location = new System.Drawing.Point(110, 134);
            this.textedad2.Name     = "textedad2";
            this.textedad2.Size     = new System.Drawing.Size(150, 22);

            // insertar2
            this.insertar2.Location = new System.Drawing.Point(60, 195);
            this.insertar2.Name     = "insertar2";
            this.insertar2.Size     = new System.Drawing.Size(80, 26);
            this.insertar2.Text     = "Insertar";
            this.insertar2.Click   += new System.EventHandler(this.insertar2_Click);

            // buscar2
            this.buscar2.Location = new System.Drawing.Point(160, 195);
            this.buscar2.Name     = "buscar2";
            this.buscar2.Size     = new System.Drawing.Size(80, 26);
            this.buscar2.Text     = "Buscar";
            this.buscar2.Click   += new System.EventHandler(this.buscar2_Click);

            // Form2
            this.ClientSize      = new System.Drawing.Size(380, 260);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "Form2";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Form2";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCodigo, this.lblNombre, this.lblApellido, this.lblEdad,
                this.textcod2, this.textnom2, this.textapel2, this.textedad2,
                this.insertar2, this.buscar2
            });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label   lblCodigo;
        private System.Windows.Forms.Label   lblNombre;
        private System.Windows.Forms.Label   lblApellido;
        private System.Windows.Forms.Label   lblEdad;
        private System.Windows.Forms.TextBox textcod2;
        private System.Windows.Forms.TextBox textnom2;
        private System.Windows.Forms.TextBox textapel2;
        private System.Windows.Forms.TextBox textedad2;
        private System.Windows.Forms.Button  insertar2;
        private System.Windows.Forms.Button  buscar2;
    }
}
