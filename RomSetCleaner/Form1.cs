using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RomSetCleaner
{
	public partial class Form1 : Form
	{
		BackgroundWorker worker = new BackgroundWorker();
		Timer refresher = new Timer();
		string logBuffer = "";
		public Form1()
		{
			InitializeComponent();
			textBoxFolder.Text = @"N:\Spel\SNES\Nintendo SNES Full Set";
			worker.DoWork += worker_DoWork;
			worker.ProgressChanged += worker_ProgressChanged;
			worker.RunWorkerCompleted += worker_RunWorkerCompleted;
			worker.WorkerReportsProgress = true;
			worker.WorkerSupportsCancellation = true;
			refresher.Interval = 500;
			refresher.Tick += Refresher_Tick;
			refresher.Start();
		}

		private void Refresher_Tick(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(logBuffer))
			{
				textBox1.AppendText(logBuffer);
				logBuffer = "";
			}
		}

		void worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			if (e.Error != null)
				throw e.Error;
			button1.Text = "GO!";

			if (e.Cancelled)
				logBuffer += Environment.NewLine + "ABORTED" + Environment.NewLine;
			else
				logBuffer += Environment.NewLine + "DONE" + Environment.NewLine;
		}

		void worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			progressBar1.Value = e.ProgressPercentage;
			if (e.UserState != null)
			{
				logBuffer += (string)e.UserState;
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
				button1.Text = "STOP!";
				textBox1.Clear();
				worker.RunWorkerAsync();
			}
		}

		void worker_DoWork(object sender, DoWorkEventArgs e)
		{
			DirectoryInfo dir = new DirectoryInfo(textBoxFolder.Text);
			List<FileInfo> filesToKeep = new List<FileInfo>();
			filesToKeep.AddRange(GetFilesFromFolder(dir, checkBox1.Checked));
			worker.ReportProgress(0, "Added " + filesToKeep.Count + " files from folder \"" + dir + "\"." + Environment.NewLine);
			List<FileInfo> filesToDelete = new List<FileInfo>();
			List<FileInfo> filesToSkip = new List<FileInfo>();
			filesToKeep.Sort((f1, f2) => f1.Name.CompareTo(f2.Name));

			//int m = 0;
			int num = filesToKeep.Count;
			for (int i=0; i<filesToKeep.Count; i++)
			{
				if (filesToSkip.Contains(filesToKeep[i]))
				{
					filesToSkip.Remove(filesToKeep[i]);
					continue;
				}
				if (worker.CancellationPending)
				{
					e.Cancel = true;
					return;
				}
				
				int posOfLastBSlash = filesToKeep[i].FullName.LastIndexOf("\\");
				int posOfFirstParen = filesToKeep[i].Name.IndexOf("(");
				if (posOfFirstParen == -1)
					posOfFirstParen = filesToKeep[i].Name.Length - 1;
				var gamePath = filesToKeep[i].FullName.Substring(0, posOfLastBSlash + posOfFirstParen);
				string gameName = filesToKeep[i].Name.Substring(0, posOfFirstParen);
				List<FileInfo> filesFromSameGame = new List<FileInfo>();
				for (int sgi=i; sgi<filesToKeep.Count; sgi++)
				{
					var fi = filesToKeep[sgi];
					if (!fi.Name.StartsWith(gameName.Substring(0, 1)))
						break;
					int pos1stParen = fi.Name.IndexOf("(");
					if (pos1stParen == -1)
						pos1stParen = fi.Name.Length - 1;

					if (posOfFirstParen == pos1stParen && fi.FullName.Substring(0, posOfLastBSlash + posOfFirstParen) == gamePath)
						filesFromSameGame.Add(fi);
				}

				if (filesFromSameGame.Count > 1)
					worker.ReportProgress((i * 100) / num, "Game: " + gameName + " - " + filesFromSameGame.Count + " files" + Environment.NewLine);

				int bestScore = -100;
				FileInfo fileToKeep = filesFromSameGame[0];
				foreach (var fi in filesFromSameGame)
				{
					int score = 0;
					if (fi.Name.Contains("[!]"))
						score += 2;
					if (fi.Name.Contains("(E)"))
						score += 10;
					if (fi.Name.Contains("(U)"))
						score += 11;
					if (fi.Name.Contains("(J)"))
						score -= 1;
					if (fi.Name.ToLower().Contains("(beta)"))
						score -= 10;
					if (fi.Name.Contains("[T+") || fi.Name.Contains("[T-"))
						score -= 4;
					if (fi.Name.Contains("[T+Eng") || fi.Name.Contains("[T-Eng"))
						score += 7;
					if (fi.Name.Contains("[T+Eng]") || fi.Name.Contains("[T-Eng]"))
						score += 1;
					if (fi.Name.ToLower().Contains("save"))
						score -= 5;
					//TODO: V1.0 vs V1.1 etc
					if (bestScore == -100 || score > bestScore)
					{
						bestScore = score;
						fileToKeep = fi;
					}
					if (filesFromSameGame.Count > 1)
						worker.ReportProgress((i * 100) / num, fi.Name + " (" + score + ")" + Environment.NewLine);
				}
				if (filesFromSameGame.Count > 1)
					worker.ReportProgress((i * 100) / num, "Keeping " + fileToKeep.Name + Environment.NewLine);
				filesToSkip.AddRange(filesFromSameGame);
				filesFromSameGame.Remove(fileToKeep);
				filesToDelete.AddRange(filesFromSameGame);
				worker.ReportProgress((i * 100) / num);
			}
			worker.ReportProgress(0);
			int i2 = 0;
			foreach (var f in filesToDelete)
			{
				if (checkBox2.Checked)
					worker.ReportProgress(i2 * 100 / filesToDelete.Count, "Would delete " + f.Name + Environment.NewLine);
				else
					f.Delete();
				worker.ReportProgress(i2 * 100 / filesToDelete.Count);
			}
		}

		private FileInfo[] GetFilesFromFolder(DirectoryInfo dir, bool recursive)
		{
			List<FileInfo> files = new List<FileInfo>();
			files.AddRange(dir.GetFiles());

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
	}
}
