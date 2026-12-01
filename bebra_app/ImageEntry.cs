using ImageMagick;

namespace bebra_app;

internal class ImageEntry
{
	public string Path { get; set; }

	public ColorSpace Color { get; set; }

	public Density Density { get; set; }

	public int Count { get; set; }

	public bool AddCorners { get; set; }

	public bool AddBorder { get; set; }

	public float GrayLevel { get; set; }

	public bool Transparency { get; set; }
}
