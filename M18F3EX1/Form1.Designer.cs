namespace M18F3EX1
{
    partial class FormContactos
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
            this.components = new System.ComponentModel.Container();
            this.lsbNumeros = new System.Windows.Forms.ListBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.lblContactos = new System.Windows.Forms.Label();
            this.cbbContactos = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnPreencher = new System.Windows.Forms.Button();
            this.epTextBox = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.epTextBox)).BeginInit();
            this.SuspendLayout();
            // 
            // lsbNumeros
            // 
            this.lsbNumeros.FormattingEnabled = true;
            this.lsbNumeros.ItemHeight = 16;
            this.lsbNumeros.Location = new System.Drawing.Point(386, 12);
            this.lsbNumeros.Name = "lsbNumeros";
            this.lsbNumeros.Size = new System.Drawing.Size(402, 420);
            this.lsbNumeros.TabIndex = 0;
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Location = new System.Drawing.Point(12, 9);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(73, 20);
            this.lblNumero.TabIndex = 1;
            this.lblNumero.Text = "Numero:";
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(16, 32);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(195, 22);
            this.txtNumero.TabIndex = 2;
            // 
            // lblContactos
            // 
            this.lblContactos.AutoSize = true;
            this.lblContactos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContactos.Location = new System.Drawing.Point(13, 90);
            this.lblContactos.Name = "lblContactos";
            this.lblContactos.Size = new System.Drawing.Size(90, 20);
            this.lblContactos.TabIndex = 3;
            this.lblContactos.Text = "Contactos:";
            // 
            // cbbContactos
            // 
            this.cbbContactos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbContactos.FormattingEnabled = true;
            this.cbbContactos.Location = new System.Drawing.Point(17, 113);
            this.cbbContactos.Name = "cbbContactos";
            this.cbbContactos.Size = new System.Drawing.Size(194, 24);
            this.cbbContactos.TabIndex = 4;
            this.cbbContactos.SelectedIndexChanged += new System.EventHandler(this.cbbContactos_SelectedIndexChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(16, 316);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(195, 55);
            this.btnGuardar.TabIndex = 5;
            this.btnGuardar.Text = "Guardar Contactos";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnPreencher
            // 
            this.btnPreencher.Enabled = false;
            this.btnPreencher.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreencher.Location = new System.Drawing.Point(16, 377);
            this.btnPreencher.Name = "btnPreencher";
            this.btnPreencher.Size = new System.Drawing.Size(195, 55);
            this.btnPreencher.TabIndex = 6;
            this.btnPreencher.Text = "Reformatar";
            this.btnPreencher.UseVisualStyleBackColor = true;
            this.btnPreencher.Click += new System.EventHandler(this.btnPreencher_Click);
            // 
            // epTextBox
            // 
            this.epTextBox.ContainerControl = this;
            // 
            // FormContactos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPreencher);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.cbbContactos);
            this.Controls.Add(this.lblContactos);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.lsbNumeros);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "FormContactos";
            this.Text = "Contactos";
            this.Load += new System.EventHandler(this.FormContactos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.epTextBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lsbNumeros;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label lblContactos;
        private System.Windows.Forms.ComboBox cbbContactos;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnPreencher;
        private System.Windows.Forms.ErrorProvider epTextBox;
    }
}

