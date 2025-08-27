namespace MediScheduler.NET
{
    partial class frmEditarDiagnostico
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
            this.SelectDiagnostico = new System.Windows.Forms.ComboBox();
            this.DiagnosticoSelect = new System.Windows.Forms.TextBox();
            this.DiagnosticoSelect2 = new System.Windows.Forms.TextBox();
            this.DateTimeSelect = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(137, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(271, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Editar Diagnostico";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(22, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(181, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Seleccione Paciente:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(85, 204);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Editar Fecha:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(34, 257);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "Editar Diagnostico:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(34, 312);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(179, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Editar Tratamiento: ";
            // 
            // SelectDiagnostico
            // 
            this.SelectDiagnostico.FormattingEnabled = true;
            this.SelectDiagnostico.Location = new System.Drawing.Point(219, 156);
            this.SelectDiagnostico.Name = "SelectDiagnostico";
            this.SelectDiagnostico.Size = new System.Drawing.Size(220, 21);
            this.SelectDiagnostico.TabIndex = 5;
            // 
            // DiagnosticoSelect
            // 
            this.DiagnosticoSelect.Location = new System.Drawing.Point(219, 258);
            this.DiagnosticoSelect.Name = "DiagnosticoSelect";
            this.DiagnosticoSelect.Size = new System.Drawing.Size(219, 20);
            this.DiagnosticoSelect.TabIndex = 6;
            // 
            // DiagnosticoSelect2
            // 
            this.DiagnosticoSelect2.Location = new System.Drawing.Point(219, 312);
            this.DiagnosticoSelect2.Name = "DiagnosticoSelect2";
            this.DiagnosticoSelect2.Size = new System.Drawing.Size(219, 20);
            this.DiagnosticoSelect2.TabIndex = 7;
            // 
            // DateTimeSelect
            // 
            this.DateTimeSelect.CustomFormat = "\"yyyy-MM-dd \"";
            this.DateTimeSelect.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateTimeSelect.Location = new System.Drawing.Point(219, 204);
            this.DateTimeSelect.Name = "DateTimeSelect";
            this.DateTimeSelect.Size = new System.Drawing.Size(220, 20);
            this.DateTimeSelect.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.SpringGreen;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.button1.Location = new System.Drawing.Point(98, 382);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(332, 30);
            this.button1.TabIndex = 9;
            this.button1.Text = "Editar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmEditarDiagnostico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.DateTimeSelect);
            this.Controls.Add(this.DiagnosticoSelect2);
            this.Controls.Add(this.DiagnosticoSelect);
            this.Controls.Add(this.SelectDiagnostico);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmEditarDiagnostico";
            this.Text = "frmEditarDiagnostico";
            this.Load += new System.EventHandler(this.frmEditarDiagnostico_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox SelectDiagnostico;
        private System.Windows.Forms.TextBox DiagnosticoSelect;
        private System.Windows.Forms.TextBox DiagnosticoSelect2;
        private System.Windows.Forms.DateTimePicker DateTimeSelect;
        private System.Windows.Forms.Button button1;
    }
}