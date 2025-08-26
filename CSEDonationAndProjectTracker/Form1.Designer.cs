namespace CSEDonationAndProjectTracker
{
    partial class Form1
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpgRead = new System.Windows.Forms.TabPage();
            this.tpgAdd = new System.Windows.Forms.TabPage();
            this.tpgUpdate = new System.Windows.Forms.TabPage();
            this.tpgDelete = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblDisplayVol = new System.Windows.Forms.Label();
            this.btnDisplayVol = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tpgRead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgRead);
            this.tabControl1.Controls.Add(this.tpgAdd);
            this.tabControl1.Controls.Add(this.tpgUpdate);
            this.tabControl1.Controls.Add(this.tpgDelete);
            this.tabControl1.Location = new System.Drawing.Point(1, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1211, 496);
            this.tabControl1.TabIndex = 0;
            // 
            // tpgRead
            // 
            this.tpgRead.Controls.Add(this.btnDisplayVol);
            this.tpgRead.Controls.Add(this.lblDisplayVol);
            this.tpgRead.Controls.Add(this.dataGridView1);
            this.tpgRead.Location = new System.Drawing.Point(4, 25);
            this.tpgRead.Name = "tpgRead";
            this.tpgRead.Padding = new System.Windows.Forms.Padding(3);
            this.tpgRead.Size = new System.Drawing.Size(1203, 467);
            this.tpgRead.TabIndex = 0;
            this.tpgRead.Text = "Read";
            this.tpgRead.UseVisualStyleBackColor = true;
            // 
            // tpgAdd
            // 
            this.tpgAdd.Location = new System.Drawing.Point(4, 25);
            this.tpgAdd.Name = "tpgAdd";
            this.tpgAdd.Padding = new System.Windows.Forms.Padding(3);
            this.tpgAdd.Size = new System.Drawing.Size(1203, 417);
            this.tpgAdd.TabIndex = 1;
            this.tpgAdd.Text = "Add";
            this.tpgAdd.UseVisualStyleBackColor = true;
            // 
            // tpgUpdate
            // 
            this.tpgUpdate.Location = new System.Drawing.Point(4, 25);
            this.tpgUpdate.Name = "tpgUpdate";
            this.tpgUpdate.Size = new System.Drawing.Size(1203, 417);
            this.tpgUpdate.TabIndex = 2;
            this.tpgUpdate.Text = "Update";
            this.tpgUpdate.UseVisualStyleBackColor = true;
            // 
            // tpgDelete
            // 
            this.tpgDelete.Location = new System.Drawing.Point(4, 25);
            this.tpgDelete.Name = "tpgDelete";
            this.tpgDelete.Size = new System.Drawing.Size(1203, 417);
            this.tpgDelete.TabIndex = 3;
            this.tpgDelete.Text = "Delete";
            this.tpgDelete.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(159, 224);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(815, 221);
            this.dataGridView1.TabIndex = 0;
            // 
            // lblDisplayVol
            // 
            this.lblDisplayVol.AutoSize = true;
            this.lblDisplayVol.Location = new System.Drawing.Point(485, 110);
            this.lblDisplayVol.Name = "lblDisplayVol";
            this.lblDisplayVol.Size = new System.Drawing.Size(71, 16);
            this.lblDisplayVol.TabIndex = 1;
            this.lblDisplayVol.Text = "Volunteers";
            // 
            // btnDisplayVol
            // 
            this.btnDisplayVol.Location = new System.Drawing.Point(445, 167);
            this.btnDisplayVol.Name = "btnDisplayVol";
            this.btnDisplayVol.Size = new System.Drawing.Size(156, 37);
            this.btnDisplayVol.TabIndex = 2;
            this.btnDisplayVol.Text = "Display Volunteers";
            this.btnDisplayVol.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1215, 536);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tpgRead.ResumeLayout(false);
            this.tpgRead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpgRead;
        private System.Windows.Forms.TabPage tpgAdd;
        private System.Windows.Forms.TabPage tpgUpdate;
        private System.Windows.Forms.TabPage tpgDelete;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblDisplayVol;
        private System.Windows.Forms.Button btnDisplayVol;
    }
}

