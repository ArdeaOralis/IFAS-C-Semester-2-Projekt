
namespace Projekt_2_Halbjahr_bp
{
    partial class Login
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
            this.BEN_NAME = new System.Windows.Forms.TextBox();
            this.BEN_PW = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CONFIRM = new System.Windows.Forms.Button();
            this.CANCEL = new System.Windows.Forms.Button();
            this.EXIT = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BEN_NAME
            // 
            this.BEN_NAME.Location = new System.Drawing.Point(140, 48);
            this.BEN_NAME.Name = "BEN_NAME";
            this.BEN_NAME.Size = new System.Drawing.Size(144, 22);
            this.BEN_NAME.TabIndex = 0;
            // 
            // BEN_PW
            // 
            this.BEN_PW.Location = new System.Drawing.Point(140, 118);
            this.BEN_PW.Name = "BEN_PW";
            this.BEN_PW.Size = new System.Drawing.Size(144, 22);
            this.BEN_PW.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.BEN_NAME);
            this.groupBox1.Controls.Add(this.BEN_PW);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(81, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(290, 201);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Benutzerdaten";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 16);
            this.label2.TabIndex = 13;
            this.label2.Text = "Benutzername:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 16);
            this.label3.TabIndex = 14;
            this.label3.Text = "Benutzerpasswort:";
            // 
            // CONFIRM
            // 
            this.CONFIRM.BackColor = System.Drawing.Color.Lime;
            this.CONFIRM.Location = new System.Drawing.Point(235, 309);
            this.CONFIRM.Name = "CONFIRM";
            this.CONFIRM.Size = new System.Drawing.Size(91, 30);
            this.CONFIRM.TabIndex = 2;
            this.CONFIRM.Text = "Bestätigen";
            this.CONFIRM.UseVisualStyleBackColor = false;
            this.CONFIRM.Click += new System.EventHandler(this.CONFIRM_Click);
            // 
            // CANCEL
            // 
            this.CANCEL.BackColor = System.Drawing.Color.Yellow;
            this.CANCEL.Location = new System.Drawing.Point(343, 309);
            this.CANCEL.Name = "CANCEL";
            this.CANCEL.Size = new System.Drawing.Size(91, 30);
            this.CANCEL.TabIndex = 3;
            this.CANCEL.Text = "Abbrechen";
            this.CANCEL.UseVisualStyleBackColor = false;
            this.CANCEL.Click += new System.EventHandler(this.CANCEL_Click);
            // 
            // EXIT
            // 
            this.EXIT.BackColor = System.Drawing.Color.Red;
            this.EXIT.Location = new System.Drawing.Point(346, 409);
            this.EXIT.Name = "EXIT";
            this.EXIT.Size = new System.Drawing.Size(88, 29);
            this.EXIT.TabIndex = 4;
            this.EXIT.Text = "Exit";
            this.EXIT.UseVisualStyleBackColor = false;
            this.EXIT.Click += new System.EventHandler(this.EXIT_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(101, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Lohnabrechnung Login";
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(457, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.EXIT);
            this.Controls.Add(this.CANCEL);
            this.Controls.Add(this.CONFIRM);
            this.Controls.Add(this.groupBox1);
            this.Name = "Login";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox BEN_NAME;
        private System.Windows.Forms.TextBox BEN_PW;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button CONFIRM;
        private System.Windows.Forms.Button CANCEL;
        private System.Windows.Forms.Button EXIT;
        private System.Windows.Forms.Label label1;
    }
}