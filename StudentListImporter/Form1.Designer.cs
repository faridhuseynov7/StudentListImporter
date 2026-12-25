namespace StudentListImporter
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblErrorsTitle;
        private System.Windows.Forms.ListBox lstErrors;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStudentsTitle = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.lblErrorsTitle = new System.Windows.Forms.Label();
            this.lstErrors = new System.Windows.Forms.ListBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(860, 54);
            this.pnlTop.TabIndex = 0;

            // lblHeader
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(18, 14);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(340, 25);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Tələbə Siyahısı İdxalçısı (JSON)";

            this.pnlTop.Controls.Add(this.lblHeader);

            // btnLoad
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(20, 70);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(145, 36);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Faylı yüklə";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // btnBrowse
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Location = new System.Drawing.Point(175, 70);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(145, 36);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "Başqa JSON seç...";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblStatus.Location = new System.Drawing.Point(335, 79);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(220, 19);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status: Yükləmə gözlənilir";

            // lblStudentsTitle
            this.lblStudentsTitle.AutoSize = true;
            this.lblStudentsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStudentsTitle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.lblStudentsTitle.Location = new System.Drawing.Point(20, 122);
            this.lblStudentsTitle.Name = "lblStudentsTitle";
            this.lblStudentsTitle.Size = new System.Drawing.Size(185, 19);
            this.lblStudentsTitle.TabIndex = 4;
            this.lblStudentsTitle.Text = "Düzgün tələbə siyahısı:";

            // dgvStudents
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(20, 146);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(820, 190);
            this.dgvStudents.TabIndex = 5;

            // lblErrorsTitle
            this.lblErrorsTitle.AutoSize = true;
            this.lblErrorsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblErrorsTitle.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblErrorsTitle.Location = new System.Drawing.Point(20, 350);
            this.lblErrorsTitle.Name = "lblErrorsTitle";
            this.lblErrorsTitle.Size = new System.Drawing.Size(210, 19);
            this.lblErrorsTitle.TabIndex = 6;
            this.lblErrorsTitle.Text = "Xətalı elementlər (Exception):";

            // lstErrors
            this.lstErrors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstErrors.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstErrors.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.lstErrors.FormattingEnabled = true;
            this.lstErrors.ItemHeight = 15;
            this.lstErrors.Location = new System.Drawing.Point(20, 374);
            this.lstErrors.Name = "lstErrors";
            this.lstErrors.Size = new System.Drawing.Size(820, 137);
            this.lstErrors.TabIndex = 7;

            // openFileDialog1
            this.openFileDialog1.Filter = "JSON faylları (*.json)|*.json|Bütün fayllar (*.*)|*.*";
            this.openFileDialog1.Title = "Tələbə siyahısı JSON faylını seçin";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(860, 530);
            this.Controls.Add(this.lstErrors);
            this.Controls.Add(this.lblErrorsTitle);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.lblStudentsTitle);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bonus Tapşırıq — Tələbə Siyahısı İdxalçısı";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
