namespace Ahorcado_PaulaCanela
{
    partial class FormAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdmin));
            this.cmbAdminCategorias = new System.Windows.Forms.ComboBox();
            this.txtNuevaCategoria = new System.Windows.Forms.TextBox();
            this.btnAddCategoria = new System.Windows.Forms.Button();
            this.lstPalabras = new System.Windows.Forms.ListBox();
            this.btnDelCategoria = new System.Windows.Forms.Button();
            this.txtNuevaPalabra = new System.Windows.Forms.TextBox();
            this.txtNuevaPista = new System.Windows.Forms.TextBox();
            this.btnAddPalabra = new System.Windows.Forms.Button();
            this.btnDelPalabra = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBuscarJugador = new System.Windows.Forms.TextBox();
            this.txtEditarPuntos = new System.Windows.Forms.TextBox();
            this.btnGuardarPuntos = new System.Windows.Forms.Button();
            this.btnEliminarJugador = new System.Windows.Forms.Button();
            this.dgvJugadores = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJugadores)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbAdminCategorias
            // 
            this.cmbAdminCategorias.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdminCategorias.FormattingEnabled = true;
            this.cmbAdminCategorias.Location = new System.Drawing.Point(40, 512);
            this.cmbAdminCategorias.Name = "cmbAdminCategorias";
            this.cmbAdminCategorias.Size = new System.Drawing.Size(128, 24);
            this.cmbAdminCategorias.TabIndex = 0;
            this.cmbAdminCategorias.SelectedIndexChanged += new System.EventHandler(this.cmbAdminCategorias_SelectedIndexChanged);
            // 
            // txtNuevaCategoria
            // 
            this.txtNuevaCategoria.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevaCategoria.Location = new System.Drawing.Point(32, 120);
            this.txtNuevaCategoria.Name = "txtNuevaCategoria";
            this.txtNuevaCategoria.Size = new System.Drawing.Size(264, 25);
            this.txtNuevaCategoria.TabIndex = 1;
            // 
            // btnAddCategoria
            // 
            this.btnAddCategoria.BackColor = System.Drawing.Color.OldLace;
            this.btnAddCategoria.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCategoria.Location = new System.Drawing.Point(32, 168);
            this.btnAddCategoria.Name = "btnAddCategoria";
            this.btnAddCategoria.Size = new System.Drawing.Size(120, 32);
            this.btnAddCategoria.TabIndex = 2;
            this.btnAddCategoria.Text = "Añadir Categoría";
            this.btnAddCategoria.UseVisualStyleBackColor = false;
            this.btnAddCategoria.Click += new System.EventHandler(this.btnAddCategoria_Click);
            // 
            // lstPalabras
            // 
            this.lstPalabras.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lstPalabras.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstPalabras.FormattingEnabled = true;
            this.lstPalabras.ItemHeight = 18;
            this.lstPalabras.Location = new System.Drawing.Point(200, 512);
            this.lstPalabras.Name = "lstPalabras";
            this.lstPalabras.Size = new System.Drawing.Size(688, 112);
            this.lstPalabras.TabIndex = 3;
            // 
            // btnDelCategoria
            // 
            this.btnDelCategoria.BackColor = System.Drawing.Color.OldLace;
            this.btnDelCategoria.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDelCategoria.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelCategoria.Location = new System.Drawing.Point(176, 168);
            this.btnDelCategoria.Name = "btnDelCategoria";
            this.btnDelCategoria.Size = new System.Drawing.Size(120, 32);
            this.btnDelCategoria.TabIndex = 4;
            this.btnDelCategoria.Text = "Borrar Categoría";
            this.btnDelCategoria.UseVisualStyleBackColor = false;
            this.btnDelCategoria.Click += new System.EventHandler(this.btnDelCategoria_Click);
            // 
            // txtNuevaPalabra
            // 
            this.txtNuevaPalabra.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevaPalabra.Location = new System.Drawing.Point(32, 272);
            this.txtNuevaPalabra.Name = "txtNuevaPalabra";
            this.txtNuevaPalabra.Size = new System.Drawing.Size(120, 25);
            this.txtNuevaPalabra.TabIndex = 5;
            this.txtNuevaPalabra.Text = "Nueva Palabra";
            // 
            // txtNuevaPista
            // 
            this.txtNuevaPista.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevaPista.Location = new System.Drawing.Point(176, 272);
            this.txtNuevaPista.Name = "txtNuevaPista";
            this.txtNuevaPista.Size = new System.Drawing.Size(128, 25);
            this.txtNuevaPista.TabIndex = 6;
            this.txtNuevaPista.Text = "Nueva Pista:";
            // 
            // btnAddPalabra
            // 
            this.btnAddPalabra.BackColor = System.Drawing.Color.OldLace;
            this.btnAddPalabra.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPalabra.Location = new System.Drawing.Point(32, 328);
            this.btnAddPalabra.Name = "btnAddPalabra";
            this.btnAddPalabra.Size = new System.Drawing.Size(120, 32);
            this.btnAddPalabra.TabIndex = 7;
            this.btnAddPalabra.Text = "Añadir Palabra";
            this.btnAddPalabra.UseVisualStyleBackColor = false;
            this.btnAddPalabra.Click += new System.EventHandler(this.btnAddPalabra_Click);
            // 
            // btnDelPalabra
            // 
            this.btnDelPalabra.BackColor = System.Drawing.Color.OldLace;
            this.btnDelPalabra.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDelPalabra.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelPalabra.Location = new System.Drawing.Point(176, 328);
            this.btnDelPalabra.Name = "btnDelPalabra";
            this.btnDelPalabra.Size = new System.Drawing.Size(128, 32);
            this.btnDelPalabra.TabIndex = 8;
            this.btnDelPalabra.Text = "Borrar Palabra";
            this.btnDelPalabra.UseVisualStyleBackColor = false;
            this.btnDelPalabra.Click += new System.EventHandler(this.btnDelPalabra_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(32, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 18);
            this.label1.TabIndex = 9;
            this.label1.Text = "Categoría:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(32, 240);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 18);
            this.label2.TabIndex = 10;
            this.label2.Text = "Palabra y Pista:";
            // 
            // txtBuscarJugador
            // 
            this.txtBuscarJugador.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarJugador.Location = new System.Drawing.Point(448, 48);
            this.txtBuscarJugador.Name = "txtBuscarJugador";
            this.txtBuscarJugador.Size = new System.Drawing.Size(192, 25);
            this.txtBuscarJugador.TabIndex = 11;
            this.txtBuscarJugador.Text = "Buscar jugador...";
            this.txtBuscarJugador.TextChanged += new System.EventHandler(this.txtBuscarJugador_TextChanged);
            // 
            // txtEditarPuntos
            // 
            this.txtEditarPuntos.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditarPuntos.Location = new System.Drawing.Point(408, 424);
            this.txtEditarPuntos.Name = "txtEditarPuntos";
            this.txtEditarPuntos.Size = new System.Drawing.Size(168, 25);
            this.txtEditarPuntos.TabIndex = 12;
            this.txtEditarPuntos.Text = "Editar Puntos";
            this.txtEditarPuntos.TextChanged += new System.EventHandler(this.txtEditarPuntos_TextChanged);
            // 
            // btnGuardarPuntos
            // 
            this.btnGuardarPuntos.BackColor = System.Drawing.Color.OldLace;
            this.btnGuardarPuntos.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnGuardarPuntos.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarPuntos.Location = new System.Drawing.Point(616, 424);
            this.btnGuardarPuntos.Name = "btnGuardarPuntos";
            this.btnGuardarPuntos.Size = new System.Drawing.Size(128, 33);
            this.btnGuardarPuntos.TabIndex = 13;
            this.btnGuardarPuntos.Text = "Actualizar Puntos";
            this.btnGuardarPuntos.UseVisualStyleBackColor = false;
            this.btnGuardarPuntos.Click += new System.EventHandler(this.btnGuardarPuntos_Click);
            // 
            // btnEliminarJugador
            // 
            this.btnEliminarJugador.BackColor = System.Drawing.Color.OldLace;
            this.btnEliminarJugador.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnEliminarJugador.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarJugador.Location = new System.Drawing.Point(760, 424);
            this.btnEliminarJugador.Name = "btnEliminarJugador";
            this.btnEliminarJugador.Size = new System.Drawing.Size(128, 33);
            this.btnEliminarJugador.TabIndex = 14;
            this.btnEliminarJugador.Text = "Eliminar Jugador";
            this.btnEliminarJugador.UseVisualStyleBackColor = false;
            this.btnEliminarJugador.Click += new System.EventHandler(this.btnEliminarJugador_Click);
            // 
            // dgvJugadores
            // 
            this.dgvJugadores.AllowUserToAddRows = false;
            this.dgvJugadores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvJugadores.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvJugadores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJugadores.Location = new System.Drawing.Point(408, 88);
            this.dgvJugadores.Name = "dgvJugadores";
            this.dgvJugadores.ReadOnly = true;
            this.dgvJugadores.RowHeadersWidth = 51;
            this.dgvJugadores.RowTemplate.Height = 24;
            this.dgvJugadores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJugadores.Size = new System.Drawing.Size(480, 304);
            this.dgvJugadores.TabIndex = 15;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(408, 48);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(41, 33);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(941, 660);
            this.Controls.Add(this.dgvJugadores);
            this.Controls.Add(this.btnEliminarJugador);
            this.Controls.Add(this.btnGuardarPuntos);
            this.Controls.Add(this.txtEditarPuntos);
            this.Controls.Add(this.txtBuscarJugador);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDelPalabra);
            this.Controls.Add(this.btnAddPalabra);
            this.Controls.Add(this.txtNuevaPista);
            this.Controls.Add(this.txtNuevaPalabra);
            this.Controls.Add(this.btnDelCategoria);
            this.Controls.Add(this.lstPalabras);
            this.Controls.Add(this.btnAddCategoria);
            this.Controls.Add(this.txtNuevaCategoria);
            this.Controls.Add(this.cmbAdminCategorias);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Name = "FormAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormAdmin";
            ((System.ComponentModel.ISupportInitialize)(this.dgvJugadores)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbAdminCategorias;
        private System.Windows.Forms.TextBox txtNuevaCategoria;
        private System.Windows.Forms.Button btnAddCategoria;
        private System.Windows.Forms.ListBox lstPalabras;
        private System.Windows.Forms.Button btnDelCategoria;
        private System.Windows.Forms.TextBox txtNuevaPalabra;
        private System.Windows.Forms.TextBox txtNuevaPista;
        private System.Windows.Forms.Button btnAddPalabra;
        private System.Windows.Forms.Button btnDelPalabra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBuscarJugador;
        private System.Windows.Forms.TextBox txtEditarPuntos;
        private System.Windows.Forms.Button btnGuardarPuntos;
        private System.Windows.Forms.Button btnEliminarJugador;
        private System.Windows.Forms.DataGridView dgvJugadores;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}