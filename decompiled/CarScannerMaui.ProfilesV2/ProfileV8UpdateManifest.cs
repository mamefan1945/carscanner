using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CarScannerMaui.ProfilesV2;

internal sealed class ProfileV8UpdateManifest
{
	[JsonPropertyName("files")]
	public List<ProfileV8FileInfo> Files { get; set; } = new List<ProfileV8FileInfo>();

	internal static ProfileV8UpdateManifest Read(Stream stream)
	{
		ProfileV8UpdateManifest? profileV8UpdateManifest = JsonSerializer.Deserialize<ProfileV8UpdateManifest>(stream) ?? throw new InvalidDataException("Empty v8 update manifest");
		profileV8UpdateManifest.Validate();
		return profileV8UpdateManifest;
	}

	internal ProfileV8FileInfo? Find(string name)
	{
		return Files.FirstOrDefault((ProfileV8FileInfo profileV8FileInfo) => profileV8FileInfo.Name == name);
	}

	internal void Validate()
	{
		bool flag = Files == null;
		if (!flag)
		{
			int count = Files.Count;
			bool flag2 = ((count < 1 || count > 5) ? true : false);
			flag = flag2;
		}
		if (flag || Enumerable.Count(Files, (ProfileV8FileInfo profileV8FileInfo) => profileV8FileInfo.Name == "profiles_cat") != 1 || Files.Select((ProfileV8FileInfo profileV8FileInfo) => profileV8FileInfo.Name).Distinct(StringComparer.Ordinal).Count() != Files.Count)
		{
			throw new InvalidDataException("Invalid v8 update file list");
		}
		foreach (ProfileV8FileInfo file in Files)
		{
			bool flag3 = file.Name == "profiles_cat";
			flag = !flag3;
			if (flag)
			{
				bool flag2;
				switch (file.Name)
				{
				case "profiles_db_0":
				case "profiles_db_1":
				case "profiles_db_2":
				case "profiles_db_3":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = !flag2;
			}
			if (flag)
			{
				throw new InvalidDataException("Unexpected v8 update file: " + file.Name);
			}
			long num = (flag3 ? 67108864 : 268435456);
			if (file.Size <= 0 || file.Size > num || file.Sha256 == null || file.Sha256.Length != 64 || !file.Sha256.All((char c2) =>
			{
				switch (c2)
				{
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case 'A':
				case 'B':
				case 'C':
				case 'D':
				case 'E':
				case 'F':
					return true;
				default:
					return false;
				}
			}))
			{
				throw new InvalidDataException("Invalid size or SHA-256 for: " + file.Name);
			}
		}
	}
}
