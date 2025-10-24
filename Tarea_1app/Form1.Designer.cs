namespace Tarea_1app
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lbCedula = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCedula = new TextBox();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            txtEmail = new TextBox();
            txtDireccion = new TextBox();
            label5 = new Label();
            cmbRegion = new ComboBox();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // lbCedula
            // 
            lbCedula.BackColor = SystemColors.Info;
            lbCedula.BorderStyle = BorderStyle.Fixed3D;
            lbCedula.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbCedula.ForeColor = SystemColors.ActiveCaptionText;
            lbCedula.Location = new Point(39, 66);
            lbCedula.Name = "lbCedula";
            lbCedula.Size = new Size(144, 26);
            lbCedula.TabIndex = 0;
            lbCedula.Text = "Cedula:";
            lbCedula.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.Info;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(39, 114);
            label1.Name = "label1";
            label1.Size = new Size(144, 26);
            label1.TabIndex = 1;
            label1.Text = "Nombre:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.BackColor = SystemColors.Info;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(39, 298);
            label2.Name = "label2";
            label2.Size = new Size(144, 26);
            label2.TabIndex = 2;
            label2.Text = "Direccion:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.Info;
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(39, 203);
            label3.Name = "label3";
            label3.Size = new Size(144, 26);
            label3.TabIndex = 3;
            label3.Text = "Email:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.BackColor = SystemColors.Info;
            label4.BorderStyle = BorderStyle.Fixed3D;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(39, 161);
            label4.Name = "label4";
            label4.Size = new Size(144, 26);
            label4.TabIndex = 4;
            label4.Text = "Edad:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCedula
            // 
            txtCedula.BackColor = SystemColors.Info;
            txtCedula.BorderStyle = BorderStyle.FixedSingle;
            txtCedula.Location = new Point(212, 66);
            txtCedula.MaxLength = 10;
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(265, 27);
            txtCedula.TabIndex = 0;
            txtCedula.TextChanged += txtCedula_TextChanged;
            txtCedula.Leave += txtCedula_Leave;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.Info;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.ForeColor = Color.Black;
            txtNombre.Location = new Point(212, 114);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(513, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtEdad
            // 
            txtEdad.BackColor = SystemColors.Info;
            txtEdad.BorderStyle = BorderStyle.FixedSingle;
            txtEdad.Location = new Point(212, 161);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(134, 27);
            txtEdad.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.Info;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(212, 203);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(513, 27);
            txtEmail.TabIndex = 3;
            txtEmail.TextChanged += textBox3_TextChanged;
            // 
            // txtDireccion
            // 
            txtDireccion.BackColor = SystemColors.Info;
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Location = new Point(212, 298);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(513, 27);
            txtDireccion.TabIndex = 5;
            txtDireccion.TextChanged += textBox4_TextChanged;
            // 
            // label5
            // 
            label5.BackColor = SystemColors.Info;
            label5.BorderStyle = BorderStyle.Fixed3D;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(39, 248);
            label5.Name = "label5";
            label5.Size = new Size(144, 26);
            label5.TabIndex = 10;
            label5.Text = "Region:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            label5.Click += label5_Click;
            // 
            // cmbRegion
            // 
            cmbRegion.BackColor = SystemColors.Info;
            cmbRegion.Cursor = Cursors.No;
            cmbRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegion.FormattingEnabled = true;
            cmbRegion.Items.AddRange(new object[] { "Costa ", "Sierra", "Oriente", "Galapagos" });
            cmbRegion.Location = new Point(212, 247);
            cmbRegion.Name = "cmbRegion";
            cmbRegion.Size = new Size(169, 27);
            cmbRegion.TabIndex = 4;
            cmbRegion.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.Info;
            btnRegistrar.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.Black;
            btnRegistrar.Location = new Point(482, 417);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(150, 46);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(1099, 656);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbRegion);
            Controls.Add(label5);
            Controls.Add(txtDireccion);
            Controls.Add(txtEmail);
            Controls.Add(txtEdad);
            Controls.Add(txtNombre);
            Controls.Add(txtCedula);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lbCedula);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Datos";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbCedula;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCedula;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private TextBox txtEmail;
        private TextBox txtDireccion;
        private Label label5;
        private ComboBox cmbRegion;
        private Button btnRegistrar;
    }
}
