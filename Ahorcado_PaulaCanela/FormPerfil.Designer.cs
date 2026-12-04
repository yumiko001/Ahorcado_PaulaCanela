namespace Ahorcado_PaulaCanela
{
    partial class FormPerfil
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPerfil));
            this.lblNombrePerfil = new System.Windows.Forms.Label();
            this.txtNuevaPass = new System.Windows.Forms.TextBox();
            this.btnCambiarPass = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvPartidasJugador = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartidasJugador)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNombrePerfil
            // 
            this.lblNombrePerfil.AutoSize = true;
            this.lblNombrePerfil.BackColor = System.Drawing.Color.Transparent;
            this.lblNombrePerfil.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombrePerfil.ForeColor = System.Drawing.Color.White;
            this.lblNombrePerfil.Location = new System.Drawing.Point(32, 24);
            this.lblNombrePerfil.Name = "lblNombrePerfil";
            this.lblNombrePerfil.Size = new System.Drawing.Size(140, 27);
            this.lblNombrePerfil.TabIndex = 12;
            this.lblNombrePerfil.Text = "Nombre Perfil";
            // 
            // txtNuevaPass
            // 
            this.txtNuevaPass.BackColor = System.Drawing.Color.Azure;
            this.txtNuevaPass.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevaPass.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txtNuevaPass.Location = new System.Drawing.Point(608, 200);
            this.txtNuevaPass.Name = "txtNuevaPass";
            this.txtNuevaPass.PasswordChar = '*';
            this.txtNuevaPass.Size = new System.Drawing.Size(164, 28);
            this.txtNuevaPass.TabIndex = 11;
            this.txtNuevaPass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCambiarPass
            // 
            this.btnCambiarPass.BackColor = System.Drawing.Color.OldLace;
            this.btnCambiarPass.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiarPass.Location = new System.Drawing.Point(616, 256);
            this.btnCambiarPass.Name = "btnCambiarPass";
            this.btnCambiarPass.Size = new System.Drawing.Size(152, 32);
            this.btnCambiarPass.TabIndex = 10;
            this.btnCambiarPass.Text = "Cambiar Contraseña";
            this.btnCambiarPass.UseVisualStyleBackColor = false;
            this.btnCambiarPass.Click += new System.EventHandler(this.btnCambiarPass_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(600, 144);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 27);
            this.label1.TabIndex = 13;
            this.label1.Text = "Nueva Contraseña";
            // 
            // dgvPartidasJugador
            // 
            this.dgvPartidasJugador.AllowUserToAddRows = false;
            this.dgvPartidasJugador.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPartidasJugador.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvPartidasJugador.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPartidasJugador.Location = new System.Drawing.Point(32, 88);
            this.dgvPartidasJugador.Name = "dgvPartidasJugador";
            this.dgvPartidasJugador.ReadOnly = true;
            this.dgvPartidasJugador.RowHeadersWidth = 51;
            this.dgvPartidasJugador.RowTemplate.Height = 24;
            this.dgvPartidasJugador.Size = new System.Drawing.Size(520, 272);
            this.dgvPartidasJugador.TabIndex = 14;
            // 
            // FormPerfil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(816, 401);
            this.Controls.Add(this.dgvPartidasJugador);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblNombrePerfil);
            this.Controls.Add(this.txtNuevaPass);
            this.Controls.Add(this.btnCambiarPass);
            this.DoubleBuffered = true;
            this.Name = "FormPerfil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormPerfil";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartidasJugador)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNombrePerfil;
        private System.Windows.Forms.TextBox txtNuevaPass;
        private System.Windows.Forms.Button btnCambiarPass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvPartidasJugador;
    }
}