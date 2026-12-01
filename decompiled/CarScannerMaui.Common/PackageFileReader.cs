using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CarScannerMaui.PlatformAdapters;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;

namespace CarScannerMaui.Common;

internal static class PackageFileReader
{
	public static Stream OpenFileStream(string filename)
	{
		return typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
	}

	public static string ReadFileToString(string filename)
	{
		Stream? manifestResourceStream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		string text = "";
		using StreamReader streamReader = new StreamReader(manifestResourceStream);
		return streamReader.ReadToEnd();
	}

	public static T BinaryDeserilzeFromEmbeddedFileUsingStream<T>(string filename, bool rootIsArray)
	{
		using Stream stream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		using BsonReader bsonReader = new BsonReader(stream);
		bsonReader.ReadRootValueAsArray = rootIsArray;
		return new JsonSerializer().Deserialize<T>(bsonReader);
	}

	public static T DeserilzeFromEmbeddedFileUsingStream<T>(string filename)
	{
		using Stream stream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		using StreamReader reader = new StreamReader(stream);
		using JsonTextReader reader2 = new JsonTextReader(reader);
		return new JsonSerializer().Deserialize<T>(reader2);
	}

	public static T DeserilzeFromEmbeddedFileUsingCryptoStream<T>(string filename)
	{
		using Stream stream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		using Stream stream2 = PlatformHelper.CommonService.GetShiftStream(stream);
		using StreamReader reader = new StreamReader(stream2);
		using JsonTextReader reader2 = new JsonTextReader(reader);
		try
		{
			return new JsonSerializer().Deserialize<T>(reader2);
		}
		catch (Exception)
		{
			return default;
		}
	}

	public static T DeserilzeFromEmbeddedFileUsingCryptoStream2<T>(string filename)
	{
		using Stream stream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		using Stream stream2 = PlatformHelper.CommonService.GetShiftStream2(stream);
		using StreamReader reader = new StreamReader(stream2);
		using JsonTextReader reader2 = new JsonTextReader(reader);
		try
		{
			return new JsonSerializer().Deserialize<T>(reader2);
		}
		catch (Exception)
		{
			return default;
		}
	}

	public static T BinaryDeserilzeFromEmbeddedFileUsingCryptoStream<T>(string filename, bool rootIsArray)
	{
		using Stream stream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		using Stream stream2 = PlatformHelper.CommonService.GetShiftStream(stream);
		using BsonReader bsonReader = new BsonReader(stream2);
		try
		{
			bsonReader.ReadRootValueAsArray = rootIsArray;
			return new JsonSerializer().Deserialize<T>(bsonReader);
		}
		catch (Exception)
		{
			return default;
		}
	}

	public static T BinaryDeserilzeFromEmbeddedFileUsingCryptoStream2<T>(string filename, bool rootIsArray)
	{
		using Stream stream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		using Stream stream2 = PlatformHelper.CommonService.GetShiftStream2(stream);
		using BsonReader bsonReader = new BsonReader(stream2);
		try
		{
			bsonReader.ReadRootValueAsArray = rootIsArray;
			return new JsonSerializer().Deserialize<T>(bsonReader);
		}
		catch (Exception)
		{
			return default;
		}
	}

	public static T DeserilzeFromEmbeddedFile<T>(string filename)
	{
		return JsonConvert.DeserializeObject<T>(ReadFileToString(filename));
	}

	public static string[] GetManifestResourceNames()
	{
		return typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceNames();
	}

	public static string[] GetFilesInDirectory(string path)
	{
		string[] manifestResourceNames = GetManifestResourceNames();
		string package_and_path = GetPackageName() + "EmbeddedFiles." + path;
		if (!package_and_path.EndsWith('.'))
		{
			package_and_path += ".";
		}
		int cut_len = package_and_path.Length;
		return (from text in manifestResourceNames
			where text.StartsWith(package_and_path)
			select text.Substring(cut_len)).ToArray();
	}

	public static string[] GetFoldersInDirectory(string path)
	{
		return Directory.GetDirectories(path);
	}

	public static string GetPackageName()
	{
		return "CarScannerMaui.";
	}

	public static Stream OpenFileCryptoStream2(string filename)
	{
		Assembly assembly = typeof(PackageFileReader).GetTypeInfo().Assembly;
		return PlatformHelper.CommonService.GetShiftStream2(assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename));
	}

	public static T BinaryDeserializeFromEmbeddedFileUsingCompressedCryptoStream2<T>(string filename, bool rootIsArray)
	{
		using Stream newInStream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		using MemoryStream memoryStream = new MemoryStream();
		a.a(newInStream, memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		using Stream stream = PlatformHelper.CommonService.GetShiftStream2(memoryStream);
		using BsonReader bsonReader = new BsonReader(stream);
		try
		{
			bsonReader.ReadRootValueAsArray = rootIsArray;
			return new JsonSerializer().Deserialize<T>(bsonReader);
		}
		catch (Exception)
		{
			return default;
		}
	}

	public static T BinaryDeserializeFromEmbeddedFileUsingCompressedCryptoStreamWithDiff<T>(string filename, bool rootIsArray, string diffFilePath)
	{
		if (string.IsNullOrEmpty(diffFilePath) || !File.Exists(diffFilePath))
		{
			return BinaryDeserializeFromEmbeddedFileUsingCompressedCryptoStream2<T>(filename, rootIsArray);
		}
		using Stream stream = typeof(PackageFileReader).GetTypeInfo().Assembly.GetManifestResourceStream("CarScannerMaui.EmbeddedFiles." + filename);
		byte[] key = Crc32.Calculate(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		using FileStream stream2 = File.OpenRead(diffFilePath);
		using Stream newDataStream = PlatformHelper.CommonService.GetShiftStream3(stream2, key);
		using DiffDecodeStream diffDecodeStream = new DiffDecodeStream(stream, newDataStream);
		diffDecodeStream.a();
		using MemoryStream memoryStream = new MemoryStream();
		a.a(diffDecodeStream, memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		using Stream stream3 = PlatformHelper.CommonService.GetShiftStream2(memoryStream);
		using BsonReader bsonReader = new BsonReader(stream3);
		try
		{
			bsonReader.ReadRootValueAsArray = rootIsArray;
			return new JsonSerializer().Deserialize<T>(bsonReader);
		}
		catch (Exception)
		{
			return default;
		}
	}
}
