namespace RegistrationWithPhoto
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnSelectPhoto;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.PictureBox pbPhoto;
        private System.Windows.Forms.Label lblName;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtName = new TextBox();
            btnSelectPhoto = new Button();
            btnRegister = new Button();
            pbPhoto = new PictureBox();
            lblName = new Label();
            ((System.ComponentModel.ISupportInitialize)pbPhoto).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 50);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 1;
            // 
            // btnSelectPhoto
            // 
            btnSelectPhoto.Location = new Point(20, 90);
            btnSelectPhoto.Name = "btnSelectPhoto";
            btnSelectPhoto.Size = new Size(200, 64);
            btnSelectPhoto.TabIndex = 2;
            btnSelectPhoto.Text = "Вибрати фото";
            btnSelectPhoto.Click += btnSelectPhoto_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(20, 160);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(200, 87);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Реєструватися";
            btnRegister.Click += btnRegister_Click;
            // 
            // pbPhoto
            // 
            pbPhoto.BorderStyle = BorderStyle.FixedSingle;
            pbPhoto.Location = new Point(250, 20);
            pbPhoto.Name = "pbPhoto";
            pbPhoto.Size = new Size(250, 227);
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhoto.TabIndex = 4;
            pbPhoto.TabStop = false;
            // 
            // lblName
            // 
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(150, 25);
            lblName.TabIndex = 0;
            lblName.Text = "Ім'я користувача:";
            // 
            // Form1
            // 
            ClientSize = new Size(530, 274);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(btnSelectPhoto);
            Controls.Add(btnRegister);
            Controls.Add(pbPhoto);
            Name = "Form1";
            Text = "Реєстрація користувача";
            ((System.ComponentModel.ISupportInitialize)pbPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
