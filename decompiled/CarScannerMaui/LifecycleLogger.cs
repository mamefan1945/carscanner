using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui;

public static class LifecycleLogger
{
	private static readonly object _sbLock = new object();

	private static readonly StringBuilder sb = new StringBuilder(100);

	public static void Log(string action, [CallerMemberName] string member = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, bool writeToLog = false)
	{
		string value = ExtractFileNameWithExtension(file);
		string text = DateTime.Now.ToLongTimeString() + $":  [{value}.{member}()/{line}] {action}";
		lock (_sbLock)
		{
			sb.AppendLine(text);
		}
		if (writeToLog)
		{
			PCLDebugStream.CurrentInstance.Write("\r\n[" + text + "]\r\n");
		}
	}

	public static void LogFire([CallerMemberName] string member = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, bool writeToLog = false)
	{
		Log("", member, file, line, writeToLog);
	}

	public static string GetLog()
	{
		return sb.ToString();
	}

	private static string ExtractFileNameWithExtension(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return "unknown";
		}
		ReadOnlySpan<char> readOnlySpan = filePath;
		int num = readOnlySpan.LastIndexOfAny('/', '\\');
		if (num >= 0)
		{
			readOnlySpan = readOnlySpan.Slice(num + 1);
		}
		return new string(readOnlySpan);
	}

	public static void DebugMonitorThreads()
	{
		Task.Run(async () =>
		{
			while (true)
			{
				LogMaxThreads();
				await Task.Delay(1000);
			}
		});
	}

	public static void LogMaxThreads()
	{
		ThreadPool.GetMaxThreads(out var _, out var _);
		ThreadPool.GetAvailableThreads(out var _, out var _);
	}
}
