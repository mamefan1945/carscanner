using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.PlatformAdapters;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;

namespace CarScannerMaui.ProfilesV2;

internal sealed class ProfileDatabaseV8
{
	private ProfileCatalogV8 _catalog;

	private Dictionary<string, List<ProfileCatalogFitmentV8>> _aliases = new Dictionary<string, List<ProfileCatalogFitmentV8>>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, List<ProfileCatalogFitmentV8>> _brands = new Dictionary<string, List<ProfileCatalogFitmentV8>>(StringComparer.OrdinalIgnoreCase);

	private List<OBDReaderProfileV2>? _cachedProfiles;

	private int _cachedShard = -1;

	private string _loadedVersion = "";

	private string _catalogVersion = "";

	public IReadOnlyCollection<string> BrandNames => _catalog.Brands.Select((ProfileCatalogBrandV8 profileCatalogBrandV) => profileCatalogBrandV.Name).ToArray();

	public int ShardCount => _catalog.ShardCount;

	public ProfileDatabaseV8()
	{
		ReloadCatalogue();
	}

	public List<ProfileCatalogFitmentV8> GetFitments(string brand, bool includeExperimental)
	{
		if (_brands.TryGetValue(brand, out List<ProfileCatalogFitmentV8> value))
		{
			if (!includeExperimental)
			{
				return value.Where((ProfileCatalogFitmentV8 profileCatalogFitmentV) => !profileCatalogFitmentV.IsExperimental).ToList();
			}
			return value.ToList();
		}
		return new List<ProfileCatalogFitmentV8>();
	}

	public ProfileCatalogFitmentV8? FindByAlias(string? alias, string? brand = null, string? model = null)
	{
		if (string.IsNullOrWhiteSpace(alias) || !_aliases.TryGetValue(alias, out List<ProfileCatalogFitmentV8> value))
		{
			return null;
		}
		return value.FirstOrDefault((ProfileCatalogFitmentV8 profileCatalogFitmentV) => string.Equals(profileCatalogFitmentV.Brand, brand, StringComparison.OrdinalIgnoreCase) && string.Equals(profileCatalogFitmentV.Name, model, StringComparison.OrdinalIgnoreCase)) ?? value.FirstOrDefault((ProfileCatalogFitmentV8 profileCatalogFitmentV) => string.Equals(profileCatalogFitmentV.Brand, brand, StringComparison.OrdinalIgnoreCase)) ?? value[0];
	}

	public OBDReaderProfileV2 LoadProfile(ProfileCatalogFitmentV8 item)
	{
		if (_catalogVersion != ProfileV8UpdateService.GetUpdateVersion())
		{
			ReloadCatalogue();
			item = FindByAlias(item.Aliases.FirstOrDefault(), item.Brand, item.Name) ?? throw new InvalidDataException("Selected alias no longer exists in the active catalogue");
		}
		List<string> aliases = item.Aliases;
		if (aliases == null || aliases.Count <= 0)
		{
			throw new InvalidDataException("Catalog entry has no aliases");
		}
		if (item.Shard < 0 || item.Shard >= _catalog.ShardCount)
		{
			throw new InvalidDataException("Invalid shard index");
		}
		try
		{
			return FindTechnical(item);
		}
		catch (Exception) when (ProfileV8UpdateService.HasActiveUpdate())
		{
			ProfileV8UpdateService.DeleteUpdated();
			ReloadCatalogue();
			ProfileCatalogFitmentV8 profileCatalogFitmentV = FindByAlias(item.Aliases[0], item.Brand, item.Name);
			if (profileCatalogFitmentV == null)
			{
				throw new InvalidDataException("Profile is missing from the embedded catalogue");
			}
			return FindTechnical(profileCatalogFitmentV);
		}
	}

	private OBDReaderProfileV2 FindTechnical(ProfileCatalogFitmentV8 item)
	{
		if (_cachedProfiles == null || _cachedShard != item.Shard || _loadedVersion != ProfileV8UpdateService.GetUpdateVersion())
		{
			List<OBDReaderProfileV2> cachedProfiles = LoadShard(item.Shard);
			_cachedProfiles = cachedProfiles;
			_cachedShard = item.Shard;
			_loadedVersion = ProfileV8UpdateService.GetUpdateVersion();
		}
		OBDReaderProfileV2? value = _cachedProfiles.FirstOrDefault((OBDReaderProfileV2 oBDReaderProfileV2) => oBDReaderProfileV2.UpdateAliases != null && oBDReaderProfileV2.UpdateAliases.Contains(item.Aliases[0], StringComparer.OrdinalIgnoreCase)) ?? throw new InvalidDataException($"Profile {item.Aliases[0]} is missing from profiles_db_{item.Shard}");
		OBDReaderProfileV2 oBDReaderProfileV = new OBDReaderProfileV2();
		JsonConvert.PopulateObject(JsonConvert.SerializeObject(value), oBDReaderProfileV);
		oBDReaderProfileV.Name = item.Name;
		oBDReaderProfileV.Description = item.Description;
		oBDReaderProfileV.Brands = new List<string> { item.Brand };
		oBDReaderProfileV.IsExperimental = item.IsExperimental;
		oBDReaderProfileV.ProfilePIDs = ProfilePidsV8Codec.Expand(oBDReaderProfileV.ProfilePIDs);
		oBDReaderProfileV.ProfileHasPids = !string.IsNullOrWhiteSpace(oBDReaderProfileV.ProfilePIDs) && oBDReaderProfileV.ProfilePIDs != "[]";
		return oBDReaderProfileV;
	}

