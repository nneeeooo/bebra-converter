using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageMagick;
using ImageMagick.Formats;
using NaturalSort.Extension;
using bebra_app.Properties;

namespace bebra_app
{

public class Form1 : Form
{
	private List<ImageEntry> Entries;

	private bool bullshitLock;

	private readonly string formTitle = "BEBRA converter 0.1.1";

	private readonly string[] supportedFormats = new string[8] { ".tiff", ".tif", ".png", ".jpeg", ".jpg", ".bmp", ".pdf", ".webp" };

	private readonly Percentage memPercentage = new Percentage(95);

	private IContainer components = null;

	private ListBox listBoxEntries;

	private ComboBox comboBoxDensity;

	private RichTextBox richTextBox1;

	private Button buttonRun;

	private Button buttonMoreInfo;

	private Button buttonClear;

	private Button buttonBulkRun;

	private NumericUpDown numericUpDownCount;

	private CheckBox checkBoxCreateFolder;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel toolStripStatusLabel1;

	private RadioButton radioButton1;

	private RadioButton radioButton2;

	private RadioButton radioButton3;

	private NumericUpDown numericUpDownGrayLevel;

	private Button buttonAbout;

	private CheckBox checkBoxTransparency;

	private CheckBox checkBoxRenameOnly;

	private PictureBox pictureBox1;

	private Label labelCount;

	private Label labelDpi;

	private Label labelGray;

	private Label labelMarks;

	public Form1()
	{
		InitializeComponent();
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		Entries = new List<ImageEntry>();
		ResourceLimits.LimitMemory(memPercentage);
		Text = formTitle;
	}

