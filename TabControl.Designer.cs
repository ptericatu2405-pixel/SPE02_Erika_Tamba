namespace DemoTabControl
{
    partial class TabControl
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabAsistente = new System.Windows.Forms.TabControl();
            this.tpDatos = new System.Windows.Forms.TabPage();
            this.btnSiguiente1 = new System.Windows.Forms.Button();
            this.chkBeca = new System.Windows.Forms.CheckBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.tpCurso = new System.Windows.Forms.TabPage();
            this.btnSiguiente2 = new System.Windows.Forms.Button();
            this.btnAnterior2 = new System.Windows.Forms.Button();
            this.cmbMateria = new System.Windows.Forms.ComboBox();
            this.lblMateria = new System.Windows.Forms.Label();
            this.tpResumen = new System.Windows.Forms.TabPage();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnAnterior3 = new System.Windows.Forms.Button();
            this.lblResumen = new System.Windows.Forms.Label();
            this.tabAsistente.SuspendLayout();
            this.tpDatos.SuspendLayout();
            this.tpCurso.SuspendLayout();
            this.tpResumen.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabAsistente
            // 
            this.tabAsistente.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabAsistente.Controls.Add(this.tpDatos);
            this.tabAsistente.Controls.Add(this.tpCurso);
            this.tabAsistente.Controls.Add(this.tpResumen);
            this.tabAsistente.Location = new System.Drawing.Point(16, 15);
            this.tabAsistente.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabAsistente.Name = "tabAsistente";
            this.tabAsistente.SelectedIndex = 0;
            this.tabAsistente.Size = new System.Drawing.Size(661, 414);
            this.tabAsistente.TabIndex = 0;
            this.tabAsistente.SelectedIndexChanged += new System.EventHandler(this.tabAsistente_SelectedIndexChanged);
            this.tabAsistente.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabAsistente_Selecting);
            // 
            // tpDatos
            // 
            this.tpDatos.Controls.Add(this.btnSiguiente1);
            this.tpDatos.Controls.Add(this.chkBeca);
            this.tpDatos.Controls.Add(this.txtCorreo);
            this.tpDatos.Controls.Add(this.lblCorreo);
            this.tpDatos.Controls.Add(this.txtNombre);
            this.tpDatos.Controls.Add(this.lblNombre);
            this.tpDatos.Location = new System.Drawing.Point(4, 25);
            this.tpDatos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpDatos.Name = "tpDatos";
            this.tpDatos.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpDatos.Size = new System.Drawing.Size(653, 385);
            this.tpDatos.TabIndex = 0;
            this.tpDatos.Text = "1. Datos Personales";
            this.tpDatos.UseVisualStyleBackColor = true;
            // 
            // btnSiguiente1
            // 
            this.btnSiguiente1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiguiente1.Location = new System.Drawing.Point(480, 313);
            this.btnSiguiente1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSiguiente1.Name = "btnSiguiente1";
            this.btnSiguiente1.Size = new System.Drawing.Size(133, 39);
            this.btnSiguiente1.TabIndex = 5;
            this.btnSiguiente1.Text = "Siguiente";
            this.btnSiguiente1.UseVisualStyleBackColor = true;
            this.btnSiguiente1.Click += new System.EventHandler(this.btnSiguiente1_Click);
            // 
            // chkBeca
            // 
            this.chkBeca.AutoSize = true;
            this.chkBeca.Location = new System.Drawing.Point(35, 192);
            this.chkBeca.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkBeca.Name = "chkBeca";
            this.chkBeca.Size = new System.Drawing.Size(182, 20);
            this.chkBeca.TabIndex = 4;
            this.chkBeca.Text = "Solicitar beca académica";
            this.chkBeca.UseVisualStyleBackColor = true;
            this.chkBeca.CheckedChanged += new System.EventHandler(this.chkBeca_CheckedChanged);
            // 
            // txtCorreo
            // 
            this.txtCorreo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCorreo.Location = new System.Drawing.Point(32, 133);
            this.txtCorreo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(580, 22);
            this.txtCorreo.TabIndex = 3;
            // 
            // lblCorreo
            // 
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.Location = new System.Drawing.Point(32, 106);
            this.lblCorreo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(120, 16);
            this.lblCorreo.TabIndex = 2;
            this.lblCorreo.Text = "Correo electrónico:";
            // 
            // txtNombre
            // 
            this.txtNombre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombre.Location = new System.Drawing.Point(32, 57);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(580, 22);
            this.txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(32, 30);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(118, 16);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre completo:";
            // 
            // tpCurso
            // 
            this.tpCurso.Controls.Add(this.btnSiguiente2);
            this.tpCurso.Controls.Add(this.btnAnterior2);
            this.tpCurso.Controls.Add(this.cmbMateria);
            this.tpCurso.Controls.Add(this.lblMateria);
            this.tpCurso.Location = new System.Drawing.Point(4, 25);
            this.tpCurso.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpCurso.Name = "tpCurso";
            this.tpCurso.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpCurso.Size = new System.Drawing.Size(653, 385);
            this.tpCurso.TabIndex = 1;
            this.tpCurso.Text = "2. Selección de Materia";
            this.tpCurso.UseVisualStyleBackColor = true;
            // 
            // btnSiguiente2
            // 
            this.btnSiguiente2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiguiente2.Location = new System.Drawing.Point(195, 313);
            this.btnSiguiente2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSiguiente2.Name = "btnSiguiente2";
            this.btnSiguiente2.Size = new System.Drawing.Size(133, 39);
            this.btnSiguiente2.TabIndex = 3;
            this.btnSiguiente2.Text = "Siguiente";
            this.btnSiguiente2.UseVisualStyleBackColor = true;
            this.btnSiguiente2.Click += new System.EventHandler(this.btnSiguiente2_Click);
            // 
            // btnAnterior2
            // 
            this.btnAnterior2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAnterior2.Location = new System.Drawing.Point(32, 313);
            this.btnAnterior2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAnterior2.Name = "btnAnterior2";
            this.btnAnterior2.Size = new System.Drawing.Size(133, 39);
            this.btnAnterior2.TabIndex = 2;
            this.btnAnterior2.Text = "Anterior";
            this.btnAnterior2.UseVisualStyleBackColor = true;
            this.btnAnterior2.Click += new System.EventHandler(this.btnAnterior2_Click);
            // 
            // cmbMateria
            // 
            this.cmbMateria.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbMateria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMateria.FormattingEnabled = true;
            this.cmbMateria.Location = new System.Drawing.Point(32, 59);
            this.cmbMateria.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbMateria.Name = "cmbMateria";
            this.cmbMateria.Size = new System.Drawing.Size(580, 24);
            this.cmbMateria.TabIndex = 1;
            // 
            // lblMateria
            // 
            this.lblMateria.AutoSize = true;
            this.lblMateria.Location = new System.Drawing.Point(32, 30);
            this.lblMateria.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMateria.Name = "lblMateria";
            this.lblMateria.Size = new System.Drawing.Size(151, 16);
            this.lblMateria.TabIndex = 0;
            this.lblMateria.Text = "Seleccione una materia:";
            // 
            // tpResumen
            // 
            this.tpResumen.Controls.Add(this.btnConfirmar);
            this.tpResumen.Controls.Add(this.btnAnterior3);
            this.tpResumen.Controls.Add(this.lblResumen);
            this.tpResumen.Location = new System.Drawing.Point(4, 25);
            this.tpResumen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpResumen.Name = "tpResumen";
            this.tpResumen.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpResumen.Size = new System.Drawing.Size(653, 385);
            this.tpResumen.TabIndex = 2;
            this.tpResumen.Text = "3. Confirmación";
            this.tpResumen.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirmar.Location = new System.Drawing.Point(427, 313);
            this.btnConfirmar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(187, 39);
            this.btnConfirmar.TabIndex = 2;
            this.btnConfirmar.Text = "Confirmar Registro";
            this.btnConfirmar.UseVisualStyleBackColor = true;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // btnAnterior3
            // 
            this.btnAnterior3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAnterior3.Location = new System.Drawing.Point(32, 313);
            this.btnAnterior3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAnterior3.Name = "btnAnterior3";
            this.btnAnterior3.Size = new System.Drawing.Size(133, 39);
            this.btnAnterior3.TabIndex = 1;
            this.btnAnterior3.Text = "Anterior";
            this.btnAnterior3.UseVisualStyleBackColor = true;
            this.btnAnterior3.Click += new System.EventHandler(this.btnAnterior3_Click);
            // 
            // lblResumen
            // 
            this.lblResumen.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResumen.Location = new System.Drawing.Point(32, 30);
            this.lblResumen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(581, 258);
            this.lblResumen.TabIndex = 0;
            this.lblResumen.Text = "Resumen de datos...";
            // 
            // frmDemoTabControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(693, 443);
            this.Controls.Add(this.tabAsistente);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmDemoTabControl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Demostración TabControl - Asistente de Registro";
            this.Load += new System.EventHandler(this.frmDemoTabControl_Load);
            this.tabAsistente.ResumeLayout(false);
            this.tpDatos.ResumeLayout(false);
            this.tpDatos.PerformLayout();
            this.tpCurso.ResumeLayout(false);
            this.tpCurso.PerformLayout();
            this.tpResumen.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabAsistente;
        private System.Windows.Forms.TabPage tpDatos;
        private System.Windows.Forms.Button btnSiguiente1;
        private System.Windows.Forms.CheckBox chkBeca;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TabPage tpCurso;
        private System.Windows.Forms.Button btnSiguiente2;
        private System.Windows.Forms.Button btnAnterior2;
        private System.Windows.Forms.ComboBox cmbMateria;
        private System.Windows.Forms.Label lblMateria;
        private System.Windows.Forms.TabPage tpResumen;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Button btnAnterior3;
        private System.Windows.Forms.Label lblResumen;
    }
}
