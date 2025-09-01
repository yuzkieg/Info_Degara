namespace Info_Degara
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
            label1 = new Label();
            txtName = new TextBox();
            txtAge = new TextBox();
            label2 = new Label();
            txtContact = new TextBox();
            label3 = new Label();
            txtAddress = new TextBox();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(148, 104);
            label1.Name = "label1";
            label1.Size = new Size(70, 24);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(273, 104);
            txtName.Name = "txtName";
            txtName.Size = new Size(224, 23);
            txtName.TabIndex = 1;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(273, 153);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(224, 23);
            txtAge.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(148, 153);
            label2.Name = "label2";
            label2.Size = new Size(53, 24);
            label2.TabIndex = 2;
            label2.Text = "Age:";
            // 
            // txtContact
            // 
            txtContact.Location = new Point(273, 249);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(224, 23);
            txtContact.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(148, 249);
            label3.Name = "label3";
            label3.Size = new Size(89, 24);
            label3.TabIndex = 6;
            label3.Text = "Contact:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(273, 200);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(224, 23);
            txtAddress.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(148, 200);
            label4.Name = "label4";
            label4.Size = new Size(88, 24);
            label4.TabIndex = 4;
            label4.Text = "Address:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(224, 29);
            label5.Name = "label5";
            label5.Size = new Size(226, 32);
            label5.TabIndex = 8;
            label5.Text = "STUDENT INFO";
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(273, 309);
            button1.Name = "button1";
            button1.Size = new Size(115, 33);
            button1.TabIndex = 9;
            button1.Text = "SAVE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 382);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(txtContact);
            Controls.Add(label3);
            Controls.Add(txtAddress);
            Controls.Add(label4);
            Controls.Add(txtAge);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private TextBox txtAge;
        private Label label2;
        private TextBox txtContact;
        private Label label3;
        private TextBox txtAddress;
        private Label label4;
        private Label label5;
        private Button button1;
    }
}
