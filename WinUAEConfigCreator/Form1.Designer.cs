namespace WinUAEConfigCreator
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
			this.textBoxBaseConf = new System.Windows.Forms.TextBox();
			this.checkBoxRegEx = new System.Windows.Forms.CheckBox();
			this.checkBoxDryRun = new System.Windows.Forms.CheckBox();
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.linkLabel1 = new System.Windows.Forms.LinkLabel();
			this.label2 = new System.Windows.Forms.Label();
			this.textBoxFind = new System.Windows.Forms.TextBox();
			this.checkBoxRecursive = new System.Windows.Forms.CheckBox();
			this.label1 = new System.Windows.Forms.Label();
			this.buttonBrowseFolder = new System.Windows.Forms.Button();
			this.textBoxFolder = new System.Windows.Forms.TextBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.buttonGo = new System.Windows.Forms.Button();
			this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
			this.buttonBaseConfBrows = new System.Windows.Forms.Button();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.SuspendLayout();
			// 
			// textBoxBaseConf
			// 
			this.textBoxBaseConf.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.textBoxBaseConf.Location = new System.Drawing.Point(14, 152);
			this.textBoxBaseConf.Name = "textBoxBaseConf";
			this.textBoxBaseConf.Size = new System.Drawing.Size(301, 20);
			this.textBoxBaseConf.TabIndex = 27;
			// 
			// checkBoxRegEx
			// 
			this.checkBoxRegEx.AutoSize = true;
			this.checkBoxRegEx.Location = new System.Drawing.Point(189, 57);
			this.checkBoxRegEx.Name = "checkBoxRegEx";
			this.checkBoxRegEx.Size = new System.Drawing.Size(64, 17);
			this.checkBoxRegEx.TabIndex = 22;
			this.checkBoxRegEx.Text = "RegExp";
			this.checkBoxRegEx.UseVisualStyleBackColor = true;
			this.checkBoxRegEx.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
			// 
			// checkBoxDryRun
			// 
			this.checkBoxDryRun.AutoSize = true;
			this.checkBoxDryRun.Location = new System.Drawing.Point(94, 57);
			this.checkBoxDryRun.Name = "checkBoxDryRun";
			this.checkBoxDryRun.Size = new System.Drawing.Size(60, 17);
			this.checkBoxDryRun.TabIndex = 21;
			this.checkBoxDryRun.Text = "Dry run";
			this.checkBoxDryRun.UseVisualStyleBackColor = true;
			// 
			// progressBar1
			// 
			this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.progressBar1.Location = new System.Drawing.Point(14, 381);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new System.Drawing.Size(289, 23);
			this.progressBar1.TabIndex = 30;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(11, 182);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(51, 13);
			this.label4.TabIndex = 29;
			this.label4.Text = "Progress:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(14, 136);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(66, 13);
			this.label3.TabIndex = 28;
			this.label3.Text = "Base config:";
			// 
			// linkLabel1
			// 
			this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.linkLabel1.AutoSize = true;
			this.linkLabel1.Location = new System.Drawing.Point(186, 90);
			this.linkLabel1.Name = "linkLabel1";
			this.linkLabel1.Size = new System.Drawing.Size(68, 13);
			this.linkLabel1.TabIndex = 24;
			this.linkLabel1.TabStop = true;
			this.linkLabel1.Text = "RegExp help";
			this.linkLabel1.Visible = false;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(14, 90);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(53, 13);
			this.label2.TabIndex = 23;
			this.label2.Text = "Find what";
			// 
			// textBoxFind
			// 
			this.textBoxFind.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.textBoxFind.Location = new System.Drawing.Point(14, 106);
			this.textBoxFind.Name = "textBoxFind";
			this.textBoxFind.Size = new System.Drawing.Size(370, 20);
			this.textBoxFind.TabIndex = 25;
			// 
			// checkBoxRecursive
			// 
			this.checkBoxRecursive.AutoSize = true;
			this.checkBoxRecursive.Checked = true;
			this.checkBoxRecursive.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBoxRecursive.Location = new System.Drawing.Point(14, 57);
			this.checkBoxRecursive.Name = "checkBoxRecursive";
			this.checkBoxRecursive.Size = new System.Drawing.Size(74, 17);
			this.checkBoxRecursive.TabIndex = 20;
			this.checkBoxRecursive.Text = "Recursive";
			this.checkBoxRecursive.UseVisualStyleBackColor = true;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(14, 15);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(36, 13);
			this.label1.TabIndex = 19;
			this.label1.Text = "Folder";
			// 
			// buttonBrowseFolder
			// 
			this.buttonBrowseFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.buttonBrowseFolder.Location = new System.Drawing.Point(321, 29);
			this.buttonBrowseFolder.Name = "buttonBrowseFolder";
			this.buttonBrowseFolder.Size = new System.Drawing.Size(63, 23);
			this.buttonBrowseFolder.TabIndex = 18;
			this.buttonBrowseFolder.Text = "Browse";
			this.buttonBrowseFolder.UseVisualStyleBackColor = true;
			this.buttonBrowseFolder.Click += new System.EventHandler(this.button2_Click);
			// 
			// textBoxFolder
			// 
			this.textBoxFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.textBoxFolder.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.textBoxFolder.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystemDirectories;
			this.textBoxFolder.Location = new System.Drawing.Point(14, 31);
			this.textBoxFolder.Name = "textBoxFolder";
			this.textBoxFolder.Size = new System.Drawing.Size(301, 20);
			this.textBoxFolder.TabIndex = 17;
			// 
			// textBox1
			// 
			this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.textBox1.Location = new System.Drawing.Point(14, 198);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox1.Size = new System.Drawing.Size(370, 177);
			this.textBox1.TabIndex = 16;
			this.textBox1.TabStop = false;
			// 
			// buttonGo
			// 
			this.buttonGo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.buttonGo.Location = new System.Drawing.Point(309, 381);
			this.buttonGo.Name = "buttonGo";
			this.buttonGo.Size = new System.Drawing.Size(75, 23);
			this.buttonGo.TabIndex = 31;
			this.buttonGo.Text = "GO!";
			this.buttonGo.UseVisualStyleBackColor = true;
			this.buttonGo.Click += new System.EventHandler(this.button1_Click);
			// 
			// folderBrowserDialog1
			// 
			this.folderBrowserDialog1.SelectedPath = "N:\\Spel\\Amiga\\Amiga Games";
			// 
			// buttonBaseConfBrows
			// 
			this.buttonBaseConfBrows.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.buttonBaseConfBrows.Location = new System.Drawing.Point(321, 150);
			this.buttonBaseConfBrows.Name = "buttonBaseConfBrows";
			this.buttonBaseConfBrows.Size = new System.Drawing.Size(63, 23);
			this.buttonBaseConfBrows.TabIndex = 32;
			this.buttonBaseConfBrows.Text = "Browse";
			this.buttonBaseConfBrows.UseVisualStyleBackColor = true;
			this.buttonBaseConfBrows.Click += new System.EventHandler(this.button3_Click);
			// 
			// openFileDialog1
			// 
			this.openFileDialog1.DefaultExt = "uae";
			this.openFileDialog1.Filter = "Amiga configs|*.uae";
			this.openFileDialog1.InitialDirectory = "N:\\Spel\\Amiga\\Configuration";
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(394, 418);
			this.Controls.Add(this.buttonBaseConfBrows);
			this.Controls.Add(this.textBoxBaseConf);
			this.Controls.Add(this.checkBoxRegEx);
			this.Controls.Add(this.checkBoxDryRun);
			this.Controls.Add(this.progressBar1);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.linkLabel1);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.textBoxFind);
			this.Controls.Add(this.checkBoxRecursive);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.buttonBrowseFolder);
			this.Controls.Add(this.textBoxFolder);
			this.Controls.Add(this.textBox1);
			this.Controls.Add(this.buttonGo);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox textBoxBaseConf;
		private System.Windows.Forms.CheckBox checkBoxRegEx;
		private System.Windows.Forms.CheckBox checkBoxDryRun;
		private System.Windows.Forms.ProgressBar progressBar1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.LinkLabel linkLabel1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox textBoxFind;
		private System.Windows.Forms.CheckBox checkBoxRecursive;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button buttonBrowseFolder;
		private System.Windows.Forms.TextBox textBoxFolder;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.Button buttonGo;
		private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
		private System.Windows.Forms.Button buttonBaseConfBrows;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
	}
}

