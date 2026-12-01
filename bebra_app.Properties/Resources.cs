using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace bebra_app.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static ResourceManager ResourceManager
		{
			get
			{
				if (resourceMan == null)
				{
					resourceMan = new ResourceManager("bebra_app.Properties.Resources", typeof(Resources).Assembly);
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		public static Bitmap cryptui_dll_14_3420_0
		{
			get
			{
				return (Bitmap)ResourceManager.GetObject("cryptui.dll_14_3420-0", resourceCulture);
			}
		}

		public static Bitmap dataclen_dll_14_2000
		{
			get
			{
				return (Bitmap)ResourceManager.GetObject("dataclen.dll_14_2000", resourceCulture);
			}
		}

		public static Bitmap ieakui_dll_14_801_0
		{
			get
			{
				return (Bitmap)ResourceManager.GetObject("ieakui.dll_14_801-0", resourceCulture);
			}
		}

		public static string Moderniz
		{
			get
			{
				return ResourceManager.GetString("Moderniz", resourceCulture);
			}
		}

		public static Bitmap shell32_dll_14_192_1
		{
			get
			{
				return (Bitmap)ResourceManager.GetObject("shell32.dll_14_192-1", resourceCulture);
			}
		}

		internal Resources()
		{
		}
	}
}
