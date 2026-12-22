namespace BetulHavaYollariOtomasyonu
{
    partial class GirisForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.picUcak1 = new System.Windows.Forms.PictureBox();
            this.picUcak2 = new System.Windows.Forms.PictureBox();
            this.btnBaglan = new System.Windows.Forms.Button();
            this.lblGirisNot = new System.Windows.Forms.Label();
            this.panelUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUcak1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUcak2)).BeginInit();
            this.SuspendLayout();
            this.panelUst.BackColor = System.Drawing.Color.FromArgb(10, 186, 181);
            this.panelUst.Controls.Add(this.picUcak2);
            this.panelUst.Controls.Add(this.picUcak1);
            this.panelUst.Controls.Add(this.lblBaslik);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(500, 96);
            this.panelUst.TabIndex = 0;
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(5, 59, 64);
            this.lblBaslik.Location = new System.Drawing.Point(24, 30);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Betül Hava Yolları";
            this.picUcak1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picUcak1.BackColor = System.Drawing.Color.Transparent;
            this.picUcak1.Location = new System.Drawing.Point(426, 18);
            this.picUcak1.Name = "picUcak1";
            this.picUcak1.Size = new System.Drawing.Size(56, 56);
            this.picUcak1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUcak1.TabIndex = 1;
            this.picUcak1.TabStop = false;
            this.picUcak2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picUcak2.BackColor = System.Drawing.Color.Transparent;
            this.picUcak2.Location = new System.Drawing.Point(386, 52);
            this.picUcak2.Name = "picUcak2";
            this.picUcak2.Size = new System.Drawing.Size(30, 30);
            this.picUcak2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUcak2.TabIndex = 2;
            this.picUcak2.TabStop = false;
            this.lblGirisNot.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblGirisNot.ForeColor = System.Drawing.Color.FromArgb(6, 70, 78);
            this.lblGirisNot.Location = new System.Drawing.Point(30, 201);
            this.lblGirisNot.Name = "lblGirisNot";
            this.lblGirisNot.Size = new System.Drawing.Size(440, 30);
            this.lblGirisNot.TabIndex = 2;
            this.lblGirisNot.Text = "Sisteme giriş yapmak için tıklayınız";
            this.lblGirisNot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnBaglan.BackColor = System.Drawing.Color.FromArgb(22, 140, 118);
            this.btnBaglan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBaglan.FlatAppearance.BorderSize = 0;
            this.btnBaglan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaglan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBaglan.ForeColor = System.Drawing.Color.White;
            this.btnBaglan.Location = new System.Drawing.Point(30, 241);
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Size = new System.Drawing.Size(440, 54);
            this.btnBaglan.TabIndex = 1;
            this.btnBaglan.Text = "BAĞLAN";
            this.btnBaglan.UseVisualStyleBackColor = false;
            this.btnBaglan.Click += new System.EventHandler(this.btnBaglan_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(228, 247, 245);
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Controls.Add(this.lblGirisNot);
            this.Controls.Add(this.btnBaglan);
            this.Controls.Add(this.panelUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GirisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Betül Hava Yolları - Giriş";
            this.Load += new System.EventHandler(this.GirisForm_Load);
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUcak1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUcak2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.PictureBox picUcak1;
        private System.Windows.Forms.PictureBox picUcak2;
        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Label lblGirisNot;
    }
}
