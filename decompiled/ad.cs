using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using CarScannerMaui;
using CarScannerMaui.Common;
using CarScannerMaui.DTC.VagDTC;
using CarScannerMaui.PlatformAdapters;

[BabelRename]
internal class ad
{
	private static bool ProvideAnyOtherFoundProject = true;

	private static List<ac> microContainers = null;

	private static List<VagProject> projects = null;

	public static List<string> a(int VagCode, string asam, string asamversion, string vin)
	{
		List<string> list = new List<string>(1);
		if (string.IsNullOrEmpty(vin) || string.IsNullOrEmpty(asam))
		{
			return list;
		}
		asam = asam.Trim().Replace("\0", "");
		string modelCode = VINDecoder.GetVagModelCodeFromVIN(vin);
		int modelYear = VINDecoder.GetYearFromVin(vin);
		if (projects == null)
		{
			j();
		}
		List<VagProject> source = projects.Where((VagProject vagProject) => vagProject.FitsModelCode(modelCode)).ToList();
		source = source.OrderByDescending((VagProject vagProject) => vagProject.FitsModelYear(modelYear)).ToList();
		if (microContainers == null)
		{
			try
			{
				i();
			}
			catch (Exception)
			{
			}
		}
		foreach (VagProject project in source)
		{
			List<ac> list2 = (from ac3 in microContainers
				where ac3.f.Any((string text) => text == project.Name) && ac3.g.Any((string text) => text == asam) && ac3.h.Any((VagMicroItem ev) => ev.VagCode == VagCode)
				orderby ac3.e
				select ac3).ToList();
			if (list2.Count <= 0)
			{
				continue;
			}
			foreach (ac item in list2)
			{
				foreach (VagMicroItem item2 in item.h.Where((VagMicroItem vagMicroItem) => vagMicroItem.VagCode == VagCode).DistinctBy((VagMicroItem vagMicroItem) => vagMicroItem.S).ToList())
				{
					string description = d(item2);
					if (!string.IsNullOrEmpty(description) && !list.Any((string one) => one.EqualsWithoutSpacesAndPunctuationTo(description)))
					{
						list.Add(description);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		if (projects.Count > 0)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (VagProject project2 in projects)
			{
				dictionary[project2.Name] = asam;
			}
		}
		if (ProvideAnyOtherFoundProject)
		{
			ac ac2 = microContainers.FirstOrDefault((ac ac3) => ac3.g.Any((string text) => text == asam && ac3.h.Any((VagMicroItem ev) => ev.VagCode == VagCode)));
			if (ac2 != null)
			{
				foreach (VagMicroItem item3 in ac2.h.Where((VagMicroItem vagMicroItem) => vagMicroItem.VagCode == VagCode).ToList())
				{
					string description2 = d(item3);
					if (!string.IsNullOrEmpty(description2) && !list.Any((string one) => one.EqualsWithoutSpacesAndPunctuationTo(description2)))
					{
						list.Add(description2);
					}
				}
			}
		}
		return list;
	}

	public static string b(int VagCode, string asam, string asamversion, string vin)
	{
		if (string.IsNullOrEmpty(vin) || string.IsNullOrEmpty(asam))
		{
			return "";
		}
		asam = asam.Trim().Replace("\0", "");
		string modelCode = VINDecoder.GetVagModelCodeFromVIN(vin);
		int modelYear = VINDecoder.GetYearFromVin(vin);
		if (projects == null)
		{
			j();
		}
		List<VagProject> source = projects.Where((VagProject vagProject) => vagProject.FitsModelCode(modelCode)).ToList();
		source = source.OrderByDescending((VagProject vagProject) => vagProject.FitsModelYear(modelYear)).ToList();
		if (source.Count == 0 && vin != null)
		{
			_ = vin.Length;
			_ = 11;
		}
		if (microContainers == null)
		{
			try
			{
				i();
			}
			catch (Exception)
			{
			}
		}
		foreach (VagProject project in source)
		{
			List<ac> list = (from ac3 in microContainers
				where ac3.f.Any((string text2) => text2 == project.Name) && ac3.g.Any((string text2) => text2 == asam) && ac3.h.Any((VagMicroItem ev) => ev.VagCode == VagCode)
				orderby ac3.e
				select ac3).ToList();
			if (list.Count <= 0)
			{
				continue;
			}
			foreach (ac item in list)
			{
				string text = c(VagCode, item);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
		}
		if (projects.Count > 0)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (VagProject project2 in projects)
			{
				dictionary[project2.Name] = asam;
			}
		}
		if (ProvideAnyOtherFoundProject)
		{
			ac ac2 = microContainers.FirstOrDefault((ac ac3) => ac3.g.Any((string text2) => text2 == asam && ac3.h.Any((VagMicroItem ev) => ev.VagCode == VagCode)));
			if (ac2 != null)
			{
				return c(VagCode, ac2);
			}
		}
		return "";
	}

	private static string c(int VagCode, ac container)
	{
		return d(container.h.FirstOrDefault((VagMicroItem vagMicroItem) => vagMicroItem.VagCode == VagCode));
	}

	private static string d(VagMicroItem microDtc)
	{
		string text = "";
		string text2 = "";
		text = App.CurrentLanguageCode.ToLower() switch
		{
			"ru" => e(microDtc.RU), 
			"de" => e(microDtc.DE), 
			_ => e(microDtc.EN), 
		};
		text2 = e(microDtc.U);
		string text3 = e(microDtc.S);
		string text4 = "";
		if (text == text2)
		{
			text4 = text;
		}
		else
		{
			if (!string.IsNullOrEmpty(text))
			{
				text4 = text;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text4 = ((!string.IsNullOrEmpty(text4)) ? (text4 + "\n" + text2) : text2);
			}
		}
		if (!string.IsNullOrEmpty(text3))
		{
			text4 = text3 + ": " + text4;
		}
		return text4;
	}

	public static string e(int a)
	{
		if (a < 0)
		{
			return "";
		}
		try
		{
			using FileStream fileStream = File.OpenRead(FileSystemHelper.GetCacheFilePath("vstr.db"));
			using Stream input = PlatformHelper.CommonService.GetShiftStream2(fileStream);
			using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
			fileStream.Seek(a, SeekOrigin.Begin);
			return binaryReader.ReadString();
		}
		catch (Exception)
		{
			return "";
		}
	}

	private static string f(int a, BinaryReader br)
	{
		br.BaseStream.Seek(a, SeekOrigin.Begin);
		return br.ReadString();
	}

	public static void g(bool forceUnpack = false)
	{
		string cacheFilePath = FileSystemHelper.GetCacheFilePath("vstr.db");
		if (!File.Exists(cacheFilePath) || forceUnpack)
		{
			using Stream newInStream = PackageFileReader.OpenFileStream("vag.strings.vag");
			using FileStream newOutStream = File.Create(cacheFilePath);
			global::a.a(newInStream, newOutStream);
		}
		cacheFilePath = FileSystemHelper.GetCacheFilePath("vmc.db");
		if (File.Exists(cacheFilePath) && !forceUnpack)
		{
			return;
		}
		using Stream newInStream2 = PackageFileReader.OpenFileStream("vag.micro.vag");
		using FileStream newOutStream2 = File.Create(cacheFilePath);
		global::a.a(newInStream2, newOutStream2);
	}

	public static void h()
	{
		try
		{
			string cacheFilePath = FileSystemHelper.GetCacheFilePath("vstr.db");
			if (File.Exists(cacheFilePath))
			{
				File.Delete(cacheFilePath);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			string cacheFilePath2 = FileSystemHelper.GetCacheFilePath("vmc.db");
			if (File.Exists(cacheFilePath2))
			{
				File.Delete(cacheFilePath2);
			}
		}
		catch (Exception)
		{
		}
	}

	public static void i()
	{
		bool flag = false;
		while (true)
		{
			new Stopwatch().Start();
			g();
			try
			{
				using FileStream stream = File.OpenRead(FileSystemHelper.GetCacheFilePath("vstr.db"));
				using Stream input = PlatformHelper.CommonService.GetShiftStream2(stream);
				using BinaryReader br = new BinaryReader(input, Encoding.UTF8);
				using FileStream stream2 = File.OpenRead(FileSystemHelper.GetCacheFilePath("vmc.db"));
				using Stream stream3 = PlatformHelper.CommonService.GetShiftStream2(stream2);
				byte[] array = new byte[3];
				stream3.Read(array, 0, 3);
				int num = VagMicroItem.IntFrom3Byte(array);
				microContainers = new List<ac>(num);
				for (int num2 = 0; num2 < num; num2++)
				{
					ac ac2 = new ac();
					if ((byte)stream3.ReadByte() == 0)
					{
						ac2.e = false;
					}
					else
					{
						ac2.e = true;
					}
					stream3.Read(array, 0, 3);
					int num3 = VagMicroItem.IntFrom3Byte(array);
					ac2.f.Capacity = num3;
					byte[] array2 = new byte[num3 * 3];
					stream3.Read(array2, 0, array2.Length);
					for (int num4 = 0; num4 < num3; num4++)
					{
						string item = f(VagMicroItem.IntFrom3Byte(array2[num4 * 3], array2[num4 * 3 + 1], array2[num4 * 3 + 2]), br);
						ac2.f.Add(item);
					}
					stream3.Read(array, 0, 3);
					int num5 = VagMicroItem.IntFrom3Byte(array);
					ac2.g.Capacity = num5;
					byte[] array3 = new byte[num5 * 3];
					stream3.Read(array3, 0, array3.Length);
					for (int num6 = 0; num6 < num5; num6++)
					{
						string item2 = f(VagMicroItem.IntFrom3Byte(array3[num6 * 3], array3[num6 * 3 + 1], array3[num6 * 3 + 2]), br);
						ac2.g.Add(item2);
					}
					stream3.Read(array, 0, 3);
					int num7 = VagMicroItem.IntFrom3Byte(array);
					ac2.h.Capacity = num7;
					for (int num8 = 0; num8 < num7; num8++)
					{
						VagMicroItem item3 = VagMicroItem.ReadFromStream(stream3);
						ac2.h.Add(item3);
					}
					microContainers.Add(ac2);
				}
				break;
			}
			catch (Exception)
			{
				if (!flag)
				{
					g(forceUnpack: true);
					flag = true;
					continue;
				}
				break;
			}
		}
	}

	private static void j()
	{
		projects = PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<List<VagProject>>("vag.vagmodelcodes_crypto.db", rootIsArray: true);
	}

	public static void k()
	{
		if (microContainers != null)
		{
			microContainers.Clear();
			microContainers = null;
		}
		if (projects != null)
		{
			projects.Clear();
			projects = null;
		}
	}
}
