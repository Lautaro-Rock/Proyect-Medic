namespace MediScheduler.NET
{
    partial class frmNewMedico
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
            this.NewMedico = new System.Windows.Forms.Label();
            this.NombreMedico = new System.Windows.Forms.Label();
            this.ApellidoMedico = new System.Windows.Forms.Label();
            this.EspecialidadMedico = new System.Windows.Forms.Label();
            this.MatriculaMedico = new System.Windows.Forms.Label();
            this.nameBoxDoc = new System.Windows.Forms.TextBox();
            this.ApellidoBox = new System.Windows.Forms.TextBox();
            this.MatriculaBox = new System.Windows.Forms.TextBox();
            this.especialidadBox = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NewMedico
            // 
            this.NewMedico.AutoSize = true;
            this.NewMedico.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.NewMedico.Location = new System.Drawing.Point(148, 59);
            this.NewMedico.Name = "NewMedico";
            this.NewMedico.Size = new System.Drawing.Size(212, 36);
            this.NewMedico.TabIndex = 0;
            this.NewMedico.Text = "Nuevo Medico";
            // 
            // NombreMedico
            // 
            this.NombreMedico.AutoSize = true;
            this.NombreMedico.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.NombreMedico.Location = new System.Drawing.Point(92, 139);
            this.NombreMedico.Name = "NombreMedico";
            this.NombreMedico.Size = new System.Drawing.Size(81, 18);
            this.NombreMedico.TabIndex = 1;
            this.NombreMedico.Text = "Nombre:";
            // 
            // ApellidoMedico
            // 
            this.ApellidoMedico.AutoSize = true;
            this.ApellidoMedico.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.ApellidoMedico.Location = new System.Drawing.Point(89, 193);
            this.ApellidoMedico.Name = "ApellidoMedico";
            this.ApellidoMedico.Size = new System.Drawing.Size(85, 18);
            this.ApellidoMedico.TabIndex = 2;
            this.ApellidoMedico.Text = "Apellido:";
            // 
            // EspecialidadMedico
            // 
            this.EspecialidadMedico.AutoSize = true;
            this.EspecialidadMedico.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.EspecialidadMedico.Location = new System.Drawing.Point(53, 248);
            this.EspecialidadMedico.Name = "EspecialidadMedico";
            this.EspecialidadMedico.Size = new System.Drawing.Size(120, 18);
            this.EspecialidadMedico.TabIndex = 3;
            this.EspecialidadMedico.Text = "Especialidad:";
            // 
            // MatriculaMedico
            // 
            this.MatriculaMedico.AutoSize = true;
            this.MatriculaMedico.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.MatriculaMedico.Location = new System.Drawing.Point(81, 305);
            this.MatriculaMedico.Name = "MatriculaMedico";
            this.MatriculaMedico.Size = new System.Drawing.Size(93, 18);
            this.MatriculaMedico.TabIndex = 4;
            this.MatriculaMedico.Text = "Matricula:";
            // 
            // nameBoxDoc
            // 
            this.nameBoxDoc.Location = new System.Drawing.Point(181, 140);
            this.nameBoxDoc.Name = "nameBoxDoc";
            this.nameBoxDoc.Size = new System.Drawing.Size(188, 20);
            this.nameBoxDoc.TabIndex = 5;
            this.nameBoxDoc.TextChanged += new System.EventHandler(this.nameBox_TextChanged);
            // 
            // ApellidoBox
            // 
            this.ApellidoBox.Location = new System.Drawing.Point(180, 194);
            this.ApellidoBox.Name = "ApellidoBox";
            this.ApellidoBox.Size = new System.Drawing.Size(189, 20);
            this.ApellidoBox.TabIndex = 6;
            // 
            // MatriculaBox
            // 
            this.MatriculaBox.Location = new System.Drawing.Point(181, 306);
            this.MatriculaBox.Name = "MatriculaBox";
            this.MatriculaBox.Size = new System.Drawing.Size(188, 20);
            this.MatriculaBox.TabIndex = 8;
            // 
            // especialidadBox
            // 
            this.especialidadBox.FormattingEnabled = true;
            this.especialidadBox.Location = new System.Drawing.Point(180, 249);
            this.especialidadBox.Name = "especialidadBox";
            this.especialidadBox.Size = new System.Drawing.Size(189, 21);
            this.especialidadBox.TabIndex = 9;
            this.especialidadBox.SelectedIndexChanged += new System.EventHandler(this.especialidadBox_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.SpringGreen;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Italic);
            this.button1.Location = new System.Drawing.Point(75, 371);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(321, 35);
            this.button1.TabIndex = 10;
            this.button1.Text = "Registrar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmNewMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(464, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.especialidadBox);
            this.Controls.Add(this.MatriculaBox);
            this.Controls.Add(this.ApellidoBox);
            this.Controls.Add(this.nameBoxDoc);
            this.Controls.Add(this.MatriculaMedico);
            this.Controls.Add(this.EspecialidadMedico);
            this.Controls.Add(this.ApellidoMedico);
            this.Controls.Add(this.NombreMedico);
            this.Controls.Add(this.NewMedico);
            this.Name = "frmNewMedico";
            this.Text = "frmNewMedico";
            this.Load += new System.EventHandler(this.frmNewMedico_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label NewMedico;
        private System.Windows.Forms.Label NombreMedico;
        private System.Windows.Forms.Label ApellidoMedico;
        private System.Windows.Forms.Label EspecialidadMedico;
        private System.Windows.Forms.Label MatriculaMedico;
        private System.Windows.Forms.TextBox nameBoxDoc;
        private System.Windows.Forms.TextBox ApellidoBox;
        private System.Windows.Forms.TextBox MatriculaBox;
        private System.Windows.Forms.ComboBox especialidadBox;
        private System.Windows.Forms.Button button1;
    }
}