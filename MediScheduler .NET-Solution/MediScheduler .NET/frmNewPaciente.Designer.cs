namespace MediScheduler.NET
{
    partial class frmNewPaciente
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
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.NombrePaciente = new System.Windows.Forms.TextBox();
            this.ApellidoPaciente = new System.Windows.Forms.TextBox();
            this.DniPaciente = new System.Windows.Forms.TextBox();
            this.DireccionPaciente = new System.Windows.Forms.TextBox();
            this.TelPaciente = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(135, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(265, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Registrar paciente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(89, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(89, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Apellido:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(129, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "DNI:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(79, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Direccion:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(85, 288);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(89, 18);
            this.label6.TabIndex = 5;
            this.label6.Text = "Telefono:";
            // 
            // NombrePaciente
            // 
            this.NombrePaciente.Location = new System.Drawing.Point(180, 114);
            this.NombrePaciente.Name = "NombrePaciente";
            this.NombrePaciente.Size = new System.Drawing.Size(220, 20);
            this.NombrePaciente.TabIndex = 6;
            // 
            // ApellidoPaciente
            // 
            this.ApellidoPaciente.Location = new System.Drawing.Point(181, 158);
            this.ApellidoPaciente.Name = "ApellidoPaciente";
            this.ApellidoPaciente.Size = new System.Drawing.Size(219, 20);
            this.ApellidoPaciente.TabIndex = 7;
            // 
            // DniPaciente
            // 
            this.DniPaciente.Location = new System.Drawing.Point(180, 202);
            this.DniPaciente.Name = "DniPaciente";
            this.DniPaciente.Size = new System.Drawing.Size(219, 20);
            this.DniPaciente.TabIndex = 8;
            // 
            // DireccionPaciente
            // 
            this.DireccionPaciente.Location = new System.Drawing.Point(181, 243);
            this.DireccionPaciente.Name = "DireccionPaciente";
            this.DireccionPaciente.Size = new System.Drawing.Size(219, 20);
            this.DireccionPaciente.TabIndex = 9;
            // 
            // TelPaciente
            // 
            this.TelPaciente.Location = new System.Drawing.Point(181, 286);
            this.TelPaciente.Name = "TelPaciente";
            this.TelPaciente.Size = new System.Drawing.Size(219, 20);
            this.TelPaciente.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.SpringGreen;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(73, 388);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(373, 41);
            this.button1.TabIndex = 11;
            this.button1.Text = "Registrar Paciente";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarTrailingForeColor = System.Drawing.Color.SpringGreen;
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(180, 330);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(220, 20);
            this.dateTimePicker1.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(60, 330);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 18);
            this.label7.TabIndex = 13;
            this.label7.Text = "Nacimiento:";
            // 
            // frmNewPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 450);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.TelPaciente);
            this.Controls.Add(this.DireccionPaciente);
            this.Controls.Add(this.DniPaciente);
            this.Controls.Add(this.ApellidoPaciente);
            this.Controls.Add(this.NombrePaciente);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmNewPaciente";
            this.Text = "frmNewPaciente";
            this.Load += new System.EventHandler(this.frmNewPaciente_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox NombrePaciente;
        private System.Windows.Forms.TextBox ApellidoPaciente;
        private System.Windows.Forms.TextBox DniPaciente;
        private System.Windows.Forms.TextBox DireccionPaciente;
        private System.Windows.Forms.TextBox TelPaciente;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label7;
    }
}