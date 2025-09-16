namespace pryPerezAgendaContactoGUI
{
    partial class Form1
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
            lblNombre = new Label();
            lblNumero = new Label();
            msbNumero = new MaskedTextBox();
            txtNombre = new TextBox();
            btnCancelar = new Button();
            btnAgendar = new Button();
            lstResultados = new ListBox();
            btnContactos = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(229, 54);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(229, 112);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(51, 15);
            lblNumero.TabIndex = 1;
            lblNumero.Text = "Numero";
            // 
            // msbNumero
            // 
            msbNumero.Location = new Point(350, 109);
            msbNumero.Name = "msbNumero";
            msbNumero.Size = new Size(100, 23);
            msbNumero.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(350, 51);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 3;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(229, 185);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnAgendar
            // 
            btnAgendar.Location = new Point(375, 185);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(75, 23);
            btnAgendar.TabIndex = 5;
            btnAgendar.Text = "Agendar";
            btnAgendar.UseVisualStyleBackColor = true;
            // 
            // lstResultados
            // 
            lstResultados.FormattingEnabled = true;
            lstResultados.ItemHeight = 15;
            lstResultados.Location = new Point(229, 228);
            lstResultados.Name = "lstResultados";
            lstResultados.Size = new Size(221, 94);
            lstResultados.TabIndex = 6;
            // 
            // btnContactos
            // 
            btnContactos.Location = new Point(285, 340);
            btnContactos.Name = "btnContactos";
            btnContactos.Size = new Size(114, 41);
            btnContactos.TabIndex = 7;
            btnContactos.Text = "Ver Contactos";
            btnContactos.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnContactos);
            Controls.Add(lstResultados);
            Controls.Add(btnAgendar);
            Controls.Add(btnCancelar);
            Controls.Add(txtNombre);
            Controls.Add(msbNumero);
            Controls.Add(lblNumero);
            Controls.Add(lblNombre);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblNumero;
        private MaskedTextBox msbNumero;
        private TextBox txtNombre;
        private Button btnCancelar;
        private Button btnAgendar;
        private ListBox lstResultados;
        private Button btnContactos;
    }
}
