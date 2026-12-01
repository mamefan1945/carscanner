using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;

[BabelRename]
public class y
{
	private const string BackupSuffix = ".bak";

	private const string TempSuffix = ".tmp";

	private const string RestoreTempSuffix = ".restore.tmp";

	private static readonly object Locker = new object();

	private readonly string m_a;

	private readonly string m_b;

	private readonly string m_c;

	private readonly string m_d;

	private readonly string m_e;

	private readonly string m_f;

	private Dictionary<string, string> m_g = new Dictionary<string, string>();

	private Dictionary<string, int> m_h = new Dictionary<string, int>();

	private Dictionary<string, bool> m_i = new Dictionary<string, bool>();

	private Dictionary<string, double> m_j = new Dictionary<string, double>();

	private Dictionary<string, decimal> m_k = new Dictionary<string, decimal>();

	private Dictionary<string, long> m_l = new Dictionary<string, long>();

	public y()
	{
		string path = a();
		this.m_a = Path.Combine(path, "strings");
		this.m_b = Path.Combine(path, "bools");
		this.m_c = Path.Combine(path, "longs");
		this.m_d = Path.Combine(path, "doubles");
		this.m_e = Path.Combine(path, "decimals");
		this.m_f = Path.Combine(path, "ints");
		e();
	}

	private static string a()
	{
		return FileSystem.Current.AppDataDirectory;
	}

	public static void b()
	{
		lock (Locker)
		{
			string path = a();
			c(Path.Combine(path, "strings"));
			c(Path.Combine(path, "bools"));
			c(Path.Combine(path, "longs"));
			c(Path.Combine(path, "doubles"));
			c(Path.Combine(path, "decimals"));
			c(Path.Combine(path, "ints"));
		}
	}

	private static void c(string filename)
	{
		w(filename);
		w(s(filename));
		w(t(filename));
		w(u(filename));
		w(v(filename));
	}

	public void d()
	{
		lock (Locker)
		{
			foreach (string item in this.m_i.Keys.Concat(this.m_h.Keys).Concat(this.m_k.Keys).Concat(this.m_j.Keys)
				.Concat(this.m_g.Keys)
				.Concat(this.m_l.Keys))
			{
				_ = item;
			}
		}
	}

	public void e()
	{
		lock (Locker)
		{
			this.m_g = f<string>(this.m_a);
			this.m_i = f<bool>(this.m_b);
			this.m_h = f<int>(this.m_f);
			this.m_l = f<long>(this.m_c);
			this.m_j = f<double>(this.m_d);
			this.m_k = f<decimal>(this.m_e);
		}
	}

	private static Dictionary<string, a> f<a>(string filename)
	{
		if (g(filename, out Dictionary<string, a> result, out Exception error))
		{
			w(t(filename));
			w(u(filename));
			w(v(filename));
			return result;
		}
		h("primary", filename, error);
		string text = s(filename);
		if (g(text, out Dictionary<string, a> result2, out Exception error2))
		{
			w(t(filename));
			w(v(filename));
			r(text, filename);
			return result2;
		}
		h("backup", text, error2);
		w(t(filename));
		w(u(filename));
		w(v(filename));
		return new Dictionary<string, a>();
	}

	private static bool g<a>(string filename, out Dictionary<string, a> result, out Exception error)
	{
		result = null;
		error = null;
		if (!File.Exists(filename))
		{
			return false;
		}
		try
		{
			using FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
			using Stream stream2 = PlatformHelper.CommonService.GetShiftStream(stream);
			using StreamReader reader = new StreamReader(stream2);
			using JsonReader reader2 = new JsonTextReader(reader);
			JsonSerializer jsonSerializer = new JsonSerializer();
			result = jsonSerializer.Deserialize<Dictionary<string, a>>(reader2);
			if (result == null)
			{
				throw new JsonSerializationException("Settings dictionary is null.");
			}
			return true;
		}
		catch (Exception ex)
		{
			error = ex;
			result = null;
			return false;
		}
	}