	private List<OBDReaderProfileV2> LoadShard(int shard)
	{
		string text = "profiles_db_" + shard;
		using Stream stream = PackageFileReader.OpenFileStream(text) ?? throw new FileNotFoundException("Missing embedded " + text);
		using Stream stream2 = ProfileV8UpdateService.OpenDiff(shard);
		Stream packed = stream;
		if (stream2 != null)
		{
			byte[] key = Crc32.Calculate(stream);
			stream.Position = 0L;
			using Stream stream3 = PlatformHelper.CommonService.GetShiftStream3(stream2, key);
			ProfileV8UpdateService.ValidateDiffHeader(shard, stream3);
			using DiffDecodeStream diffDecodeStream = new DiffDecodeStream(stream, stream3);
			diffDecodeStream.a();
			ProfileV8UpdateService.ValidateRebuiltShardSize(diffDecodeStream);
			return DeserializeShard(diffDecodeStream);
		}
		return DeserializeShard(packed);
	}

	private static List<OBDReaderProfileV2> DeserializeShard(Stream packed)
	{
		using MemoryStream memoryStream = new MemoryStream();
		a.a(packed, memoryStream);
		memoryStream.Position = 0L;
		using Stream stream = PlatformHelper.CommonService.GetShiftStream2(memoryStream);
		using BsonReader reader = new BsonReader(stream)
		{
			ReadRootValueAsArray = true
		};
		return new JsonSerializer
		{
			ContractResolver = new V8ProfileContractResolver()
		}.Deserialize<List<OBDReaderProfileV2>>(reader) ?? throw new InvalidDataException("Null BSON shard");
	}

	internal static ProfileCatalogV8 ReadCatalog(Stream packed)
	{
		using MemoryStream memoryStream = new MemoryStream();
		a.a(packed, memoryStream);
		memoryStream.Position = 0L;
		using Stream stream = PlatformHelper.CommonService.GetShiftStream2(memoryStream);
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
		ProfileCatalogV8? profileCatalogV = JsonConvert.DeserializeObject<ProfileCatalogV8>(streamReader.ReadToEnd()) ?? throw new InvalidDataException("Empty v8 catalogue");
		ValidateCatalog(profileCatalogV);
		return profileCatalogV;
	}

	internal static void ValidateCatalog(ProfileCatalogV8 cat)
	{
		if (cat.SchemaVersion != 8 || cat.ShardCount != 4 || cat.Brands == null || cat.Brands.Count == 0)
		{
			throw new InvalidDataException("Invalid v8 catalogue schema / shard count");
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (ProfileCatalogBrandV8 brand in cat.Brands)
		{
			if (string.IsNullOrWhiteSpace(brand.Name) || brand.Models == null)
			{
				throw new InvalidDataException("Invalid brand");
			}
			foreach (ProfileCatalogFitmentV8 model in brand.Models)
			{
				if (string.IsNullOrWhiteSpace(model.Name) || model.Shard < 0 || model.Shard >= cat.ShardCount || model.Aliases == null || model.Aliases.Count == 0 || model.Aliases.Any(string.IsNullOrWhiteSpace))
				{
					throw new InvalidDataException("Invalid profile catalogue entry");
				}
				foreach (string alias in model.Aliases)
				{
					if (dictionary.TryGetValue(alias, out var value) && value != model.Shard)
					{
						throw new InvalidDataException("Alias points to multiple shards: " + alias);
					}
					dictionary[alias] = model.Shard;
				}
			}
		}
	}

	private void ReloadCatalogue()
	{
		Stream stream = ProfileV8UpdateService.OpenCatalog();
		ProfileCatalogV8 profileCatalogV;
		if (stream != null)
		{
			try
			{
				using (stream)
				{
					profileCatalogV = ReadCatalog(stream);
				}
			}
			catch
			{
				stream.Dispose();
				ProfileV8UpdateService.DeleteUpdated();
				using Stream packed = PackageFileReader.OpenFileStream("profiles_cat") ?? throw new FileNotFoundException("Missing embedded profiles_cat");
				profileCatalogV = ReadCatalog(packed);
			}
		}
		else
		{
			using Stream packed2 = PackageFileReader.OpenFileStream("profiles_cat") ?? throw new FileNotFoundException("Missing embedded profiles_cat");
			profileCatalogV = ReadCatalog(packed2);
		}
		Dictionary<string, List<ProfileCatalogFitmentV8>> dictionary = new Dictionary<string, List<ProfileCatalogFitmentV8>>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, List<ProfileCatalogFitmentV8>> dictionary2 = new Dictionary<string, List<ProfileCatalogFitmentV8>>(StringComparer.OrdinalIgnoreCase);
		foreach (ProfileCatalogBrandV8 brand in profileCatalogV.Brands)
		{
			List<ProfileCatalogFitmentV8> models = brand.Models;
			foreach (ProfileCatalogFitmentV8 item in models)
			{
				item.Brand = brand.Name;
				if (item.Name.Contains("n.d.", StringComparison.Ordinal))
				{
					item.Name = item.Name.Replace("n.d.", Translate.GetString("profiles_nowadays"));
				}
				foreach (string alias in item.Aliases)
				{
					if (!dictionary2.TryGetValue(alias, out var value))
					{
						value = (dictionary2[alias] = new List<ProfileCatalogFitmentV8>());
					}
					value.Add(item);
				}
			}
			dictionary.Add(brand.Name, models);
		}
		_catalog = profileCatalogV;
		_catalogVersion = ProfileV8UpdateService.GetUpdateVersion();
		_brands = dictionary;
		_aliases = dictionary2;
		_cachedProfiles = null;
		_cachedShard = -1;
		_loadedVersion = "";
	}
}
