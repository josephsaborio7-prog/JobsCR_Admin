namespace Proyecto_reclutamiento
{
    partial class Menu_usuario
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button_info = new System.Windows.Forms.Button();
            this.button_seccion = new System.Windows.Forms.Button();
            this.button_crear_cuenta = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(215, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(339, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reclutamiento JobsCR";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(175, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(433, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Bienvenido al sistema de reclutamiento";
            // 
            // button_info
            // 
            this.button_info.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_info.Location = new System.Drawing.Point(45, 257);
            this.button_info.Name = "button_info";
            this.button_info.Size = new System.Drawing.Size(171, 49);
            this.button_info.TabIndex = 2;
            this.button_info.Text = "Información";
            this.button_info.UseVisualStyleBackColor = true;
            this.button_info.Click += new System.EventHandler(this.button_info_Click);
            // 
            // button_seccion
            // 
            this.button_seccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_seccion.Location = new System.Drawing.Point(517, 257);
            this.button_seccion.Name = "button_seccion";
            this.button_seccion.Size = new System.Drawing.Size(195, 49);
            this.button_seccion.TabIndex = 4;
            this.button_seccion.Text = "Iniciar Sesión";
            this.button_seccion.UseVisualStyleBackColor = true;
            this.button_seccion.Click += new System.EventHandler(this.button_seccion_Click);
            // 
            // button_crear_cuenta
            // 
            this.button_crear_cuenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_crear_cuenta.Location = new System.Drawing.Point(270, 257);
            this.button_crear_cuenta.Name = "button_crear_cuenta";
            this.button_crear_cuenta.Size = new System.Drawing.Size(205, 49);
            this.button_crear_cuenta.TabIndex = 5;
            this.button_crear_cuenta.Text = "Crear cuenta";
            this.button_crear_cuenta.UseVisualStyleBackColor = true;
            this.button_crear_cuenta.Click += new System.EventHandler(this.button_crear_cuenta_Click);
            // 
            // Menu_usuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_crear_cuenta);
            this.Controls.Add(this.button_seccion);
            this.Controls.Add(this.button_info);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Menu_usuario";
            this.Text = "Menu_usuario";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_info;
        private System.Windows.Forms.Button button_seccion;
        private System.Windows.Forms.Button button_crear_cuenta;
    }
}