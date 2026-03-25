namespace JobsCR_Admin.FormulariosAdmi
{
    partial class FormDashboardAdmin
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
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnCandidatos = new System.Windows.Forms.Button();
            this.btnEntrevistas = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.Location = new System.Drawing.Point(572, 68);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(181, 37);
            this.btnUsuarios.TabIndex = 0;
            this.btnUsuarios.Text = "Administrar Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = true;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnCandidatos
            // 
            this.btnCandidatos.Location = new System.Drawing.Point(562, 157);
            this.btnCandidatos.Name = "btnCandidatos";
            this.btnCandidatos.Size = new System.Drawing.Size(200, 45);
            this.btnCandidatos.TabIndex = 1;
            this.btnCandidatos.Text = "Administrar Candidatos";
            this.btnCandidatos.UseVisualStyleBackColor = true;
            this.btnCandidatos.Click += new System.EventHandler(this.btnCandidatos_Click);
            // 
            // btnEntrevistas
            // 
            this.btnEntrevistas.Location = new System.Drawing.Point(593, 250);
            this.btnEntrevistas.Name = "btnEntrevistas";
            this.btnEntrevistas.Size = new System.Drawing.Size(160, 36);
            this.btnEntrevistas.TabIndex = 2;
            this.btnEntrevistas.Text = "Generar Entrevistas";
            this.btnEntrevistas.UseVisualStyleBackColor = true;
            this.btnEntrevistas.Click += new System.EventHandler(this.btnEntrevistas_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Location = new System.Drawing.Point(609, 337);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(128, 39);
            this.btnCerrarSesion.TabIndex = 3;
            this.btnCerrarSesion.Text = "Cerrar sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = true;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // FormDashboardAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCerrarSesion);
            this.Controls.Add(this.btnEntrevistas);
            this.Controls.Add(this.btnCandidatos);
            this.Controls.Add(this.btnUsuarios);
            this.Name = "FormDashboardAdmin";
            this.Text = "FormDashboardAdmin";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnCandidatos;
        private System.Windows.Forms.Button btnEntrevistas;
        private System.Windows.Forms.Button btnCerrarSesion;
    }
}