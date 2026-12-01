using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal class A5ParametrizeV2 : A5Parametrize
{
	private A5DatasetCustomizer.CameraVersions CameraVersion;

	private string path = "";

	private ProxyFile _SelectedDataset;

	public ObservableCollection<ProxyFile> AvailableDatasets { get; protected set; } = new ObservableCollection<ProxyFile>();

	public ProxyFile SelectedDataset
	{
		get
		{
			return _SelectedDataset;
		}
		set
		{
			if (value != _SelectedDataset)
			{
				_SelectedDataset = value;
				if (value != null)
				{
					LoadDataset(value.Filepath);
				}
				OnPropertyChanged("SelectedDataset");
			}
		}
	}

	public A5DatasetCustomizer Customizer { get; private set; } = new A5DatasetCustomizer();

	public A5ParametrizeV2()
	{
		Name = Translate.GetString("codingDB_a5_datasetcustomization");
		Description = Translate.GetString("codingDB_FPAEditor_Description") + "\n" + Description;
		ValueType = AdaptationValueTypes.MQBA5Customization;
		DefaultMaxBlockSize = 258u;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		Options.Clear();
		try
		{
			AvailableDatasets.Clear();
		}
		catch (Exception)
		{
		}
		await GetIdents();
		string partNumber = PartNumber;
		if (partNumber != null)
		{
			int length = partNumber.Length;
			if (length != 9)
			{
				if (length == 10)
				{
					switch (partNumber[9])
					{
					case 'L':
						if (partNumber == "3Q0980654L")
						{
							CameraVersion = A5DatasetCustomizer.CameraVersions.L;
						}
						goto IL_0201;
					case 'H':
						if (partNumber == "3Q0980654H")
						{
							CameraVersion = A5DatasetCustomizer.CameraVersions.H;
						}
						goto IL_0201;
					case 'G':
						if (partNumber == "3Q0980654G")
						{
							CameraVersion = A5DatasetCustomizer.CameraVersions.G;
						}
						goto IL_0201;
					case 'A':
						break;
					case 'F':
						if (partNumber == "3Q0980653F")
						{
							CameraVersion = A5DatasetCustomizer.CameraVersions.F;
						}
						goto IL_0201;
					case 'S':
						if (partNumber == "3Q0980654S")
						{
							CameraVersion = A5DatasetCustomizer.CameraVersions.S;
						}
						goto IL_0201;
					case 'M':
						if (partNumber == "3Q0980654M")
						{
							CameraVersion = A5DatasetCustomizer.CameraVersions.M;
						}
						goto IL_0201;
					default:
						goto IL_0201;
					}
					if (partNumber == "3QD980654A")
					{
						goto IL_01b0;
					}
				}
			}
			else if (partNumber == "3QD980654")
			{
				goto IL_01b0;
			}
		}
		goto IL_0201;
		IL_0201:
		LoadDatasetsList();
		if (CameraVersion == A5DatasetCustomizer.CameraVersions.Unknown)
		{
			CurrentState = $"Detected HW: {PartNumber} SW: {FirmwareVersion} NOT SUPPORTED YET!";
			return CodingRequestResult.NotSupported;
		}
		CurrentState = "Detected HW: " + PartNumber + " SW: " + FirmwareVersion;
		return CodingRequestResult.Success;
		IL_01b0:
		string firmwareVersion = FirmwareVersion;
		if (!(firmwareVersion == "1272"))
		{
			if (firmwareVersion == "1611")
			{
				CameraVersion = A5DatasetCustomizer.CameraVersions.L;
			}
		}
		else
		{
			CameraVersion = A5DatasetCustomizer.CameraVersions.H;
		}
		goto IL_0201;
	}

	private void LoadDatasetsList()
	{
		AvailableDatasets.Clear();
		switch (CameraVersion)
		{
		case A5DatasetCustomizer.CameraVersions.L:
			path = "vag.a5_3q0_l";
			break;
		case A5DatasetCustomizer.CameraVersions.H:
			path = "vag.a5_3q0_h";
			break;
		case A5DatasetCustomizer.CameraVersions.G:
			path = "vag.a5_3q0_g";
			break;
		case A5DatasetCustomizer.CameraVersions.F:
			path = "vag.a5_3q0_f";
			break;
		case A5DatasetCustomizer.CameraVersions.S:
			path = "vag.a5_3q0_s";
			break;
		case A5DatasetCustomizer.CameraVersions.M:
			path = "vag.a5_3q0_m";
			break;
		}
		if (!string.IsNullOrEmpty(path))
		{
			string[] filesInDirectory = PackageFileReader.GetFilesInDirectory(path);
			foreach (string text in filesInDirectory)
			{
				ProxyFile item = new ProxyFile
				{
					Filepath = path + "." + text,
					Title = Path.GetFileNameWithoutExtension(text.Replace('_', ' '))
				};
				AvailableDatasets.Add(item);
			}
			SelectedDataset = AvailableDatasets[0];
			Options.Add(new MQBAdaptationOption(Translate.GetString("coding_Apply"), MQBAdaptationTemplate.EnableOption.Value));
		}
	}

	private void LoadDataset(string filepath)
	{
		using Stream stream = PackageFileReader.OpenFileStream(filepath);
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, array.Length);
		Customizer.Load(array, CameraVersion);
	}

	public override Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		string value2 = BitHelpers.ByteArrayToHexString(Customizer.Build());
		return base.Execute(password, value2, UserFriendlyValue, progress, originalData, skipIfTheSameData);
	}
}
