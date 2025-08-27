namespace MediScheduler.NET
{
    partial class frmNewHistorial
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
            this.SelectPaciente = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.DateDiagnostico = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.DiagnosticoText = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TratamientoTxt = new System.Windows.Forms.TextBox();
            this.NewDiagnostico = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(123, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Generar Diagnostico";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(11, 149);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(182, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Seleccione paciente:";
            // 
            // SelectPaciente
            // 
            this.SelectPaciente.FormattingEnabled = true;
            this.SelectPaciente.Location = new System.Drawing.Point(199, 149);
            this.SelectPaciente.Name = "SelectPaciente";
            this.SelectPaciente.Size = new System.Drawing.Size(257, 21);
            this.SelectPaciente.TabIndex = 2;
            this.SelectPaciente.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(75, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Fecha actual:";
            // 
            // DateDiagnostico
            // 
            this.DateDiagnostico.CustomFormat = "\"yyyy-MM-dd\"";
            this.DateDiagnostico.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateDiagnostico.Location = new System.Drawing.Point(199, 193);
            this.DateDiagnostico.Name = "DateDiagnostico";
            this.DateDiagnostico.Size = new System.Drawing.Size(257, 20);
            this.DateDiagnostico.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(80, 240);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "Diagnostico:";
            // 
            // DiagnosticoText
            // 
            this.DiagnosticoText.Location = new System.Drawing.Point(199, 240);
            this.DiagnosticoText.Name = "DiagnosticoText";
            this.DiagnosticoText.Size = new System.Drawing.Size(257, 20);
            this.DiagnosticoText.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(75, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 18);
            this.label5.TabIndex = 7;
            this.label5.Text = "Tratamiento:";
            // 
            // TratamientoTxt
            // 
            this.TratamientoTxt.Location = new System.Drawing.Point(199, 289);
            this.TratamientoTxt.Name = "TratamientoTxt";
            this.TratamientoTxt.Size = new System.Drawing.Size(257, 20);
            this.TratamientoTxt.TabIndex = 8;
            // 
            // NewDiagnostico
            // 
            this.NewDiagnostico.BackColor = System.Drawing.Color.SpringGreen;
            this.NewDiagnostico.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.NewDiagnostico.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.NewDiagnostico.Location = new System.Drawing.Point(92, 368);
            this.NewDiagnostico.Name = "NewDiagnostico";
            this.NewDiagnostico.Size = new System.Drawing.Size(359, 30);
            this.NewDiagnostico.TabIndex = 9;
            this.NewDiagnostico.Text = "Generar";
            this.NewDiagnostico.UseVisualStyleBackColor = false;
            this.NewDiagnostico.Click += new System.EventHandler(this.NewDiagnostico_Click);
            // 
            // frmNewHistorial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 450);
            this.Controls.Add(this.NewDiagnostico);
            this.Controls.Add(this.TratamientoTxt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.DiagnosticoText);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.DateDiagnostico);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.SelectPaciente);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmNewHistorial";
            this.Text = "frmNewHistorial";
            this.Load += new System.EventHandler(this.frmNewHistorial_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox SelectPaciente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker DateDiagnostico;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox DiagnosticoText;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TratamientoTxt;
        private System.Windows.Forms.Button NewDiagnostico;
    }
}