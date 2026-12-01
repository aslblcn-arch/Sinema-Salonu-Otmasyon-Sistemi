namespace Yedek1
{
    partial class SatisGecmisiFormu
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
            dgvSatislar = new DataGridView();
            btnSil = new Button();
            btnYenile = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).BeginInit();
            SuspendLayout();
            // 
            // dgvSatislar
            // 
            dgvSatislar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSatislar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatislar.Location = new Point(12, 12);
            dgvSatislar.Name = "dgvSatislar";
            dgvSatislar.RightToLeft = RightToLeft.No;
            dgvSatislar.RowHeadersWidth = 51;
            dgvSatislar.Size = new Size(341, 237);
            dgvSatislar.TabIndex = 0;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSil.BackColor = Color.Yellow;
            btnSil.Location = new Point(12, 255);
            btnSil.Name = "btnSil";
            btnSil.RightToLeft = RightToLeft.No;
            btnSil.Size = new Size(167, 102);
            btnSil.TabIndex = 1;
            btnSil.Text = "Seçili Satisi Sil";
            btnSil.UseVisualStyleBackColor = false;
            // 
            // btnYenile
            // 
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnYenile.BackColor = Color.FromArgb(128, 255, 128);
            btnYenile.Location = new Point(186, 255);
            btnYenile.Name = "btnYenile";
            btnYenile.RightToLeft = RightToLeft.No;
            btnYenile.Size = new Size(167, 102);
            btnYenile.TabIndex = 2;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            // 
            // SatisGecmisiFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 29, 46);
            ClientSize = new Size(1001, 754);
            Controls.Add(btnYenile);
            Controls.Add(btnSil);
            Controls.Add(dgvSatislar);
            Name = "SatisGecmisiFormu";
            Text = "SatisGecmisiFormu";
            Load += SatisGecmisiFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSatislar;
        private Button btnSil;
        private Button btnYenile;
    }
}