	private static void h(string kind, string filename, Exception error)
	{
	}

	private static long i(string filename)
	{
		try
		{
			return new FileInfo(filename).Length;
		}
		catch
		{
			return -1L;
		}
	}

	public bool j(string key)
	{
		lock (Locker)
		{
			if (this.m_g.ContainsKey(key))
			{
				return true;
			}
			if (this.m_i.ContainsKey(key))
			{
				return true;
			}
			if (this.m_h.ContainsKey(key))
			{
				return true;
			}
			if (this.m_l.ContainsKey(key))
			{
				return true;
			}
			if (this.m_j.ContainsKey(key))
			{
				return true;
			}
			if (this.m_k.ContainsKey(key))
			{
				return true;
			}
			return false;
		}
	}

	public void k(string key)
	{
		lock (Locker)
		{
			if (this.m_g.ContainsKey(key))
			{
				this.m_g.Remove(key);
				l(TypeCode.String);
			}
			if (this.m_i.ContainsKey(key))
			{
				this.m_i.Remove(key);
				l(TypeCode.Boolean);
			}
			if (this.m_h.ContainsKey(key))
			{
				this.m_h.Remove(key);
				l(TypeCode.Int32);
			}
			if (this.m_l.ContainsKey(key))
			{
				this.m_l.Remove(key);
				l(TypeCode.Int64);
			}
			if (this.m_j.ContainsKey(key))
			{
				this.m_j.Remove(key);
				l(TypeCode.Double);
			}
			if (this.m_k.ContainsKey(key))
			{
				this.m_k.Remove(key);
				l(TypeCode.Decimal);
			}
		}
	}

	private void l(TypeCode dataType)
	{
		object dataObj;
		string filename;
		switch (dataType)
		{
		case TypeCode.Boolean:
			dataObj = this.m_i;
			filename = this.m_b;
			break;
		case TypeCode.Int32:
			dataObj = this.m_h;
			filename = this.m_f;
			break;
		case TypeCode.String:
			dataObj = this.m_g;
			filename = this.m_a;
			break;
		case TypeCode.Int64:
			dataObj = this.m_l;
			filename = this.m_c;
			break;
		case TypeCode.Double:
			dataObj = this.m_j;
			filename = this.m_d;
			break;
		case TypeCode.Decimal:
			dataObj = this.m_k;
			filename = this.m_e;
			break;
		default:
			return;
		}
		string text = t(filename);
		try
		{
			m(text, dataObj);
			n(text, filename);
		}
		catch (Exception)
		{
		}
	}

