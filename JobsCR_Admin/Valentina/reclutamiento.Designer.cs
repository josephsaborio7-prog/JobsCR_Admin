namespace Proyecto_reclutamiento
{
    partial class reclutamiento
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
            this.paso1 = new System.Windows.Forms.Panel();
            this.cb_disponibilidad = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.correo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cb_modalidad = new System.Windows.Forms.ComboBox();
            this.telefono = new System.Windows.Forms.TextBox();
            this.id = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cb_provincia = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nombre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.paso2 = new System.Windows.Forms.Panel();
            this.año = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.titulo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cb_nivel = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.paso3 = new System.Windows.Forms.Panel();
            this.telefono_empresa = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.nombre_empresa = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.button_guardar = new System.Windows.Forms.Button();
            this.button_salir = new System.Windows.Forms.Button();
            this.paso1.SuspendLayout();
            this.paso2.SuspendLayout();
            this.paso3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // paso1
            // 
            this.paso1.Controls.Add(this.cb_disponibilidad);
            this.paso1.Controls.Add(this.label8);
            this.paso1.Controls.Add(this.correo);
            this.paso1.Controls.Add(this.label4);
            this.paso1.Controls.Add(this.cb_modalidad);
            this.paso1.Controls.Add(this.telefono);
            this.paso1.Controls.Add(this.id);
            this.paso1.Controls.Add(this.label7);
            this.paso1.Controls.Add(this.cb_provincia);
            this.paso1.Controls.Add(this.label6);
            this.paso1.Controls.Add(this.label5);
            this.paso1.Controls.Add(this.label3);
            this.paso1.Controls.Add(this.nombre);
            this.paso1.Controls.Add(this.label2);
            this.paso1.Controls.Add(this.label1);
            this.paso1.Location = new System.Drawing.Point(80, 3);
            this.paso1.Name = "paso1";
            this.paso1.Size = new System.Drawing.Size(285, 548);
            this.paso1.TabIndex = 0;
            this.paso1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // cb_disponibilidad
            // 
            this.cb_disponibilidad.FormattingEnabled = true;
            this.cb_disponibilidad.Items.AddRange(new object[] {
            "Completo ",
            "Medio tiempo ",
            "Por proyecto"});
            this.cb_disponibilidad.Location = new System.Drawing.Point(70, 434);
            this.cb_disponibilidad.Name = "cb_disponibilidad";
            this.cb_disponibilidad.Size = new System.Drawing.Size(121, 24);
            this.cb_disponibilidad.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(68, 401);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 18);
            this.label8.TabIndex = 13;
            this.label8.Text = "Disponibilidad: ";
            // 
            // correo
            // 
            this.correo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.correo.Location = new System.Drawing.Point(61, 187);
            this.correo.Name = "correo";
            this.correo.Size = new System.Drawing.Size(143, 24);
            this.correo.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(87, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "Correo: ";
            // 
            // cb_modalidad
            // 
            this.cb_modalidad.FormattingEnabled = true;
            this.cb_modalidad.Items.AddRange(new object[] {
            "Presencial",
            "Teletrabajo",
            "Híbrido"});
            this.cb_modalidad.Location = new System.Drawing.Point(70, 360);
            this.cb_modalidad.Name = "cb_modalidad";
            this.cb_modalidad.Size = new System.Drawing.Size(121, 24);
            this.cb_modalidad.TabIndex = 12;
            // 
            // telefono
            // 
            this.telefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.telefono.Location = new System.Drawing.Point(61, 244);
            this.telefono.Name = "telefono";
            this.telefono.Size = new System.Drawing.Size(143, 24);
            this.telefono.TabIndex = 8;
            // 
            // id
            // 
            this.id.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.id.Location = new System.Drawing.Point(61, 128);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(143, 24);
            this.id.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(87, 339);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 18);
            this.label7.TabIndex = 11;
            this.label7.Text = "Modalidad: ";
            // 
            // cb_provincia
            // 
            this.cb_provincia.FormattingEnabled = true;
            this.cb_provincia.Items.AddRange(new object[] {
            "San José ",
            "Alajuela",
            "Cartago",
            "Heredia",
            "Guanacaste",
            "Puntarenas ",
            "Limón "});
            this.cb_provincia.Location = new System.Drawing.Point(70, 303);
            this.cb_provincia.Name = "cb_provincia";
            this.cb_provincia.Size = new System.Drawing.Size(121, 24);
            this.cb_provincia.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(87, 280);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 18);
            this.label6.TabIndex = 10;
            this.label6.Text = "Provincia: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(87, 223);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Teléfono: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(79, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Identificación:";
            // 
            // nombre
            // 
            this.nombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombre.Location = new System.Drawing.Point(61, 71);
            this.nombre.Name = "nombre";
            this.nombre.Size = new System.Drawing.Size(143, 24);
            this.nombre.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(87, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(57, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Datos Personales";
            // 
            // paso2
            // 
            this.paso2.Controls.Add(this.año);
            this.paso2.Controls.Add(this.label12);
            this.paso2.Controls.Add(this.titulo);
            this.paso2.Controls.Add(this.label11);
            this.paso2.Controls.Add(this.cb_nivel);
            this.paso2.Controls.Add(this.label10);
            this.paso2.Controls.Add(this.label9);
            this.paso2.Location = new System.Drawing.Point(714, 16);
            this.paso2.Name = "paso2";
            this.paso2.Size = new System.Drawing.Size(307, 327);
            this.paso2.TabIndex = 1;
            // 
            // año
            // 
            this.año.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.año.Location = new System.Drawing.Point(118, 247);
            this.año.Name = "año";
            this.año.Size = new System.Drawing.Size(100, 24);
            this.año.TabIndex = 21;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(90, 205);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(155, 18);
            this.label12.TabIndex = 20;
            this.label12.Text = "Año de finalización:";
            // 
            // titulo
            // 
            this.titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titulo.Location = new System.Drawing.Point(47, 163);
            this.titulo.Name = "titulo";
            this.titulo.Size = new System.Drawing.Size(231, 24);
            this.titulo.TabIndex = 19;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(101, 139);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(117, 18);
            this.label11.TabIndex = 18;
            this.label11.Text = "Título/Carrera:";
            // 
            // cb_nivel
            // 
            this.cb_nivel.FormattingEnabled = true;
            this.cb_nivel.Items.AddRange(new object[] {
            "Secundaria ",
            "Técnico ",
            "Bachillerato ",
            "Licenciatura ",
            "Maestría ",
            "Doctorado"});
            this.cb_nivel.Location = new System.Drawing.Point(97, 94);
            this.cb_nivel.Name = "cb_nivel";
            this.cb_nivel.Size = new System.Drawing.Size(121, 24);
            this.cb_nivel.TabIndex = 17;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(94, 65);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(137, 18);
            this.label10.TabIndex = 16;
            this.label10.Text = "Nivel académico:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(55, 13);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(203, 20);
            this.label9.TabIndex = 15;
            this.label9.Text = "Información académica";
            // 
            // paso3
            // 
            this.paso3.Controls.Add(this.telefono_empresa);
            this.paso3.Controls.Add(this.label17);
            this.paso3.Controls.Add(this.nombre_empresa);
            this.paso3.Controls.Add(this.label14);
            this.paso3.Controls.Add(this.textBox1);
            this.paso3.Controls.Add(this.label16);
            this.paso3.Controls.Add(this.label15);
            this.paso3.Controls.Add(this.label13);
            this.paso3.Controls.Add(this.numericUpDown1);
            this.paso3.Location = new System.Drawing.Point(389, 3);
            this.paso3.Name = "paso3";
            this.paso3.Size = new System.Drawing.Size(296, 445);
            this.paso3.TabIndex = 2;
            // 
            // telefono_empresa
            // 
            this.telefono_empresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.telefono_empresa.Location = new System.Drawing.Point(46, 358);
            this.telefono_empresa.Name = "telefono_empresa";
            this.telefono_empresa.Size = new System.Drawing.Size(194, 24);
            this.telefono_empresa.TabIndex = 22;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(50, 322);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(190, 18);
            this.label17.TabIndex = 21;
            this.label17.Text = "Teléfono de la empresa:";
            // 
            // nombre_empresa
            // 
            this.nombre_empresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombre_empresa.Location = new System.Drawing.Point(44, 280);
            this.nombre_empresa.Name = "nombre_empresa";
            this.nombre_empresa.Size = new System.Drawing.Size(194, 24);
            this.nombre_empresa.TabIndex = 20;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(57, 244);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(168, 18);
            this.label14.TabIndex = 19;
            this.label14.Text = "Nombre de Empresa:";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(44, 201);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(194, 24);
            this.textBox1.TabIndex = 18;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(50, 163);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(175, 18);
            this.label16.TabIndex = 17;
            this.label16.Text = "Último o actual cargo:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(49, 13);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(170, 20);
            this.label15.TabIndex = 16;
            this.label15.Text = "Experiencia laboral";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(31, 65);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(220, 18);
            this.label13.TabIndex = 1;
            this.label13.Text = "Años de experiencia laboral:";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(89, 107);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 22);
            this.numericUpDown1.TabIndex = 0;
            // 
            // button_guardar
            // 
            this.button_guardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_guardar.Location = new System.Drawing.Point(449, 477);
            this.button_guardar.Name = "button_guardar";
            this.button_guardar.Size = new System.Drawing.Size(132, 44);
            this.button_guardar.TabIndex = 3;
            this.button_guardar.Text = "Guardar";
            this.button_guardar.UseVisualStyleBackColor = true;
            this.button_guardar.Click += new System.EventHandler(this.button_guardar_Click_1);
            // 
            // button_salir
            // 
            this.button_salir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_salir.Location = new System.Drawing.Point(641, 477);
            this.button_salir.Name = "button_salir";
            this.button_salir.Size = new System.Drawing.Size(117, 44);
            this.button_salir.TabIndex = 4;
            this.button_salir.Text = "Salir";
            this.button_salir.UseVisualStyleBackColor = true;
            this.button_salir.Click += new System.EventHandler(this.button_salir_Click);
            // 
            // reclutamiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1127, 563);
            this.Controls.Add(this.button_salir);
            this.Controls.Add(this.button_guardar);
            this.Controls.Add(this.paso3);
            this.Controls.Add(this.paso2);
            this.Controls.Add(this.paso1);
            this.Name = "reclutamiento";
            this.Text = "reclutamiento";
            this.Load += new System.EventHandler(this.reclutamiento_Load_1);
            this.paso1.ResumeLayout(false);
            this.paso1.PerformLayout();
            this.paso2.ResumeLayout(false);
            this.paso2.PerformLayout();
            this.paso3.ResumeLayout(false);
            this.paso3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel paso1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox telefono;
        private System.Windows.Forms.TextBox correo;
        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.TextBox nombre;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_disponibilidad;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cb_modalidad;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cb_provincia;
        private System.Windows.Forms.Panel paso2;
        private System.Windows.Forms.ComboBox cb_nivel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox año;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox titulo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel paso3;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox nombre_empresa;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox telefono_empresa;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button button_guardar;
        private System.Windows.Forms.Button button_salir;
    }
}