namespace MediScheduler.NET
{
    partial class frmNewTurno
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
            this.pacienteList = new System.Windows.Forms.ComboBox();
            this.especialidadList = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.listMedico = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.DateTurno = new System.Windows.Forms.DateTimePicker();
            this.button2 = new System.Windows.Forms.Button();
            this.CostoNewTurno = new System.Windows.Forms.Label();
            this.numericCosto = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericCosto)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(215, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(279, 55);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nuevo turno";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(62, 142);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Seleccionar paciente:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(28, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(223, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Seleccionar especialidad:";
            // 
            // pacienteList
            // 
            this.pacienteList.FormattingEnabled = true;
            this.pacienteList.Location = new System.Drawing.Point(266, 143);
            this.pacienteList.Name = "pacienteList";
            this.pacienteList.Size = new System.Drawing.Size(271, 21);
            this.pacienteList.TabIndex = 3;
            // 
            // especialidadList
            // 
            this.especialidadList.FormattingEnabled = true;
            this.especialidadList.Location = new System.Drawing.Point(266, 184);
            this.especialidadList.Name = "especialidadList";
            this.especialidadList.Size = new System.Drawing.Size(271, 21);
            this.especialidadList.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.SpringGreen;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(543, 184);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(83, 21);
            this.button1.TabIndex = 5;
            this.button1.Text = "Filtrar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(73, 226);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(178, 18);
            this.label4.TabIndex = 6;
            this.label4.Text = "Seleccionar medico:";
            // 
            // listMedico
            // 
            this.listMedico.FormattingEnabled = true;
            this.listMedico.Location = new System.Drawing.Point(266, 226);
            this.listMedico.Name = "listMedico";
            this.listMedico.Size = new System.Drawing.Size(271, 21);
            this.listMedico.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(12, 266);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(239, 18);
            this.label5.TabIndex = 8;
            this.label5.Text = "Seleccione fecha del turno:";
            // 
            // DateTurno
            // 
            this.DateTurno.CustomFormat = "\"yyyy-MM-dd HH:mm\"";
            this.DateTurno.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateTurno.Location = new System.Drawing.Point(266, 266);
            this.DateTurno.Name = "DateTurno";
            this.DateTurno.ShowUpDown = true;
            this.DateTurno.Size = new System.Drawing.Size(271, 20);
            this.DateTurno.TabIndex = 10;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.SpringGreen;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Italic);
            this.button2.Location = new System.Drawing.Point(107, 369);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(470, 32);
            this.button2.TabIndex = 11;
            this.button2.Text = "Registrar nuevo turno";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // CostoNewTurno
            // 
            this.CostoNewTurno.AutoSize = true;
            this.CostoNewTurno.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.CostoNewTurno.Location = new System.Drawing.Point(103, 311);
            this.CostoNewTurno.Name = "CostoNewTurno";
            this.CostoNewTurno.Size = new System.Drawing.Size(148, 18);
            this.CostoNewTurno.TabIndex = 12;
            this.CostoNewTurno.Text = "Ingrese el costo:";
            // 
            // numericCosto
            // 
            this.numericCosto.Location = new System.Drawing.Point(266, 309);
            this.numericCosto.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numericCosto.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericCosto.Name = "numericCosto";
            this.numericCosto.Size = new System.Drawing.Size(271, 20);
            this.numericCosto.TabIndex = 13;
            this.numericCosto.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // frmNewTurno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(683, 413);
            this.Controls.Add(this.numericCosto);
            this.Controls.Add(this.CostoNewTurno);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.DateTurno);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.listMedico);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.especialidadList);
            this.Controls.Add(this.pacienteList);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmNewTurno";
            this.Text = "frmNewTurno";
            this.Load += new System.EventHandler(this.frmNewTurno_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericCosto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox pacienteList;
        private System.Windows.Forms.ComboBox especialidadList;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox listMedico;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker DateTurno;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label CostoNewTurno;
        private System.Windows.Forms.NumericUpDown numericCosto;
    }
}