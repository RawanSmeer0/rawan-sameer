namespace WinFormsApp6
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
            lblName = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblGender = new Label();
            lblColor = new Label();
            lblBirthdate = new Label();
            lblCountry = new Label();
            label8 = new Label();
            txtName = new TextBox();
            textBox2 = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            grpGender = new GroupBox();
            rdoOther = new RadioButton();
            rdoFemale = new RadioButton();
            rdoMale = new RadioButton();
            btnPickColor = new Button();
            lblSelectedColor = new Label();
            dtpBirthdate = new DateTimePicker();
            cmbCountry = new ComboBox();
            btnSubmit = new Button();
            lblResult = new Label();
            btnReset = new Button();
            picStudent = new PictureBox();
            btnUpload = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            grpGender.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(39, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 70);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(30, 110);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(30, 150);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(45, 15);
            lblGender.TabIndex = 3;
            lblGender.Text = "Gender";
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(30, 190);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(81, 15);
            lblColor.TabIndex = 4;
            lblColor.Text = "Favorite Color";
            // 
            // lblBirthdate
            // 
            lblBirthdate.AutoSize = true;
            lblBirthdate.Location = new Point(30, 230);
            lblBirthdate.Name = "lblBirthdate";
            lblBirthdate.Size = new Size(55, 15);
            lblBirthdate.TabIndex = 5;
            lblBirthdate.Text = "Birthdate";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(30, 270);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(84, 15);
            lblCountry.TabIndex = 6;
            lblCountry.Text = "Select Country";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(56, 56);
            label8.Name = "label8";
            label8.Size = new Size(0, 15);
            label8.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 16;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(300, 213);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(0, 23);
            textBox2.TabIndex = 18;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 70);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 19;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(150, 110);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 23);
            txtPassword.TabIndex = 20;
            // 
            // grpGender
            // 
            grpGender.Controls.Add(rdoOther);
            grpGender.Controls.Add(rdoFemale);
            grpGender.Controls.Add(rdoMale);
            grpGender.Location = new Point(150, 140);
            grpGender.Name = "grpGender";
            grpGender.Size = new Size(200, 50);
            grpGender.TabIndex = 21;
            grpGender.TabStop = false;
            grpGender.Text = "Gender";
            // 
            // rdoOther
            // 
            rdoOther.AutoSize = true;
            rdoOther.Location = new Point(140, 20);
            rdoOther.Name = "rdoOther";
            rdoOther.Size = new Size(55, 19);
            rdoOther.TabIndex = 2;
            rdoOther.TabStop = true;
            rdoOther.Text = "Other";
            rdoOther.UseVisualStyleBackColor = true;
            // 
            // rdoFemale
            // 
            rdoFemale.AutoSize = true;
            rdoFemale.Location = new Point(70, 20);
            rdoFemale.Name = "rdoFemale";
            rdoFemale.Size = new Size(63, 19);
            rdoFemale.TabIndex = 1;
            rdoFemale.TabStop = true;
            rdoFemale.Text = "Female";
            rdoFemale.UseVisualStyleBackColor = true;
            // 
            // rdoMale
            // 
            rdoMale.AutoSize = true;
            rdoMale.Location = new Point(10, 20);
            rdoMale.Name = "rdoMale";
            rdoMale.Size = new Size(51, 19);
            rdoMale.TabIndex = 0;
            rdoMale.TabStop = true;
            rdoMale.Text = "Male";
            rdoMale.UseVisualStyleBackColor = true;
            // 
            // btnPickColor
            // 
            btnPickColor.Location = new Point(150, 190);
            btnPickColor.Name = "btnPickColor";
            btnPickColor.Size = new Size(108, 23);
            btnPickColor.TabIndex = 22;
            btnPickColor.Text = "Coose Color";
            btnPickColor.UseVisualStyleBackColor = true;
            btnPickColor.Click += btnPickColor_Click;
            // 
            // lblSelectedColor
            // 
            lblSelectedColor.AutoSize = true;
            lblSelectedColor.Location = new Point(300, 190);
            lblSelectedColor.Name = "lblSelectedColor";
            lblSelectedColor.Size = new Size(105, 15);
            lblSelectedColor.TabIndex = 23;
            lblSelectedColor.Text = " No Color Selected";
            // 
            // dtpBirthdate
            // 
            dtpBirthdate.Format = DateTimePickerFormat.Short;
            dtpBirthdate.Location = new Point(150, 230);
            dtpBirthdate.Name = "dtpBirthdate";
            dtpBirthdate.Size = new Size(200, 23);
            dtpBirthdate.TabIndex = 24;
            // 
            // cmbCountry
            // 
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Items.AddRange(new object[] { "Yemen", "Egypt", "Omean", "Qatar", "Palestine", "Syria" });
            cmbCountry.Location = new Point(150, 270);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(121, 23);
            cmbCountry.TabIndex = 25;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(150, 320);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(100, 30);
            btnSubmit.TabIndex = 26;
            btnSubmit.Text = "Register";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(30, 400);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(2, 17);
            lblResult.TabIndex = 27;
            // 
            // btnReset
            // 
            btnReset.ForeColor = SystemColors.ActiveCaptionText;
            btnReset.Location = new Point(260, 322);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 30);
            btnReset.TabIndex = 28;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // picStudent
            // 
            picStudent.BorderStyle = BorderStyle.FixedSingle;
            picStudent.Location = new Point(400, 30);
            picStudent.Name = "picStudent";
            picStudent.Size = new Size(120, 120);
            picStudent.SizeMode = PictureBoxSizeMode.StretchImage;
            picStudent.TabIndex = 29;
            picStudent.TabStop = false;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(400, 160);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(120, 30);
            btnUpload.TabIndex = 30;
            btnUpload.Text = "Upload Picture";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(260, 360);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 31;
            btnSave.Text = "Save Data";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(380, 360);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 30);
            btnLoad.TabIndex = 32;
            btnLoad.Text = "Load Data";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnUpload);
            Controls.Add(picStudent);
            Controls.Add(btnReset);
            Controls.Add(lblResult);
            Controls.Add(btnSubmit);
            Controls.Add(cmbCountry);
            Controls.Add(dtpBirthdate);
            Controls.Add(lblSelectedColor);
            Controls.Add(btnPickColor);
            Controls.Add(grpGender);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(textBox2);
            Controls.Add(txtName);
            Controls.Add(label8);
            Controls.Add(lblCountry);
            Controls.Add(lblBirthdate);
            Controls.Add(lblColor);
            Controls.Add(lblGender);
            Controls.Add(lblPassword);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Form1";
            Text = "Form1";
            grpGender.ResumeLayout(false);
            grpGender.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblGender;
        private Label lblColor;
        private Label lblBirthdate;
        private Label lblCountry;
        private Label label8;
        private TextBox txtName;
        private TextBox textBox2;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private GroupBox grpGender;
        private RadioButton rdoMale;
        private RadioButton rdoOther;
        private RadioButton rdoFemale;
        private Button btnPickColor;
        private Label lblSelectedColor;
        private DateTimePicker dtpBirthdate;
        private ComboBox cmbCountry;
        private Button btnSubmit;
        private Label lblResult;
        private Button btnReset;
        private PictureBox picStudent;
        private Button btnUpload;
        private Button btnSave;
        private Button btnLoad;
    }
}


