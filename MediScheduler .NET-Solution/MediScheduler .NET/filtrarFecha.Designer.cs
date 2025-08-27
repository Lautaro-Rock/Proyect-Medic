namespace MediScheduler.NET
{
    partial class filtrarFecha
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
            this.FechaSeleccionadaValue = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvFiltralFecha = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiltralFecha)).BeginInit();
            this.SuspendLayout();
            // 
            // FechaSeleccionadaValue
            // 
            this.FechaSeleccionadaValue.CustomFormat = "\"yyyy-MM-dd\"";
            this.FechaSeleccionadaValue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FechaSeleccionadaValue.Location = new System.Drawing.Point(431, 75);
            this.FechaSeleccionadaValue.Name = "FechaSeleccionadaValue";
            this.FechaSeleccionadaValue.Size = new System.Drawing.Size(200, 20);
            this.FechaSeleccionadaValue.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(323, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(244, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Filtrar por fecha";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.SpringGreen;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.button1.Location = new System.Drawing.Point(74, 387);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(308, 30);
            this.button1.TabIndex = 2;
            this.button1.Text = "Filtrar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(234, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Seleccione una fecha:";
            // 
            // dgvFiltralFecha
            // 
            this.dgvFiltralFecha.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFiltralFecha.Location = new System.Drawing.Point(12, 120);
            this.dgvFiltralFecha.Name = "dgvFiltralFecha";
            this.dgvFiltralFecha.Size = new System.Drawing.Size(818, 242);
            this.dgvFiltralFecha.TabIndex = 4;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Orange;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.button2.Location = new System.Drawing.Point(465, 387);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(308, 30);
            this.button2.TabIndex = 5;
            this.button2.Text = "Exportar reporte";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // filtrarFecha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 429);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dgvFiltralFecha);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.FechaSeleccionadaValue);
            this.Name = "filtrarFecha";
            this.Text = "filtrarFecha";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiltralFecha)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker FechaSeleccionadaValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvFiltralFecha;
        private System.Windows.Forms.Button button2;
    }
}