	private void Form1_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			foreach (string item in new List<string>((string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false)))
			{
				if (!supportedFormats.Contains(Path.GetExtension(item).ToLower()))
				{
					e.Effect = DragDropEffects.None;
				}
				else
				{
					e.Effect = DragDropEffects.Copy;
				}
			}
			return;
		}
		e.Effect = DragDropEffects.None;
	}

	private void Form1_DragDrop(object sender, DragEventArgs e)
	{
		foreach (string item in new List<string>((string[])e.Data.GetData(DataFormats.FileDrop, autoConvert: false)))
		{
			if (supportedFormats.Contains(Path.GetExtension(item).ToLower()) && !listBoxEntries.Items.Contains(Path.GetFileName(item)))
			{
				MagickImageInfo magickImageInfo = new MagickImageInfo(item);
				Entries.Add(new ImageEntry
				{
					Path = item,
					Color = magickImageInfo.ColorSpace,
					Density = magickImageInfo.Density,
					Count = 1,
					AddCorners = false,
					AddBorder = false,
					GrayLevel = 0.8f,
					Transparency = false
				});
			}
		}
		Entries = Entries.OrderBy((ImageEntry x) => Path.GetFileName(x.Path), StringComparison.OrdinalIgnoreCase.WithNaturalSort()).ToList();
		listBoxEntries.Items.Clear();
		ListBox.ObjectCollection items = listBoxEntries.Items;
		object[] items2 = Entries.Select((ImageEntry x) => Path.GetFileName(x.Path)).ToArray();
		items.AddRange(items2);
		buttonBulkRun.Enabled = true;
		buttonClear.Enabled = true;
		checkBoxCreateFolder.Enabled = true;
		checkBoxRenameOnly.Enabled = true;
	}

	private void listBoxEntries_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listBoxEntries.Items.Count == 0)
		{
			buttonRun.Enabled = false;
		}
		else if (listBoxEntries.SelectedItems.Count != 0)
		{
			radioButton1.Enabled = true;
			radioButton2.Enabled = true;
			radioButton3.Enabled = true;
			numericUpDownGrayLevel.Enabled = true;
			numericUpDownCount.Enabled = true;
			comboBoxDensity.Enabled = true;
			bullshitLock = true;
			richTextBox1.Text = GetMagickInfo(Entries[listBoxEntries.SelectedIndex].Path);
			comboBoxDensity.Text = Math.Round(Entries[listBoxEntries.SelectedIndex].Density.X).ToString();
			numericUpDownCount.Value = Entries[listBoxEntries.SelectedIndex].Count;
			radioButton1.Checked = Entries[listBoxEntries.SelectedIndex].AddCorners;
			radioButton2.Checked = Entries[listBoxEntries.SelectedIndex].AddBorder;
			radioButton3.Checked = !Entries[listBoxEntries.SelectedIndex].AddCorners && !Entries[listBoxEntries.SelectedIndex].AddBorder;
			numericUpDownGrayLevel.Value = (decimal)Entries[listBoxEntries.SelectedIndex].GrayLevel;
			checkBoxTransparency.Checked = Entries[listBoxEntries.SelectedIndex].Transparency;
			bullshitLock = false;
			buttonRun.Enabled = true;
			buttonMoreInfo.Enabled = true;
			buttonClear.Enabled = true;
			checkBoxTransparency.Enabled = true;
			checkBoxCreateFolder.Enabled = true;
		}
	}

	private void disableControl()
	{
		buttonRun.Enabled = false;
		if (listBoxEntries.Items.Count == 0)
		{
			buttonBulkRun.Enabled = false;
			buttonClear.Enabled = false;
		}
		buttonAbout.Enabled = false;
		buttonMoreInfo.Enabled = false;
		radioButton1.Enabled = false;
		radioButton2.Enabled = false;
		radioButton3.Enabled = false;
		comboBoxDensity.Enabled = false;
		numericUpDownCount.Enabled = false;
		numericUpDownGrayLevel.Enabled = false;
		checkBoxCreateFolder.Enabled = false;
		checkBoxTransparency.Enabled = false;
		checkBoxRenameOnly.Enabled = false;
	}

	private void enableControl()
	{
		if (listBoxEntries.SelectedItems.Count > 0)
		{
			buttonRun.Enabled = true;
		}
		else
		{
			buttonBulkRun.Enabled = false;
		}
		if (listBoxEntries.Items.Count > 0)
		{
			buttonClear.Enabled = true;
			buttonBulkRun.Enabled = true;
		}
		buttonAbout.Enabled = true;
		buttonMoreInfo.Enabled = true;
		radioButton1.Enabled = true;
		radioButton2.Enabled = true;
		radioButton3.Enabled = true;
		comboBoxDensity.Enabled = true;
		numericUpDownCount.Enabled = true;
		numericUpDownGrayLevel.Enabled = true;
		checkBoxCreateFolder.Enabled = true;
		checkBoxTransparency.Enabled = true;
		checkBoxRenameOnly.Enabled = true;
	}

	internal static string BuildOutputPath(string ogPath, double widthMm, double heightMm, int count, bool createFolder, string extension, bool renameOnly = false, bool multipagePdf = false, int pageNum = 0)
	{
		string dir = Path.GetDirectoryName(ogPath);
		string outDir = createFolder ? Path.Combine(dir, "druk") : dir;
		if (createFolder)
		{
			Directory.CreateDirectory(outDir);
		}
		string name = Path.GetFileNameWithoutExtension(ogPath);
		string dims = $"{widthMm}x{heightMm}";
		bool hasDims = name.Contains($"{widthMm}х{heightMm}") || name.Contains(dims);
		bool needsPrefix = (!createFolder && renameOnly) || hasDims;
		string prefix = (needsPrefix && !name.Contains("print_")) ? "print_" : "";
		string pagePart = multipagePdf ? $"_{pageNum}" : "";
		string dimPart = hasDims ? "" : ("_" + dims);
		string countPart = (count > 1) ? $"_{count}sht" : "";
		return Path.Combine(outDir, prefix + name + pagePart + dimPart + countPart + extension);
	}

	internal static void ApplyPrepress(IMagickImage<float> image, ImageEntry entry, bool allowTransparency, bool resample)
	{
		if (entry.Transparency && allowTransparency)
		{
			image.Alpha(AlphaAction.Set);
			image.Alpha(AlphaAction.OffIfOpaque);
		}
		else
		{
			image.Alpha(AlphaAction.Off);
		}
		image.Settings.Format = MagickFormat.Tif;
		image.Settings.Compression = CompressionMethod.LZW;
		if (resample && entry.Density.X > 0.0 && image.Density.X != entry.Density.X)
		{
			image.Resample(entry.Density.X, entry.Density.Y);
		}
		if (entry.Density.X > 0.0)
		{
			image.Density = entry.Density;
		}
		double dpi = Utils.ResolveDpi(image.Density, entry.Density);
		if (entry.AddCorners)
		{
			Utils.AddGrayCorners(image, dpi, (decimal)entry.GrayLevel);
		}
		if (entry.AddBorder)
		{
			Utils.AddGrayBorder(image, dpi, (decimal)entry.GrayLevel);
		}
	}

	private static async Task saveImageAsync(IMagickImage image, ImageEntry entry, bool createFolder, bool multipagePdf = false, int pageNum = 0)
	{
		double dpi = Utils.ResolveDpi(image.Density, entry.Density);
		double w = Utils.pxToMm(image.Width, dpi);
		double h = Utils.pxToMm(image.Height, dpi);
		string fileName = BuildOutputPath(entry.Path, w, h, entry.Count, createFolder, ".tif", multipagePdf: multipagePdf, pageNum: pageNum);
		TiffWriteDefines defines = new TiffWriteDefines
		{
			WriteLayers = false
		};
		await image.WriteAsync(fileName, defines).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static async Task<bool> handleTiffAsync(ImageEntry entry, bool createFolder)
	{
		using (MagickImageCollection layers = new MagickImageCollection(entry.Path))
		{
			if (layers.Count > 1)
			{
				return true;
			}
			IMagickImage<float> image = layers[0];
			ApplyPrepress(image, entry, allowTransparency: true, resample: true);
			await saveImageAsync(image, entry, createFolder).ConfigureAwait(continueOnCapturedContext: false);
			return false;
		}
	}

	private static async Task handlePdfAsync(ImageEntry entry, bool createFolder)
	{
		MagickReadSettings readSettings = new MagickReadSettings
		{
			Depth = 8u,
			Density = entry.Density,
			Defines = new PdfReadDefines
			{
				UseTrimBox = true,
				UseCropBox = true
			}
		};
		using (MagickImageCollection layers = new MagickImageCollection(entry.Path, readSettings))
		{
			bool multipagePdf = layers.Count > 1;
			for (int i = 0; i < layers.Count; i++)
			{
				IMagickImage<float> item = layers[i];
				ApplyPrepress(item, entry, allowTransparency: true, resample: false);
				await saveImageAsync(item, entry, createFolder, multipagePdf, i + 1).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static async Task handleRasterAsync(ImageEntry entry, bool createFolder)
	{
		using (MagickImage image = new MagickImage(entry.Path))
		{
			bool allowTransparency = image.Format == MagickFormat.Png || image.Format == MagickFormat.WebP;
			ApplyPrepress(image, entry, allowTransparency, resample: true);
			await saveImageAsync(image, entry, createFolder).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private List<ImageEntry> GetSelectedEntries()
	{
		return (from int i in listBoxEntries.SelectedIndices
			select Entries[i]).ToList();
	}

	internal static void handleRenameOnly(ImageEntry item, bool createFolder)
	{
		MagickImageInfo magickImageInfo = new MagickImageInfo(item.Path);
		double dpi = Utils.ResolveDpi(magickImageInfo.Density, item.Density);
		double w = Utils.pxToMm(magickImageInfo.Width, dpi);
		double h = Utils.pxToMm(magickImageInfo.Height, dpi);
		string destFileName = BuildOutputPath(item.Path, w, h, item.Count, createFolder, Path.GetExtension(item.Path), renameOnly: true);
		File.Copy(item.Path, destFileName, overwrite: true);
	}

	private async Task RunEntriesAsync(IList<ImageEntry> items, bool showProgress)
	{
		bool renameOnly = checkBoxRenameOnly.Checked;
		bool createFolder = checkBoxCreateFolder.Checked;
		disableControl();
		Text = "Working...";
		try
		{
			for (int i = 0; i < items.Count; i++)
			{
				ImageEntry item = items[i];
				if (!File.Exists(item.Path))
				{
					MessageBox.Show("File \"" + Path.GetFileName(item.Path) + "\" not found\nSeems you moved or deleted it before running an operation...\ndumbass");
					return;
				}
				if (showProgress)
				{
					toolStripStatusLabel1.Text = $"[{i + 1}/{items.Count}] {Path.GetFileName(item.Path)}";
				}
				if (renameOnly)
				{
					await Task.Run(() => handleRenameOnly(item, createFolder));
					continue;
				}
				bool needsFlatten = await Task.Run(async delegate
				{
					MagickImageInfo fileInfo = new MagickImageInfo(item.Path);
					if (fileInfo.Format == MagickFormat.Tif || fileInfo.Format == MagickFormat.Tiff)
					{
						return await handleTiffAsync(item, createFolder).ConfigureAwait(continueOnCapturedContext: false);
					}
					if (fileInfo.Format == MagickFormat.Pdf || fileInfo.Format == MagickFormat.Ai)
					{
						await handlePdfAsync(item, createFolder).ConfigureAwait(continueOnCapturedContext: false);
					}
					else if (fileInfo.Format == MagickFormat.Jpeg || fileInfo.Format == MagickFormat.Jpg || fileInfo.Format == MagickFormat.Png || fileInfo.Format == MagickFormat.WebP || fileInfo.Format == MagickFormat.Bmp)
					{
						await handleRasterAsync(item, createFolder).ConfigureAwait(continueOnCapturedContext: false);
					}
					return false;
				});
				if (needsFlatten)
				{
					MessageBox.Show("TIFF contains multiple layers\nFlatten using Photoshop and reupload");
					return;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
		finally
		{
			toolStripStatusLabel1.Text = "";
			enableControl();
			listBoxEntries.Focus();
			Text = formTitle;
		}
	}

	private async void buttonRun_ClickAsync(object sender, EventArgs e)
	{
		await RunEntriesAsync(GetSelectedEntries(), showProgress: false);
	}

	private async void buttonBulkRun_ClickAsync(object sender, EventArgs e)
	{
		if (listBoxEntries.Items.Count == 0)
		{
			return;
		}
		await RunEntriesAsync(Entries, showProgress: true);
	}

	private string GetMagickInfo(string path)
	{
		if (!File.Exists(path))
		{
			return "File missing";
		}
		MagickImageInfo magickImageInfo = new MagickImageInfo(path);
		double num = Utils.ResolveDpi(magickImageInfo.Density);
		double num2 = Utils.pxToMm(magickImageInfo.Width, num);
		double num3 = Utils.pxToMm(magickImageInfo.Height, num);
		return $"       size: {num2}x{num3}мм\n" + $"      color: {magickImageInfo.ColorSpace}\n" + $"        dpi: {num}\n" + $"compression: {magickImageInfo.Compression}\n" + $"     format: {magickImageInfo.Format}\n";
	}

	private void buttonMoreInfo_Click(object sender, EventArgs e)
	{
		if (Entries.Count == 0)
		{
			return;
		}
		disableControl();
		richTextBox1.Text = GetMagickInfo(Entries[listBoxEntries.SelectedIndex].Path);
		using (MagickImageCollection magickImageCollection = new MagickImageCollection(Entries[listBoxEntries.SelectedIndex].Path))
		{
			using MagickImage magickImage = (MagickImage)magickImageCollection[0];
			RichTextBox richTextBox = richTextBox1;
			richTextBox.Text = richTextBox.Text + "    profile: " + ((magickImage.GetColorProfile() == null) ? "none" : magickImage.GetColorProfile().Description) + "\n";
			if (magickImageCollection.Count > 1)
			{
				richTextBox1.Text += string.Format("     layers: {0} {1}", magickImageCollection.Count, (magickImageCollection.Count > 1) ? "[NEEDS FLATTENING]" : "\n");
			}
		}
		enableControl();
		listBoxEntries.Focus();
	}

	private void numericUpDownCount_ValueChanged(object sender, EventArgs e)
	{
		if (bullshitLock || listBoxEntries.Items.Count == 0)
		{
			return;
		}
		foreach (ImageEntry selectedEntry in GetSelectedEntries())
		{
			selectedEntry.Count = (int)numericUpDownCount.Value;
		}
		listBoxEntries.Focus();
	}

	private void buttonClear_Click(object sender, EventArgs e)
	{
		Entries.Clear();
		listBoxEntries.Items.Clear();
		richTextBox1.Clear();
		disableControl();
		comboBoxDensity.SelectedIndex = 0;
		numericUpDownCount.Value = 1m;
		toolStripStatusLabel1.Text = "";
		listBoxEntries.Focus();
	}

	private void radioButton1_CheckedChanged(object sender, EventArgs e)
	{
		if (bullshitLock || Entries.Count == 0 || listBoxEntries.SelectedItems.Count == 0 || !radioButton1.Checked)
		{
			return;
		}
		foreach (ImageEntry selectedEntry in GetSelectedEntries())
		{
			selectedEntry.AddCorners = true;
			selectedEntry.AddBorder = false;
		}
		listBoxEntries.Focus();
	}

	private void radioButton2_CheckedChanged(object sender, EventArgs e)
	{
		if (bullshitLock || Entries.Count == 0 || listBoxEntries.SelectedItems.Count == 0 || !radioButton2.Checked)
		{
			return;
		}
		foreach (ImageEntry selectedEntry in GetSelectedEntries())
		{
			selectedEntry.AddCorners = false;
			selectedEntry.AddBorder = true;
		}
		listBoxEntries.Focus();
	}

	private void radioButton3_CheckedChanged(object sender, EventArgs e)
	{
		if (bullshitLock || Entries.Count == 0 || listBoxEntries.SelectedItems.Count == 0 || !radioButton3.Checked)
		{
			return;
		}
		foreach (ImageEntry selectedEntry in GetSelectedEntries())
		{
			selectedEntry.AddCorners = false;
			selectedEntry.AddBorder = false;
		}
		listBoxEntries.Focus();
	}

	private void checkBoxCreateFolder_CheckedChanged(object sender, EventArgs e)
	{
		listBoxEntries.Focus();
	}

	private void buttonInfo_Click(object sender, EventArgs e)
	{
		new About().ShowDialog(this);
	}

	private void listBoxEntries_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Delete)
		{
			return;
		}
		foreach (int item in from c in listBoxEntries.SelectedIndices.Cast<int>().ToList()
			orderby c descending
			select c)
		{
			listBoxEntries.Items.RemoveAt(item);
			Entries.RemoveAt(item);
		}
		disableControl();
		richTextBox1.Clear();
	}

	private void comboBoxDensity_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (bullshitLock || Entries.Count == 0 || listBoxEntries.SelectedItems.Count == 0)
		{
			return;
		}
		try
		{
			foreach (ImageEntry selectedEntry in GetSelectedEntries())
			{
				selectedEntry.Density = new Density(double.Parse(comboBoxDensity.Text), DensityUnit.PixelsPerInch);
			}
		}
		catch
		{
			return;
		}
		listBoxEntries.Focus();
	}

	private void numericUpDownGrayLevel_ValueChanged(object sender, EventArgs e)
	{
		if (bullshitLock || Entries.Count == 0 || listBoxEntries.SelectedItems.Count == 0)
		{
			return;
		}
		foreach (ImageEntry selectedEntry in GetSelectedEntries())
		{
			selectedEntry.GrayLevel = (float)numericUpDownGrayLevel.Value;
		}
		listBoxEntries.Focus();
	}

	private void checkBoxAlpha_CheckedChanged(object sender, EventArgs e)
	{
		if (bullshitLock || Entries.Count == 0 || listBoxEntries.SelectedItems.Count == 0)
		{
			return;
		}
		foreach (ImageEntry selectedEntry in GetSelectedEntries())
		{
			selectedEntry.Transparency = checkBoxTransparency.Checked;
		}
	}

	private void listBoxEntries_MouseDown(object sender, MouseEventArgs e)
	{
		if (listBoxEntries.IndexFromPoint(e.Location) == -1)
		{
			listBoxEntries.ClearSelected();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(bebra_app.Form1));
		this.listBoxEntries = new System.Windows.Forms.ListBox();
		this.comboBoxDensity = new System.Windows.Forms.ComboBox();
		this.richTextBox1 = new System.Windows.Forms.RichTextBox();
		this.numericUpDownCount = new System.Windows.Forms.NumericUpDown();
		this.checkBoxCreateFolder = new System.Windows.Forms.CheckBox();
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.radioButton1 = new System.Windows.Forms.RadioButton();
		this.radioButton2 = new System.Windows.Forms.RadioButton();
		this.radioButton3 = new System.Windows.Forms.RadioButton();
		this.buttonBulkRun = new System.Windows.Forms.Button();
		this.buttonClear = new System.Windows.Forms.Button();
		this.buttonMoreInfo = new System.Windows.Forms.Button();
		this.buttonRun = new System.Windows.Forms.Button();
		this.numericUpDownGrayLevel = new System.Windows.Forms.NumericUpDown();
		this.buttonAbout = new System.Windows.Forms.Button();
		this.checkBoxTransparency = new System.Windows.Forms.CheckBox();
		this.checkBoxRenameOnly = new System.Windows.Forms.CheckBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.labelCount = new System.Windows.Forms.Label();
		this.labelDpi = new System.Windows.Forms.Label();
		this.labelGray = new System.Windows.Forms.Label();
		this.labelMarks = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.numericUpDownCount).BeginInit();
		this.statusStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDownGrayLevel).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.listBoxEntries.FormattingEnabled = true;
		this.listBoxEntries.HorizontalScrollbar = true;
		this.listBoxEntries.Location = new System.Drawing.Point(3, 47);
		this.listBoxEntries.Name = "listBoxEntries";
		this.listBoxEntries.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		this.listBoxEntries.Size = new System.Drawing.Size(400, 303);
		this.listBoxEntries.TabIndex = 0;
		this.listBoxEntries.SelectedIndexChanged += new System.EventHandler(this.listBoxEntries_SelectedIndexChanged);
		this.listBoxEntries.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listBoxEntries_KeyDown);
		this.listBoxEntries.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBoxEntries_MouseDown);
		this.comboBoxDensity.Enabled = false;
		this.comboBoxDensity.FormattingEnabled = true;
		this.comboBoxDensity.Items.AddRange(new object[5] { "300", "150", "100", "72", "50" });
		this.comboBoxDensity.Location = new System.Drawing.Point(53, 20);
		this.comboBoxDensity.MaxLength = 3;
		this.comboBoxDensity.Name = "comboBoxDensity";
		this.comboBoxDensity.Size = new System.Drawing.Size(44, 21);
		this.comboBoxDensity.TabIndex = 2;
		this.comboBoxDensity.Text = "300";
		this.comboBoxDensity.SelectedIndexChanged += new System.EventHandler(this.comboBoxDensity_SelectedIndexChanged);
		this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.richTextBox1.Font = new System.Drawing.Font("Consolas", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.richTextBox1.Location = new System.Drawing.Point(127, 379);
		this.richTextBox1.Name = "richTextBox1";
		this.richTextBox1.ReadOnly = true;
		this.richTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.richTextBox1.Size = new System.Drawing.Size(276, 118);
		this.richTextBox1.TabIndex = 5;
		this.richTextBox1.Text = "";
		this.numericUpDownCount.Enabled = false;
		this.numericUpDownCount.Location = new System.Drawing.Point(5, 21);
		this.numericUpDownCount.Maximum = new decimal(new int[4] { 500, 0, 0, 0 });
		this.numericUpDownCount.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numericUpDownCount.Name = "numericUpDownCount";
		this.numericUpDownCount.Size = new System.Drawing.Size(42, 20);
		this.numericUpDownCount.TabIndex = 11;
		this.numericUpDownCount.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numericUpDownCount.ValueChanged += new System.EventHandler(this.numericUpDownCount_ValueChanged);
		this.checkBoxCreateFolder.AutoSize = true;
		this.checkBoxCreateFolder.Enabled = false;
		this.checkBoxCreateFolder.Location = new System.Drawing.Point(102, 356);
		this.checkBoxCreateFolder.Name = "checkBoxCreateFolder";
		this.checkBoxCreateFolder.Size = new System.Drawing.Size(89, 17);
		this.checkBoxCreateFolder.TabIndex = 12;
		this.checkBoxCreateFolder.Text = "Create Folder";
		this.checkBoxCreateFolder.UseVisualStyleBackColor = true;
		this.checkBoxCreateFolder.CheckedChanged += new System.EventHandler(this.checkBoxCreateFolder_CheckedChanged);
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.toolStripStatusLabel1 });
		this.statusStrip1.Location = new System.Drawing.Point(0, 538);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(406, 22);
		this.statusStrip1.SizingGrip = false;
		this.statusStrip1.TabIndex = 13;
		this.toolStripStatusLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		this.toolStripStatusLabel1.Size = new System.Drawing.Size(391, 17);
		this.toolStripStatusLabel1.Spring = true;
		this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.radioButton1.AutoSize = true;
		this.radioButton1.Enabled = false;
		this.radioButton1.Location = new System.Drawing.Point(212, 22);
		this.radioButton1.Name = "radioButton1";
		this.radioButton1.Size = new System.Drawing.Size(60, 17);
		this.radioButton1.TabIndex = 14;
		this.radioButton1.Text = "corners";
		this.radioButton1.UseVisualStyleBackColor = true;
		this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
		this.radioButton2.AutoSize = true;
		this.radioButton2.Enabled = false;
		this.radioButton2.Location = new System.Drawing.Point(151, 22);
		this.radioButton2.Name = "radioButton2";
		this.radioButton2.Size = new System.Drawing.Size(55, 17);
		this.radioButton2.TabIndex = 15;
		this.radioButton2.Text = "border";
		this.radioButton2.UseVisualStyleBackColor = true;
		this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
		this.radioButton3.AutoSize = true;
		this.radioButton3.Checked = true;
		this.radioButton3.Enabled = false;
		this.radioButton3.Location = new System.Drawing.Point(278, 22);
		this.radioButton3.Name = "radioButton3";
		this.radioButton3.Size = new System.Drawing.Size(49, 17);
		this.radioButton3.TabIndex = 16;
		this.radioButton3.TabStop = true;
		this.radioButton3.Text = "none";
		this.radioButton3.UseVisualStyleBackColor = true;
		this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
		this.buttonBulkRun.Enabled = false;
		this.buttonBulkRun.Image = bebra_app.Properties.Resources.cryptui_dll_14_3420_0;
		this.buttonBulkRun.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.buttonBulkRun.Location = new System.Drawing.Point(225, 501);
		this.buttonBulkRun.Name = "buttonBulkRun";
		this.buttonBulkRun.Size = new System.Drawing.Size(95, 32);
		this.buttonBulkRun.TabIndex = 9;
		this.buttonBulkRun.Text = " Bulk Run";
		this.buttonBulkRun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.buttonBulkRun.UseVisualStyleBackColor = true;
		this.buttonBulkRun.Click += new System.EventHandler(this.buttonBulkRun_ClickAsync);
		this.buttonClear.Enabled = false;
		this.buttonClear.Image = bebra_app.Properties.Resources.shell32_dll_14_192_1;
		this.buttonClear.Location = new System.Drawing.Point(41, 501);
		this.buttonClear.Name = "buttonClear";
		this.buttonClear.Size = new System.Drawing.Size(80, 32);
		this.buttonClear.TabIndex = 8;
		this.buttonClear.Text = " Clear";
		this.buttonClear.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.buttonClear.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.buttonClear.UseVisualStyleBackColor = true;
		this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
		this.buttonMoreInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.buttonMoreInfo.Enabled = false;
		this.buttonMoreInfo.Image = bebra_app.Properties.Resources.dataclen_dll_14_2000;
		this.buttonMoreInfo.Location = new System.Drawing.Point(124, 501);
		this.buttonMoreInfo.Name = "buttonMoreInfo";
		this.buttonMoreInfo.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this.buttonMoreInfo.Size = new System.Drawing.Size(98, 32);
		this.buttonMoreInfo.TabIndex = 7;
		this.buttonMoreInfo.Text = "More Info";
		this.buttonMoreInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.buttonMoreInfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.buttonMoreInfo.UseVisualStyleBackColor = true;
		this.buttonMoreInfo.Click += new System.EventHandler(this.buttonMoreInfo_Click);
		this.buttonRun.Enabled = false;
		this.buttonRun.Image = bebra_app.Properties.Resources.ieakui_dll_14_801_0;
		this.buttonRun.Location = new System.Drawing.Point(322, 501);
		this.buttonRun.Name = "buttonRun";
		this.buttonRun.Size = new System.Drawing.Size(81, 32);
		this.buttonRun.TabIndex = 6;
		this.buttonRun.Text = " Run";
		this.buttonRun.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.buttonRun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.buttonRun.UseVisualStyleBackColor = true;
		this.buttonRun.Click += new System.EventHandler(this.buttonRun_ClickAsync);
		this.numericUpDownGrayLevel.DecimalPlaces = 1;
		this.numericUpDownGrayLevel.Enabled = false;
		this.numericUpDownGrayLevel.Increment = new decimal(new int[4] { 1, 0, 0, 65536 });
		this.numericUpDownGrayLevel.Location = new System.Drawing.Point(103, 21);
		this.numericUpDownGrayLevel.Maximum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numericUpDownGrayLevel.Minimum = new decimal(new int[4] { 1, 0, 0, 65536 });
		this.numericUpDownGrayLevel.Name = "numericUpDownGrayLevel";
		this.numericUpDownGrayLevel.ReadOnly = true;
		this.numericUpDownGrayLevel.Size = new System.Drawing.Size(42, 20);
		this.numericUpDownGrayLevel.TabIndex = 19;
		this.numericUpDownGrayLevel.Value = new decimal(new int[4] { 8, 0, 0, 65536 });
		this.numericUpDownGrayLevel.ValueChanged += new System.EventHandler(this.numericUpDownGrayLevel_ValueChanged);
		this.buttonAbout.Image = (System.Drawing.Image)resources.GetObject("buttonAbout.Image");
		this.buttonAbout.Location = new System.Drawing.Point(5, 501);
		this.buttonAbout.Name = "buttonAbout";
		this.buttonAbout.Size = new System.Drawing.Size(33, 32);
		this.buttonAbout.TabIndex = 21;
		this.buttonAbout.UseVisualStyleBackColor = true;
		this.buttonAbout.Click += new System.EventHandler(this.buttonInfo_Click);
		this.checkBoxTransparency.AutoSize = true;
		this.checkBoxTransparency.Enabled = false;
		this.checkBoxTransparency.Location = new System.Drawing.Point(5, 356);
		this.checkBoxTransparency.Name = "checkBoxTransparency";
		this.checkBoxTransparency.Size = new System.Drawing.Size(91, 17);
		this.checkBoxTransparency.TabIndex = 22;
		this.checkBoxTransparency.Text = "Transparency";
		this.checkBoxTransparency.UseVisualStyleBackColor = true;
		this.checkBoxTransparency.CheckedChanged += new System.EventHandler(this.checkBoxAlpha_CheckedChanged);
		this.checkBoxRenameOnly.AutoSize = true;
		this.checkBoxRenameOnly.Enabled = false;
		this.checkBoxRenameOnly.Location = new System.Drawing.Point(313, 356);
		this.checkBoxRenameOnly.Name = "checkBoxRenameOnly";
		this.checkBoxRenameOnly.Size = new System.Drawing.Size(90, 17);
		this.checkBoxRenameOnly.TabIndex = 23;
		this.checkBoxRenameOnly.Text = "Rename Only";
		this.checkBoxRenameOnly.UseVisualStyleBackColor = true;
		this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
		this.pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		this.pictureBox1.Location = new System.Drawing.Point(5, 379);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(116, 118);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox1.TabIndex = 24;
		this.pictureBox1.TabStop = false;
		this.labelCount.AutoSize = true;
		this.labelCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.25f);
		this.labelCount.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this.labelCount.Location = new System.Drawing.Point(5, 3);
		this.labelCount.Name = "labelCount";
		this.labelCount.Size = new System.Drawing.Size(34, 13);
		this.labelCount.TabIndex = 25;
		this.labelCount.Text = "Count";
		this.labelDpi.AutoSize = true;
		this.labelDpi.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.25f);
		this.labelDpi.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this.labelDpi.Location = new System.Drawing.Point(53, 3);
		this.labelDpi.Name = "labelDpi";
		this.labelDpi.Size = new System.Drawing.Size(24, 13);
		this.labelDpi.TabIndex = 26;
		this.labelDpi.Text = "DPI";
		this.labelGray.AutoSize = true;
		this.labelGray.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.25f);
		this.labelGray.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this.labelGray.Location = new System.Drawing.Point(103, 3);
		this.labelGray.Name = "labelGray";
		this.labelGray.Size = new System.Drawing.Size(28, 13);
		this.labelGray.TabIndex = 27;
		this.labelGray.Text = "Gray";
		this.labelMarks.AutoSize = true;
		this.labelMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.25f);
		this.labelMarks.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this.labelMarks.Location = new System.Drawing.Point(151, 3);
		this.labelMarks.Name = "labelMarks";
		this.labelMarks.Size = new System.Drawing.Size(52, 13);
		this.labelMarks.TabIndex = 28;
		this.labelMarks.Text = "Cut marks";
		this.AllowDrop = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(406, 560);
		base.Controls.Add(this.labelMarks);
		base.Controls.Add(this.labelGray);
		base.Controls.Add(this.labelDpi);
		base.Controls.Add(this.labelCount);
		base.Controls.Add(this.pictureBox1);
		base.Controls.Add(this.checkBoxRenameOnly);
		base.Controls.Add(this.checkBoxTransparency);
		base.Controls.Add(this.buttonAbout);
		base.Controls.Add(this.numericUpDownGrayLevel);
		base.Controls.Add(this.radioButton3);
		base.Controls.Add(this.radioButton1);
		base.Controls.Add(this.radioButton2);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.checkBoxCreateFolder);
		base.Controls.Add(this.numericUpDownCount);
		base.Controls.Add(this.buttonBulkRun);
		base.Controls.Add(this.buttonClear);
		base.Controls.Add(this.buttonMoreInfo);
		base.Controls.Add(this.buttonRun);
		base.Controls.Add(this.richTextBox1);
		base.Controls.Add(this.comboBoxDensity);
		base.Controls.Add(this.listBoxEntries);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Form1";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "BEBRA converter 0.1.1";
		base.Load += new System.EventHandler(this.Form1_Load);
		base.DragDrop += new System.Windows.Forms.DragEventHandler(this.Form1_DragDrop);
		base.DragEnter += new System.Windows.Forms.DragEventHandler(this.Form1_DragEnter);
		((System.ComponentModel.ISupportInitialize)this.numericUpDownCount).EndInit();
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDownGrayLevel).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
}
