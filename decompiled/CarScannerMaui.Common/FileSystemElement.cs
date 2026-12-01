using System;
using System.IO;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.Common;

public class FileSystemElement
{
	public FileSystemElementType ElementType { get; private set; }

	public string Path { get; private set; }

	public string Name { get; private set; }

	public FileResult FileResult { get; private set; }

	public FileSystemElement(string path, FileSystemElementType type, bool isRoot = false, FileResult fileResult = null)
	{
		if (type == FileSystemElementType.File)
		{
			Name = System.IO.Path.GetFileName(path);
		}
		else
		{
			Name = (isRoot ? "[ .. ]" : ("[ " + System.IO.Path.GetFileName(path) + " ]"));
		}
		FileResult = fileResult;
		Path = path;
		ElementType = type;
	}

	public void Delete()
	{
		try
		{
			if (ElementType == FileSystemElementType.File)
			{
				File.Delete(Path);
			}
			else
			{
				Directory.Delete(Path, recursive: true);
			}
		}
		catch (Exception)
		{
		}
	}

	public void Rename(string new_name)
	{
		string text = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Path), new_name);
		File.Move(Path, text, overwrite: true);
		Path = text;
		Name = new_name;
	}

	public void Move(string new_full_path)
	{
		File.Move(Path, new_full_path, overwrite: true);
		Path = new_full_path;
	}
}
