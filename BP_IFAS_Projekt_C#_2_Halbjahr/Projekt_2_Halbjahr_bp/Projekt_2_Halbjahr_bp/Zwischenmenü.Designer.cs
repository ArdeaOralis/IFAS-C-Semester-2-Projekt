
namespace Projekt_2_Halbjahr_bp
{
    partial class Zwischenmenü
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
            this.BEN_KONFI = new System.Windows.Forms.Button();
            this.LOHNAB = new System.Windows.Forms.Button();
            this.LOGIN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BEN_KONFI
            // 
            this.BEN_KONFI.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BEN_KONFI.Location = new System.Drawing.Point(65, 62);
            this.BEN_KONFI.Name = "BEN_KONFI";
            this.BEN_KONFI.Size = new System.Drawing.Size(259, 96);
            this.BEN_KONFI.TabIndex = 0;
            this.BEN_KONFI.Text = "Benutzer Konfiguration";
            this.BEN_KONFI.UseVisualStyleBackColor = true;
            this.BEN_KONFI.Click += new System.EventHandler(this.BEN_KONFI_Click);
            // 
            // LOHNAB
            // 
            this.LOHNAB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LOHNAB.Location = new System.Drawing.Point(65, 164);
            this.LOHNAB.Name = "LOHNAB";
            this.LOHNAB.Size = new System.Drawing.Size(259, 96);
            this.LOHNAB.TabIndex = 1;
            this.LOHNAB.Text = "Lohn- abrechnung";
            this.LOHNAB.UseVisualStyleBackColor = true;
            this.LOHNAB.Click += new System.EventHandler(this.LOHNAB_Click);
            // 
            // LOGIN
            // 
            this.LOGIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LOGIN.Location = new System.Drawing.Point(65, 266);
            this.LOGIN.Name = "LOGIN";
            this.LOGIN.Size = new System.Drawing.Size(259, 96);
            this.LOGIN.TabIndex = 2;
            this.LOGIN.Text = "zurück zum Login";
            this.LOGIN.UseVisualStyleBackColor = true;
            this.LOGIN.Click += new System.EventHandler(this.LOGIN_Click);
            // 
            // Zwischenmenü
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 436);
            this.Controls.Add(this.LOGIN);
            this.Controls.Add(this.LOHNAB);
            this.Controls.Add(this.BEN_KONFI);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Zwischenmenü";
            this.Text = "Zwischenmenü";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BEN_KONFI;
        private System.Windows.Forms.Button LOHNAB;
        private System.Windows.Forms.Button LOGIN;
    }
}