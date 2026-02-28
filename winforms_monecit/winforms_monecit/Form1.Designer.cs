namespace winforms_monecit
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
            this.txtboxSearch = new System.Windows.Forms.TextBox();
            this.lstboxName = new System.Windows.Forms.ListBox();
            this.btnSortAZ = new System.Windows.Forms.Button();
            this.btnSearchZA = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.cmboxFilter = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // txtboxSearch
            // 
            this.txtboxSearch.Location = new System.Drawing.Point(20, 56);
            this.txtboxSearch.Name = "txtboxSearch";
            this.txtboxSearch.Size = new System.Drawing.Size(133, 20);
            this.txtboxSearch.TabIndex = 0;
            // 
            // lstboxName
            // 
            this.lstboxName.FormattingEnabled = true;
            this.lstboxName.Location = new System.Drawing.Point(48, 119);
            this.lstboxName.Name = "lstboxName";
            this.lstboxName.Size = new System.Drawing.Size(252, 82);
            this.lstboxName.TabIndex = 2;
            // 
            // btnSortAZ
            // 
            this.btnSortAZ.Location = new System.Drawing.Point(69, 207);
            this.btnSortAZ.Name = "btnSortAZ";
            this.btnSortAZ.Size = new System.Drawing.Size(76, 25);
            this.btnSortAZ.TabIndex = 3;
            this.btnSortAZ.Text = "SORT A-Z";
            this.btnSortAZ.UseVisualStyleBackColor = true;
            this.btnSortAZ.Click += new System.EventHandler(this.btnSortAZ_Click);
            // 
            // btnSearchZA
            // 
            this.btnSearchZA.Location = new System.Drawing.Point(196, 207);
            this.btnSearchZA.Name = "btnSearchZA";
            this.btnSearchZA.Size = new System.Drawing.Size(72, 25);
            this.btnSearchZA.TabIndex = 5;
            this.btnSearchZA.Text = "SORT Z-A";
            this.btnSearchZA.UseVisualStyleBackColor = true;
            this.btnSearchZA.Click += new System.EventHandler(this.btnSearchZA_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(159, 53);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(57, 25);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(28, 24);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(37, 13);
            this.lblResult.TabIndex = 7;
            this.lblResult.Text = "Result";
            // 
            // cmboxFilter
            // 
            this.cmboxFilter.FormattingEnabled = true;
            this.cmboxFilter.Items.AddRange(new object[] {
            "Starts with A",
            "More than 4 letters",
            "Contains letter e"});
            this.cmboxFilter.Location = new System.Drawing.Point(222, 56);
            this.cmboxFilter.Name = "cmboxFilter";
            this.cmboxFilter.Size = new System.Drawing.Size(121, 21);
            this.cmboxFilter.TabIndex = 8;
            this.cmboxFilter.SelectedIndexChanged += new System.EventHandler(this.cmboxFilter_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(351, 312);
            this.Controls.Add(this.cmboxFilter);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnSearchZA);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnSortAZ);
            this.Controls.Add(this.lstboxName);
            this.Controls.Add(this.txtboxSearch);
            this.Name = "Form1";
            this.Text = "                                                   ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtboxSearch;
        private System.Windows.Forms.ListBox lstboxName;
        private System.Windows.Forms.Button btnSortAZ;
        private System.Windows.Forms.Button btnSearchZA;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.ComboBox cmboxFilter;
    }
}