	private static void m(string filename, object dataObj)
	{
		using FileStream fileStream = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None);
		using Stream stream = PlatformHelper.CommonService.GetShiftStream(fileStream);
		using StreamWriter streamWriter = new StreamWriter(stream);
		using JsonTextWriter jsonTextWriter = new JsonTextWriter(streamWriter);
		new JsonSerializer().Serialize(jsonTextWriter, dataObj);
		jsonTextWriter.Flush();
		streamWriter.Flush();
		stream.Flush();
		fileStream.Flush(flushToDisk: true);
	}

	private static void n(string tempFilename, string filename)
	{
		string text = s(filename);
		if (!File.Exists(filename))
		{
			File.Move(tempFilename, filename);
			return;
		}
		if (OperatingSystem.IsAndroid())
		{
			o(tempFilename, filename, text);
			return;
		}
		try
		{
			File.Replace(tempFilename, filename, text, ignoreMetadataErrors: true);
		}
		catch (Exception)
		{
			o(tempFilename, filename, text);
		}
	}

	private static void o(string tempFilename, string filename, string backupFilename)
	{
		string text = v(filename);
		w(text);
		p(filename, text);
		q(text, backupFilename);
		q(tempFilename, filename);
	}

	private static void p(string sourceFilename, string destinationFilename)
	{
		using FileStream fileStream = new FileStream(sourceFilename, FileMode.Open, FileAccess.Read, FileShare.Read);
		using FileStream fileStream2 = new FileStream(destinationFilename, FileMode.Create, FileAccess.Write, FileShare.None);
		fileStream.CopyTo(fileStream2);
		fileStream2.Flush(flushToDisk: true);
	}

	private static void q(string sourceFilename, string destinationFilename)
	{
		if (!File.Exists(destinationFilename))
		{
			File.Move(sourceFilename, destinationFilename);
			return;
		}
		if (OperatingSystem.IsAndroid())
		{
			File.Move(sourceFilename, destinationFilename, overwrite: true);
			return;
		}
		try
		{
			File.Replace(sourceFilename, destinationFilename, null, ignoreMetadataErrors: true);
		}
		catch (Exception)
		{
			File.Move(sourceFilename, destinationFilename, overwrite: true);
		}
	}

	private static void r(string backupFilename, string filename)
	{
		string text = u(filename);
		try
		{
			w(text);
			p(backupFilename, text);
			q(text, filename);
		}
		catch (Exception)
		{
		}
		finally
		{
			w(text);
		}
	}

	private static string s(string filename)
	{
		return filename + ".bak";
	}

	private static string t(string filename)
	{
		return filename + ".tmp";
	}

	private static string u(string filename)
	{
		return filename + ".restore.tmp";
	}

	private static string v(string filename)
	{
		return s(filename) + ".tmp";
	}

	private static void w(string filename)
	{
		try
		{
			if (File.Exists(filename))
			{
				File.Delete(filename);
			}
		}
		catch (Exception)
		{
		}
	}

	public void x(string key, string value)
	{
		lock (Locker)
		{
			this.m_g[key] = value;
			l(TypeCode.String);
		}
	}

	public void y(string key, int value)
	{
		lock (Locker)
		{
			this.m_h[key] = value;
			l(TypeCode.Int32);
		}
	}

	public void z(string key, bool value)
	{
		lock (Locker)
		{
			this.m_i[key] = value;
			l(TypeCode.Boolean);
		}
	}

	public void aa(string key, decimal value)
	{
		lock (Locker)
		{
			this.m_k[key] = value;
			l(TypeCode.Decimal);
		}
	}

	public void ab(string key, double value)
	{
		lock (Locker)
		{
			this.m_j[key] = value;
			l(TypeCode.Double);
		}
	}

	public void ac(string key, long value)
	{
		lock (Locker)
		{
			this.m_l[key] = value;
			l(TypeCode.Int64);
		}
	}

	public a ad<a>(string key, a def = default(a))
	{
		lock (Locker)
		{
			Type type = typeof(a);
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				type = Nullable.GetUnderlyingType(type);
			}
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.String:
			{
				if (this.m_g.TryGetValue(key, out string value))
				{
					return (a)Convert.ChangeType(value, typeof(a));
				}
				return def;
			}
			case TypeCode.Int32:
			{
				if (this.m_h.TryGetValue(key, out var value6))
				{
					return (a)Convert.ChangeType(value6, typeof(a));
				}
				return def;
			}
			case TypeCode.Int64:
			{
				if (this.m_l.TryGetValue(key, out var value2))
				{
					return (a)Convert.ChangeType(value2, typeof(a));
				}
				return def;
			}
			case TypeCode.Boolean:
			{
				if (this.m_i.TryGetValue(key, out var value5))
				{
					return (a)Convert.ChangeType(value5, typeof(a));
				}
				return def;
			}
			case TypeCode.Double:
			{
				if (this.m_j.TryGetValue(key, out var value3))
				{
					return (a)Convert.ChangeType(value3, typeof(a));
				}
				return def;
			}
			case TypeCode.Decimal:
			{
				if (this.m_k.TryGetValue(key, out var value4))
				{
					return (a)Convert.ChangeType(value4, typeof(a));
				}
				return def;
			}
			default:
				throw new ArgumentException("Type " + typeof(a)?.ToString() + " not supported");
			}
		}
	}
}
