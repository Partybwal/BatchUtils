using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WinUAEConfigCreator
{
	public partial class Form1 : Form
	{
		BackgroundWorker worker = new BackgroundWorker();

		public Form1()
		{
			InitializeComponent();
			worker.DoWork += worker_DoWork;
			worker.ProgressChanged += worker_ProgressChanged;
			worker.RunWorkerCompleted += worker_RunWorkerCompleted;
			worker.WorkerReportsProgress = true;
			worker.WorkerSupportsCancellation = true;
			textBoxFolder.Text = @"N:\Spel\Amiga\Amiga AGA Games";
			textBoxBaseConf.Text = @"N:\Spel\Amiga\Configuration\1joy_mouse_A1200.uae";
		}

		void worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			if (e.Error != null)
				throw e.Error;
			buttonGo.Text = "GO!";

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
			if (worker.CancellationPending)
				return;

			if (worker.IsBusy)
			{
				worker.CancelAsync();
			}
			else
			{
				buttonGo.Text = "STOP!";
				textBox1.Clear();
				worker.RunWorkerAsync();
			}
		}

		void worker_DoWork(object sender, DoWorkEventArgs e)
		{
			DirectoryInfo dir = new DirectoryInfo(textBoxFolder.Text);
			List<FileInfo> files = new List<FileInfo>();
			files.AddRange(GetFilesFromFolder(dir, checkBoxRecursive.Checked));
			worker.ReportProgress(0, "Added " + files.Count + " files from folder \"" + dir + "\"." + Environment.NewLine);

			files.Sort((f1, f2) => f1.Name.CompareTo(f2.Name));

			int i = 0;
			int m = 0;
			int num = files.Count;
			foreach (FileInfo file in files)
			{
				if (worker.CancellationPending)
					return;
				i++;
				worker.ReportProgress((i * 100) / num, null);
				bool match = false;
				if (checkBoxRegEx.Checked)
					match = System.Text.RegularExpressions.Regex.IsMatch(file.Name, textBoxFind.Text);
				else
					match = file.Name.Contains(textBoxFind.Text);

				if (match)
				{
					int nameLength = file.Name.IndexOf("(");
					if (nameLength == -1)
						nameLength = file.Name.ToLower().IndexOf(".adf");
					string gameName = file.Name.Substring(0, nameLength).TrimEnd();

					string disks = System.Text.RegularExpressions.Regex.Replace(file.Name, ".*(\\(Disk \\d+ of \\d+\\)).*", "$1");
					string disk = System.Text.RegularExpressions.Regex.Replace(disks, "\\(Disk (\\d+) of.*", "$1");
					string numdisks = System.Text.RegularExpressions.Regex.Replace(file.Name, ".* of (\\d+)\\).*", "$1");
					if (!System.Text.RegularExpressions.Regex.IsMatch(disks, "\\(Disk \\d+ of \\d+\\)"))
					{
						disk = "1";
						numdisks = "1";
					}

					int iDisk = int.Parse(disk);
					int iNumDisks = int.Parse(numdisks);
					if (iDisk != 1)
					{
						worker.ReportProgress(i * 100 / num, "Skipping secondary disk: " + disk + " / " + numdisks + " (" + file.Name + ")" + Environment.NewLine);
						continue;
					}
					if (!checkBoxDryRun.Checked)
					{
						worker.ReportProgress(i * 100 / num, "Creating config for " + gameName + Environment.NewLine);
						string baseConf = File.ReadAllText(textBoxBaseConf.Text);
						int iNumDrives = Math.Min(4, iNumDisks);
						baseConf += "nr_floppies = " + iNumDrives + Environment.NewLine;

						for (int d = 1; d <= iNumDrives; d++)
						{
							string dfmt = disk == "01" ? "00" : "0";
							string floppyPath = System.Text.RegularExpressions.Regex.Replace(file.FullName, "(.*)(\\(Disk \\d+ of \\d+\\))(.*)", "$1(Disk " + d.ToString(dfmt) + " of " + numdisks + ")$3");
							if (d == 1 && floppyPath != file.FullName)
								throw new Exception("Error");
							baseConf += $"floppy{d - 1} = {floppyPath}" + Environment.NewLine;
							baseConf += $"floppy{d - 1}type = 0" + Environment.NewLine;
							baseConf += $"floppy{d - 1}sound = 1" + Environment.NewLine;
							baseConf += $"floppy{d - 1}soundext = A500" + Environment.NewLine;
							baseConf += $"floppy{d - 1}soundvolume_disk = 70" + Environment.NewLine;
							baseConf += $"floppy{d - 1}soundvolume_empty = 70" + Environment.NewLine;
						}
						for (int d = 1; d <= iNumDisks; d++)
						{
							string dfmt = disk == "01" ? "00" : "0";
							string floppyPath = System.Text.RegularExpressions.Regex.Replace(file.FullName, "(.*)(\\(Disk \\d+ of \\d+\\))(.*)", "$1(Disk " + d.ToString(dfmt) + " of " + numdisks + ")$3");
							if (d == 1 && floppyPath != file.FullName)
								throw new Exception("Error");
							baseConf += $"diskimage{d - 1} = {floppyPath}" + Environment.NewLine;
						}
						string configFileName = file.Directory.FullName + "\\" + gameName + ".uae";
						File.WriteAllText(configFileName, baseConf);
					}
					else
						worker.ReportProgress(i * 100 / num, "Would create config for " + gameName + Environment.NewLine);

					m++;
				}
				else
					worker.ReportProgress(i * 100 / num, null);
			}
			worker.ReportProgress(100, m + " matches" + Environment.NewLine);
		}

		private FileInfo[] GetFilesFromFolder(DirectoryInfo dir, bool recursive)
		{
			List<FileInfo> files = new List<FileInfo>();
			files.AddRange(dir.GetFiles("*.adf"));

			if (recursive)
				foreach (DirectoryInfo subDir in dir.GetDirectories())
					files.AddRange(GetFilesFromFolder(subDir, recursive));

			return files.ToArray();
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
			linkLabel1.Visible = checkBoxRegEx.Checked;
		}

		private void button3_Click(object sender, EventArgs e)
		{
			DialogResult res = openFileDialog1.ShowDialog();
			if (res != System.Windows.Forms.DialogResult.OK)
				return;
			textBoxBaseConf.Text = openFileDialog1.FileName;
		}
	}
}
