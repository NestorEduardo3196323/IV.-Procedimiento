namespace GestionParticipantes_3196323
{
    partial class Form1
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
            this.textcod1    = new System.Windows.Forms.TextBox();
            this.textnom1    = new System.Windows.Forms.TextBox();
            this.textapel1   = new System.Windows.Forms.TextBox();
            this.textedad1   = new System.Windows.Forms.TextBox();
            this.buscar1     = new System.Windows.Forms.Button();
            this.modificar1  = new System.Windows.Forms.Button();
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

            // textcod1
            this.textcod1.Location = new System.Drawing.Point(110, 29);
            this.textcod1.Name     = "textcod1";
            this.textcod1.Size     = new System.Drawing.Size(150, 22);

            // textnom1
            this.textnom1.Location = new System.Drawing.Point(110, 64);
            this.textnom1.Name     = "textnom1";
            this.textnom1.Size     = new System.Drawing.Size(150, 22);

            // textapel1
            this.textapel1.Location = new System.Drawing.Point(110, 99);
            this.textapel1.Name     = "textapel1";
            this.textapel1.Size     = new System.Drawing.Size(150, 22);

            // textedad1
            this.textedad1.Location = new System.Drawing.Point(110, 134);
            this.textedad1.Name     = "textedad1";
            this.textedad1.Size     = new System.Drawing.Size(150, 22);

            // buscar1
            this.buscar1.Location = new System.Drawing.Point(270, 27);
            this.buscar1.Name     = "buscar1";
            this.buscar1.Size     = new System.Drawing.Size(75, 26);
            this.buscar1.Text     = "Buscar";
            this.buscar1.Click   += new System.EventHandler(this.buscar1_Click);

            // modificar1
            this.modificar1.Location = new System.Drawing.Point(30, 195);
            this.modificar1.Name     = "modificar1";
            this.modificar1.Size     = new System.Drawing.Size(80, 26);
            this.modificar1.Text     = "Modificar";
            this.modificar1.Click   += new System.EventHandler(this.modificar1_Click);

            // Form1
            this.ClientSize        = new System.Drawing.Size(380, 260);
            this.FormBorderStyle   = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox       = false;
            this.Name              = "Form1";
            this.StartPosition     = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text              = "Form1";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCodigo, this.lblNombre, this.lblApellido, this.lblEdad,
                this.textcod1, this.textnom1, this.textapel1, this.textedad1,
                this.buscar1, this.modificar1
            });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label   lblCodigo;
        private System.Windows.Forms.Label   lblNombre;
        private System.Windows.Forms.Label   lblApellido;
        private System.Windows.Forms.Label   lblEdad;
        private System.Windows.Forms.TextBox textcod1;
        private System.Windows.Forms.TextBox textnom1;
        private System.Windows.Forms.TextBox textapel1;
        private System.Windows.Forms.TextBox textedad1;
        private System.Windows.Forms.Button  buscar1;
        private System.Windows.Forms.Button  modificar1;
    }
}
