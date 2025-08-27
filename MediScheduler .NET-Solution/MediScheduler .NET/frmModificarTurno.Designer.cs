namespace MediScheduler.NET
{
    partial class frmModificarTurno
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
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.editTurno = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.medicosList = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.selectTurno = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(153, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Editar Turno";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(32, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Fecha y horario:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "\"yyyy-MM-dd HH:mm\"";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(181, 166);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(247, 20);
            this.dateTimePicker1.TabIndex = 2;
            // 
            // editTurno
            // 
            this.editTurno.BackColor = System.Drawing.Color.SpringGreen;
            this.editTurno.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.editTurno.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.editTurno.Location = new System.Drawing.Point(69, 278);
            this.editTurno.Name = "editTurno";
            this.editTurno.Size = new System.Drawing.Size(341, 35);
            this.editTurno.TabIndex = 3;
            this.editTurno.Text = "Editar turno";
            this.editTurno.UseVisualStyleBackColor = false;
            this.editTurno.Click += new System.EventHandler(this.editTurno_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(21, 217);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Medico asignado:";
            // 
            // medicosList
            // 
            this.medicosList.FormattingEnabled = true;
            this.medicosList.Location = new System.Drawing.Point(181, 214);
            this.medicosList.Name = "medicosList";
            this.medicosList.Size = new System.Drawing.Size(247, 21);
            this.medicosList.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(7, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 18);
            this.label4.TabIndex = 6;
            this.label4.Text = "Seleccionar Turno:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // selectTurno
            // 
            this.selectTurno.FormattingEnabled = true;
            this.selectTurno.Location = new System.Drawing.Point(182, 125);
            this.selectTurno.Name = "selectTurno";
            this.selectTurno.Size = new System.Drawing.Size(246, 21);
            this.selectTurno.TabIndex = 7;
            // 
            // frmModificarTurno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(472, 357);
            this.Controls.Add(this.selectTurno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.medicosList);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.editTurno);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmModificarTurno";
            this.Text = "frmModificarTurno";
            this.Load += new System.EventHandler(this.frmModificarTurno_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button editTurno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox medicosList;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox selectTurno;
    }
}