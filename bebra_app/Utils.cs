using System;
using ImageMagick;
using ImageMagick.Drawing;

namespace bebra_app;

public static class Utils
{
	public static double pxToMm(uint px, double dpi)
	{
		if (dpi <= 0.0)
		{
			dpi = 72.0;
		}
		return Math.Round((double)px * 25.4 / dpi);
	}

	public static int mmToPx(double mm, double dpi)
	{
		if (dpi <= 0.0)
		{
			dpi = 72.0;
		}
		return Math.Max(1, (int)Math.Floor(mm / 25.4 * dpi));
	}

	public static double ResolveDpi(Density density, Density fallback = null)
	{
		if (density != null)
		{
			double d = Math.Round(density.ChangeUnits(DensityUnit.PixelsPerInch).X, 0);
			if (d > 0.0)
			{
				return d;
			}
		}
		if (fallback != null)
		{
			double d = Math.Round(fallback.ChangeUnits(DensityUnit.PixelsPerInch).X, 0);
			if (d > 0.0)
			{
				return d;
			}
		}
		return 72.0;
	}

	public static int getPxThicknessByDpi(double dpi)
	{
		if (dpi < 600.0)
		{
			return 1;
		}
		if (dpi >= 600.0 && dpi < 900.0)
		{
			return 2;
		}
		return 3;
	}

	public static MagickColor KToRgb(float K)
	{
		int num = (int)(Quantum.Max * (1f - K));
		return new MagickColor(num, num, num);
	}

	public static void AddGrayCorners(IMagickImage<float> image, double dpi, decimal grayLevel)
	{
		int num = mmToPx(4.0, dpi);
		int pxThicknessByDpi = getPxThicknessByDpi(dpi);
		MagickColor color = new MagickColor(0f, 0f, 0f, (float)grayLevel * Quantum.Max, Quantum.Max);
		if (image.ColorSpace == ColorSpace.sRGB || image.ColorSpace == ColorSpace.Adobe98)
		{
			color = KToRgb((float)grayLevel);
		}
		Drawables drawables = new Drawables();
		drawables.StrokeColor(color).StrokeWidth(pxThicknessByDpi).FillColor(MagickColors.None)
			.DisableStrokeAntialias();
		drawables.Line(0.0, 0.0, num, 0.0).Line(0.0, 0.0, 0.0, num);
		drawables.Line(image.Width - num, 0.0, image.Width - 1, 0.0).Line(image.Width - 1, 0.0, image.Width - 1, num);
		drawables.Line(0.0, image.Height - num - 1, 0.0, image.Height).Line(0.0, image.Height - 1, num, image.Height - 1);
		drawables.Line(image.Width - num - 1, image.Height - 1, image.Width - 1, image.Height - 1).Line(image.Width - 1, image.Height - num - 1, image.Width - 1, image.Height - 1);
		drawables.Draw(image);
	}

	public static void AddGrayBorder(IMagickImage<float> image, double dpi, decimal grayLevel)
	{
		int pxThicknessByDpi = getPxThicknessByDpi(dpi);
		MagickColor color = new MagickColor(0f, 0f, 0f, (float)grayLevel * Quantum.Max, Quantum.Max);
		if (image.ColorSpace == ColorSpace.sRGB || image.ColorSpace == ColorSpace.Adobe98)
		{
			color = KToRgb((float)grayLevel);
		}
		Drawables drawables = new Drawables();
		drawables.StrokeColor(color).StrokeWidth(pxThicknessByDpi).FillColor(MagickColors.None)
			.DisableStrokeAntialias()
			.Rectangle(0.0, 0.0, image.Width - 1, image.Height - 1);
		drawables.Draw(image);
	}
}
