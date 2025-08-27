namespace MediScheduler.NET
{
    partial class frmEditEspecialidad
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
            this.EditarEspecialidad = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.nameEspecialidad = new System.Windows.Forms.TextBox();
            this.descripcionEspecialidad = new System.Windows.Forms.TextBox();
            this.ListEspecialidad = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(125, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Editar Especialidad";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(27, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Elija especialidad:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(74, 263);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Descripcion:";
            // 
            // EditarEspecialidad
            // 
            this.EditarEspecialidad.BackColor = System.Drawing.Color.SpringGreen;
            this.EditarEspecialidad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.EditarEspecialidad.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Italic);
            this.EditarEspecialidad.Location = new System.Drawing.Point(89, 323);
            this.EditarEspecialidad.Name = "EditarEspecialidad";
            this.EditarEspecialidad.Size = new System.Drawing.Size(346, 35);
            this.EditarEspecialidad.TabIndex = 3;
            this.EditarEspecialidad.Text = "Editar";
            this.EditarEspecialidad.UseVisualStyleBackColor = false;
            this.EditarEspecialidad.Click += new System.EventHandler(this.EditarEspecialidad_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(108, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 18);
            this.label4.TabIndex = 4;
            this.label4.Text = "Nombre:";
            // 
            // nameEspecialidad
            // 
            this.nameEspecialidad.Location = new System.Drawing.Point(196, 205);
            this.nameEspecialidad.Name = "nameEspecialidad";
            this.nameEspecialidad.Size = new System.Drawing.Size(204, 20);
            this.nameEspecialidad.TabIndex = 5;
            // 
            // descripcionEspecialidad
            // 
            this.descripcionEspecialidad.Location = new System.Drawing.Point(195, 263);
            this.descripcionEspecialidad.Name = "descripcionEspecialidad";
            this.descripcionEspecialidad.Size = new System.Drawing.Size(205, 20);
            this.descripcionEspecialidad.TabIndex = 6;
            // 
            // ListEspecialidad
            // 
            this.ListEspecialidad.FormattingEnabled = true;
            this.ListEspecialidad.Location = new System.Drawing.Point(195, 146);
            this.ListEspecialidad.Name = "ListEspecialidad";
            this.ListEspecialidad.Size = new System.Drawing.Size(205, 21);
            this.ListEspecialidad.TabIndex = 7;
            // 
            // frmEditEspecialidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(496, 415);
            this.Controls.Add(this.ListEspecialidad);
            this.Controls.Add(this.descripcionEspecialidad);
            this.Controls.Add(this.nameEspecialidad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.EditarEspecialidad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmEditEspecialidad";
            this.Text = "frmEditEspecialidad";
            this.Load += new System.EventHandler(this.frmEditEspecialidad_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button EditarEspecialidad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox nameEspecialidad;
        private System.Windows.Forms.TextBox descripcionEspecialidad;
        private System.Windows.Forms.ComboBox ListEspecialidad;
    }
}