using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using FileRenamer.Properties;

namespace FileRenamer
{
	public partial class Form1 : Form
	{
		BackgroundWorker worker = new BackgroundWorker();
		private string regexpHelpStr =
@"^  Start of string
$  End of string
\s White space
\S Not white space
\d Digit
\D Not digit
\w Word
\W Not word
[:alpha:] All letters
[:alnum:] Digits and letters
[:digit:] Digits
* 0 or more
{3} Exactly 3
+ 1 or more
{3,} 3 or more
? 0 or 1
{3,5} 3, 4 or 5
Add a ? to a quantifier to make it ungreedy.
Escape Sequences
\ Escape following character
. Any character
(...) Group
[abc] a or b or c
[^abc] Not(a or b or c)
[a-q] Lower case letter from a to q
[A - Q] Upper case letter from A to Q
[0 - 7] Digit from 0 to 7

String Replacement:
$n nth group";

		public Form1()
		{
			InitializeComponent();
			worker.DoWork += worker_DoWork;
			worker.ProgressChanged += worker_ProgressChanged;
			worker.RunWorkerCompleted += worker_RunWorkerCompleted;
			worker.WorkerReportsProgress = true;
			worker.WorkerSupportsCancellation = true;
			toolTip1.SetToolTip(linkLabel1, regexpHelpStr);
			toolTip1.AutoPopDelay = 999999;
			toolTip1.ToolTipTitle = "Click to open in window";
			textBoxFolder.Text = Settings.Default.LastPath;
			textBox3.Text = Settings.Default.LastSearchString;
			textBox4.Text = Settings.Default.LastReplaceString;
			checkBox1.Checked = Settings.Default.Recursive;
			checkBox2.Checked = Settings.Default.DryRun;
			checkBox3.Checked = Settings.Default.RegEx;
			checkBox4.Checked = Settings.Default.Delete;
		}

		void worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			if (e.Error != null)
				throw e.Error;
			button1.Text = "GO!";

			if (e.Cancelled)
				textBox1.Text += Environment.NewLine + "ABORTED" + Environment.NewLine;
			else
				textBox1.Text += Environment.NewLine + "DONE" + Environment.NewLine;
		}

		void worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			progressBar1.Value = e.ProgressPercentage;
			if (e.UserState != null)
			{
				textBox1.AppendText((string)e.UserState);
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if(worker.CancellationPending)
				return;

			if (worker.IsBusy)
			{
				worker.CancelAsync();
			}
			else
			{
				button1.Text = "STOP!";
				textBox1.Clear();
				worker.RunWorkerAsync();
			}
		}

		void worker_DoWork(object sender, DoWorkEventArgs e)
		{
			DirectoryInfo dir = new DirectoryInfo(textBoxFolder.Text);
			List<FileInfo> files = new List<FileInfo>();
			files.AddRange(GetFilesFromFolder(dir, checkBox1.Checked));
			worker.ReportProgress(0, "Added " + files.Count + " files from folder \"" + dir + "\"." + Environment.NewLine);

			files.Sort((f1,f2) => f1.Name.CompareTo(f2.Name));

			int i = 0;
			int m = 0;
			int num = files.Count;
			foreach (FileInfo file in files)
			{
				if (worker.CancellationPending)
					return;
				i++;
				if (!checkBox4.Checked)
				{
					string oldName = file.FullName;
					string newName = oldName;
					if (checkBox3.Checked)
						newName = System.Text.RegularExpressions.Regex.Replace(oldName, textBox3.Text, textBox4.Text);
					else
						newName = oldName.Replace(textBox3.Text, textBox4.Text);
					if (!checkBox2.Checked && newName != oldName)
					{
						//Check that there isn't already a file called newName
						int x = 1;
						string newNameBefore = newName;
						while (File.Exists(newName))
							newName = newNameBefore.Substring(0, newNameBefore.Length - file.Extension.Length) + "_" + (x++) + file.Extension;
						file.MoveTo(newName);
					}
					if (newName != oldName)
					{
						worker.ReportProgress((i * 100) / num, oldName + " => " + newName + Environment.NewLine);
						m++;
					}
					else
						worker.ReportProgress((i * 100) / num, null);
				}
				else
				{
					bool match = false;
					if (checkBox3.Checked)
						match = System.Text.RegularExpressions.Regex.IsMatch(file.Name, textBox3.Text);
					else
						match = file.Name.Contains(textBox3.Text);
					if (!checkBox2.Checked && match)
						file.Delete();
					if (match)
					{
						worker.ReportProgress(i * 100 / num, file.Name + " DELETED " + Environment.NewLine);
						m++;
					}
					else
						worker.ReportProgress(i * 100 / num, null);
				}
			}
			worker.ReportProgress(100, m + " matches" + Environment.NewLine);
		}

		private FileInfo[] GetFilesFromFolder(DirectoryInfo dir, bool recursive)
		{
			List<FileInfo> files = new List<FileInfo>();
			files.AddRange(dir.GetFiles());

			if (recursive)
				foreach(DirectoryInfo subDir in dir.GetDirectories())
					files.AddRange(GetFilesFromFolder(subDir, recursive));

			return files.ToArray();
		}

		private void button1_MouseMove(object sender, MouseEventArgs e)
		{
			//textBox1.Text += "X";
		}

		private void button2_Click(object sender, EventArgs e)
		{
			DialogResult res = folderBrowserDialog1.ShowDialog();
			if (res != System.Windows.Forms.DialogResult.OK)
				return;
			textBoxFolder.Text = folderBrowserDialog1.SelectedPath;
		}

		private void checkBox3_CheckedChanged(object sender, EventArgs e)
		{
			linkLabel1.Visible = checkBox3.Checked;
		}

		private void checkBox4_CheckedChanged(object sender, EventArgs e)
		{
			textBox4.Enabled = !checkBox4.Checked;
		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => new RegexHelp().Show();

		private void Form1_FormClosed(object sender, FormClosedEventArgs e)
		{
			Settings.Default.LastPath = textBoxFolder.Text;
			Settings.Default.LastSearchString = textBox3.Text;
			Settings.Default.LastReplaceString = textBox4.Text;
			Settings.Default.Recursive = checkBox1.Checked;
			Settings.Default.DryRun = checkBox2.Checked;
			Settings.Default.RegEx = checkBox3.Checked;
			Settings.Default.Delete = checkBox4.Checked;

			Settings.Default.Save();
		}
	}
}
