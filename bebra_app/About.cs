using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace bebra_app
{

public class About : Form
{
	private IContainer components = null;

	private PictureBox pictureBox1;

	private Label label1;

	private LinkLabel linkLabel1;

	private Label label2;

	private Label label3;

	private Label labelLibraries;

	public About()
	{
		InitializeComponent();
	}

	private void About_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("https://" + linkLabel1.Text);
		Close();
	}

	private void label2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void label1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void label3_Click(object sender, EventArgs e)
	{
		Close();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(bebra_app.About));
		this.label1 = new System.Windows.Forms.Label();
		this.linkLabel1 = new System.Windows.Forms.LinkLabel();
		this.label2 = new System.Windows.Forms.Label();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.label3 = new System.Windows.Forms.Label();
		this.labelLibraries = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Arial", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.label1.Location = new System.Drawing.Point(12, 274);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(241, 24);
		this.label1.TabIndex = 1;
		this.label1.Text = "BEBRA converter 0.1.1";
		this.label1.Click += new System.EventHandler(this.label1_Click);
		this.linkLabel1.AutoSize = true;
		this.linkLabel1.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.linkLabel1.LinkColor = System.Drawing.Color.Snow;
		this.linkLabel1.Location = new System.Drawing.Point(315, 274);
		this.linkLabel1.Name = "linkLabel1";
		this.linkLabel1.Size = new System.Drawing.Size(133, 19);
		this.linkLabel1.TabIndex = 2;
		this.linkLabel1.TabStop = true;
		this.linkLabel1.Text = "andriilytvyn.pp.ua";
		this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.label2.Location = new System.Drawing.Point(14, 301);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(162, 16);
		this.label2.TabIndex = 3;
		this.label2.Text = "convert all your bebra now!";
		this.label2.Click += new System.EventHandler(this.label2_Click);
		this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
		this.pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		this.pictureBox1.Location = new System.Drawing.Point(0, 0);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(460, 259);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox1.TabIndex = 0;
		this.pictureBox1.TabStop = false;
		this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.label3.Location = new System.Drawing.Point(322, 300);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(126, 16);
		this.label3.TabIndex = 4;
		this.label3.Text = "© 2026 Andrii Lytvyn";
		this.label3.Click += new System.EventHandler(this.label3_Click);
		this.labelLibraries.AutoSize = true;
		this.labelLibraries.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.labelLibraries.ForeColor = System.Drawing.Color.Silver;
		this.labelLibraries.Location = new System.Drawing.Point(14, 327);
		this.labelLibraries.Name = "labelLibraries";
		this.labelLibraries.Size = new System.Drawing.Size(220, 56);
		this.labelLibraries.TabIndex = 5;
		this.labelLibraries.Text = "Libraries:\n• Magick.NET 15.1 (Apache-2.0)\n• NaturalSort.Extension 4.4 (MIT)\n• Ghostscript (AGPL-3.0)";
		this.labelLibraries.Click += new System.EventHandler(this.About_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
		base.ClientSize = new System.Drawing.Size(460, 400);
		base.ControlBox = false;
		base.Controls.Add(this.labelLibraries);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.linkLabel1);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.pictureBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "About";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "About";
		base.TopMost = true;
		base.Click += new System.EventHandler(this.About_Click);
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
}
