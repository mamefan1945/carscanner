using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using Microsoft.Maui.Devices;

namespace CarScannerMaui.Common;

public static class ExceptionUtils
{
	private static string _cachedVersion = "<not initialized>";

	private static string _cachedBuild = "<not initialized>";

	private static string _cachedMarketTag = "<not initialized>";

	public static void CacheCrashMetadata()
	{
		try
		{
			string version = App.Version;
			if (!string.IsNullOrWhiteSpace(version))
			{
				Volatile.Write(ref _cachedVersion, version);
			}
		}
		catch
		{
		}
		try
		{
			string build = App.Build;
			if (!string.IsNullOrWhiteSpace(build))
			{
				Volatile.Write(ref _cachedBuild, build);
			}
		}
		catch
		{
		}
		try
		{
			string appMarketTag = PlatformHelper.AppMarketTag;
			if (!string.IsNullOrWhiteSpace(appMarketTag))
			{
				Volatile.Write(ref _cachedMarketTag, appMarketTag);
			}
		}
		catch
		{
		}
	}

	private static void AppendCrashHeader(StringBuilder sb, string source)
	{
		sb.AppendLine("Car Scanner Crash Report");
		sb.Append(SafeUtcTimestamp());
		sb.Append(" Version=");
		sb.Append(Volatile.Read(in _cachedVersion));
		sb.Append(" Build=");
		sb.Append(Volatile.Read(in _cachedBuild));
		sb.Append(" M=");
		sb.AppendLine(Volatile.Read(in _cachedMarketTag));
		sb.Append("Catcher=");
		sb.AppendLine(source ?? "<null>");
		sb.AppendLine();
	}

	private static string SafeUtcTimestamp()
	{
		try
		{
			return DateTime.UtcNow.ToString("O");
		}
		catch
		{
			return "<UTC timestamp unavailable>";
		}
	}

	private static void AppendThreadPoolDiagnostics(StringBuilder sb)
	{
		sb.AppendLine("ThreadPool diagnostics:");
		AppendSafe(sb, "ThreadPoolThreadCount", () => ThreadPool.ThreadCount);
		AppendSafe(sb, "ThreadPoolPendingWorkItemCount", () => ThreadPool.PendingWorkItemCount);
		AppendSafe(sb, "ThreadPoolCompletedWorkItemCount", () => ThreadPool.CompletedWorkItemCount);
		AppendSafe(sb, "ThreadPoolAvailableWorkerThreads", () =>
		{
			ThreadPool.GetAvailableThreads(out var workerThreads, out var _);
			return workerThreads;
		});
		AppendSafe(sb, "ProcessWorkingSetBytes", () => Environment.WorkingSet);
	}

	public static string ToStringLightWithInnerExceptions(this Exception exc)
	{
		if (exc == null)
		{
			return "";
		}
		try
		{
			string text = exc.ToString();
			if (exc.InnerException != null)
			{
				string text2 = exc.InnerException.ToStringLightWithInnerExceptions();
				text = text + "\n" + text2;
			}
			return text;
		}
		catch
		{
			try
			{
				return exc.GetType().FullName + ": " + exc.Message;
			}
			catch
			{
				return "<Exception formatting failed>";
			}
		}
	}

	public static void RecordLastException(Exception ex, string source)
	{
		string lastException;
		try
		{
			lastException = BuildCrashReport(ex, source);
		}
		catch (Exception reportException)
		{
			lastException = BuildMinimalCrashReport(ex, source, reportException);
		}
		try
		{
			SharedSettings.Current.LastException = lastException;
		}
		catch
		{
		}
	}

	private static string BuildCrashReport(Exception ex, string source)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		AppendCrashHeader(stringBuilder, source);
		try
		{
			stringBuilder.Append(ExceptionToString(ex));
		}
		catch (Exception ex2)
		{
			stringBuilder.AppendLine("[ExceptionToString failed]");
			stringBuilder.AppendLine(SafeExceptionToString(ex2));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("[Original exception fallback]");
			stringBuilder.AppendLine(SafeExceptionToString(ex));
		}
		AppendThreadPoolDiagnostics(stringBuilder);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("Actions history:");
		try
		{
			string log = LifecycleLogger.GetLog();
			if (string.IsNullOrEmpty(log))
			{
				stringBuilder.AppendLine("<empty>");
			}
			else
			{
				stringBuilder.AppendLine(log);
			}
		}
		catch (Exception ex3)
		{
			stringBuilder.AppendLine("<LifecycleLogger.GetLog failed>");
			stringBuilder.AppendLine(SafeExceptionToString(ex3));
		}
		stringBuilder.AppendLine("App Settings:");
		AppendSafe(stringBuilder, "P", () => SharedSettings.Current.AdsProductPurchased);
		AppendSafe(stringBuilder, "FPGC", () => SharedSettings.Current.FreePeriodGoodConnections);
		AppendSafe(stringBuilder, "CC", () => SharedSettings.Current.CodingsCounter);
		AppendSafe(stringBuilder, "Version", () => App.Version + "/" + App.Build);
		AppendSafe(stringBuilder, "PrVersion", () => ProfileV2Model.GetCurrentVersion());
		AppendSafe(stringBuilder, "Market", () => PlatformHelper.AppMarket);
		AppendSafe(stringBuilder, "MarketTag", () => PlatformHelper.AppMarketTag);
		AppendSafe(stringBuilder, "OrigCulture", () => App.LocalizationManager.DefaultCulture);
		AppendSafe(stringBuilder, "OrigUICulture", () => App.LocalizationManager.CurrentCulture);
		AppendSafe(stringBuilder, "OS version", () => DeviceInfo.VersionString);
		AppendSafe(stringBuilder, "Platform", () => DeviceInfo.Platform);
		AppendSafe(stringBuilder, "Idiom", () => DeviceInfo.Idiom);
		AppendSafe(stringBuilder, "DeviceModel", () => DeviceInfo.Model);
		AppendSafe(stringBuilder, "DeviceManufacturer", () => DeviceInfo.Manufacturer);
		AppendSafe(stringBuilder, "DeviceName", () => DeviceInfo.Name);
		AppendSafe(stringBuilder, "FrameworkDescription", () => RuntimeInformation.FrameworkDescription);
		AppendSafe(stringBuilder, "RuntimeIdentifier", () => RuntimeInformation.RuntimeIdentifier);
		AppendSafe(stringBuilder, "OSArchitecture", () => RuntimeInformation.OSArchitecture);
		AppendSafe(stringBuilder, "ProcessArchitecture", () => RuntimeInformation.ProcessArchitecture);
		AppendSafe(stringBuilder, "Is64BitProcess", () => Environment.Is64BitProcess);
		AppendSafe(stringBuilder, "ProcessorCount", () => Environment.ProcessorCount);
		AppendSafe(stringBuilder, "ProcessId", () => Environment.ProcessId);
		AppendSafe(stringBuilder, "EnvironmentVersion", () => Environment.Version);
		AppendSafe(stringBuilder, "TargetFramework", () => AppContext.TargetFrameworkName);
		AppendSafe(stringBuilder, "EnvironmentTickCount64", () => Environment.TickCount64);
		AppendSafe(stringBuilder, "ManagedMemoryBytes", () => GC.GetTotalMemory(forceFullCollection: false));
		AppendSafe(stringBuilder, "ManagedThreadId", () => Environment.CurrentManagedThreadId);
		AppendSafe(stringBuilder, "ThreadName", () => Thread.CurrentThread.Name);
		AppendSafe(stringBuilder, "IsThreadPoolThread", () => Thread.CurrentThread.IsThreadPoolThread);
		AppendSafe(stringBuilder, "ThreadState", () => Thread.CurrentThread.ThreadState);
		AppendSafe(stringBuilder, "SynchronizationContext", () => SynchronizationContext.Current?.GetType().FullName);
		if (OperatingSystem.IsAndroid())
		{
			AppendSafe(stringBuilder, "LocationPermission", () => PlatformHelper.DroidService.HasLocationPermission);
			AppendSafe(stringBuilder, "StoragePermission", () => PlatformHelper.DroidService.HasStoragePermission);
			AppendSafe(stringBuilder, "BluetoothPermission", () => PlatformHelper.DroidService.HasBluetoothPermission);
			AppendSafe(stringBuilder, "InstallSource", () => PlatformHelper.DroidService?.GetInstallSourceString());
		}
		else
		{
			AppendSafe(stringBuilder, "RunningOnMac", () => PlatformHelper.IOSService.IsiOSApplicationOnMac);
		}
		return stringBuilder.ToString();
	}

	private static string BuildMinimalCrashReport(Exception ex, string source, Exception reportException)
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		try
		{
			AppendCrashHeader(stringBuilder, source);
			stringBuilder.AppendLine("=== ORIGINAL EXCEPTION ===");
			stringBuilder.AppendLine(SafeExceptionToString(ex));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=== CRASH LOGGER EXCEPTION ===");
			stringBuilder.AppendLine(SafeExceptionToString(reportException));
			try
			{
				stringBuilder.AppendLine();
				AppendThreadPoolDiagnostics(stringBuilder);
			}
			catch
			{
			}
		}
		catch
		{
			return "Car Scanner Crash Report\r\nCrash report generation failed completely.";
		}
		return stringBuilder.ToString();
	}

	public static string ExceptionToString(Exception? ex)
	{
		if (ex == null)
		{
			return "<null>\r\n";
		}
		StringBuilder stringBuilder = new StringBuilder(4096);
		AppendException(stringBuilder, ex, 0);
		return stringBuilder.ToString();
	}

	private static void AppendException(StringBuilder sb, Exception ex, int level)
	{
		if (ex == null)
		{
			sb.AppendLine("<null exception>");
			return;
		}
		if (level > 32)
		{
			sb.AppendLine("[Maximum exception nesting level reached]");
			return;
		}
		string text = new string(' ', level * 2);
		try
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 2, stringBuilder);
			handler.AppendFormatted(text);
			handler.AppendLiteral("--- Exception level ");
			handler.AppendFormatted(level);
			handler.AppendLiteral(" ---");
			stringBuilder2.AppendLine(ref handler);
			AppendExceptionProperty(sb, text, "Type", () => ex.GetType().FullName);
			AppendExceptionProperty(sb, text, "AssemblyQualifiedType", () => ex.GetType().AssemblyQualifiedName);
			AppendExceptionProperty(sb, text, "Message", () => ex.Message);
			AppendExceptionProperty(sb, text, "HResult", () => $"0x{ex.HResult:X8}");
			AppendExceptionProperty(sb, text, "Source", () => ex.Source);
			AppendExceptionProperty(sb, text, "HelpLink", () => ex.HelpLink);
			AppendExceptionProperty(sb, text, "TargetSite", () => ex.TargetSite?.ToString());
			AppendExceptionProperty(sb, text, "TargetDeclaringType", () => ex.TargetSite?.DeclaringType?.FullName);
			stringBuilder = sb;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder);
			handler.AppendFormatted(text);
			handler.AppendLiteral("FullException:");
			stringBuilder3.AppendLine(ref handler);
			try
			{
				AppendMultiline(sb, text + "  ", ex.ToString());
			}
			catch (Exception ex2)
			{
				stringBuilder = sb;
				StringBuilder stringBuilder4 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(33, 2, stringBuilder);
				handler.AppendFormatted(text);
				handler.AppendLiteral("  ");
				handler.AppendLiteral("<Exception.ToString() failed: ");
				handler.AppendFormatted(SafeTypeAndMessage(ex2));
				handler.AppendLiteral(">");
				stringBuilder4.AppendLine(ref handler);
			}
			try
			{
				if (ex.Data != null && ex.Data.Count > 0)
				{
					stringBuilder = sb;
					StringBuilder stringBuilder5 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder);
					handler.AppendFormatted(text);
					handler.AppendLiteral("Data:");
					stringBuilder5.AppendLine(ref handler);
					foreach (DictionaryEntry datum in ex.Data)
					{
						try
						{
							string value = datum.Key?.ToString() ?? "<null>";
							string value2 = datum.Value?.ToString() ?? "<null>";
							sb.Append(text);
							sb.Append("  ");
							sb.Append(value);
							sb.Append(" = ");
							sb.AppendLine(value2);
						}
						catch (Exception ex3)
						{
							sb.AppendLine(text + "  <Data item formatting failed: " + SafeTypeAndMessage(ex3) + ">");
						}
					}
				}
			}
			catch (Exception ex4)
			{
				sb.AppendLine(text + "Data: <enumeration failed: " + SafeTypeAndMessage(ex4) + ">");
			}
			try
			{
				if (!string.IsNullOrWhiteSpace(ex.StackTrace))
				{
					stringBuilder = sb;
					StringBuilder stringBuilder6 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder);
					handler.AppendFormatted(text);
					handler.AppendLiteral("StackTrace:");
					stringBuilder6.AppendLine(ref handler);
					AppendMultiline(sb, text + "  ", ex.StackTrace);
				}
				else
				{
					stringBuilder = sb;
					StringBuilder stringBuilder7 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder);
					handler.AppendFormatted(text);
					handler.AppendLiteral("StackTrace: <null>");
					stringBuilder7.AppendLine(ref handler);
				}
			}
			catch (Exception ex5)
			{
				sb.AppendLine(text + "StackTrace: <failed: " + SafeTypeAndMessage(ex5) + ">");
			}
			if (ex is ReflectionTypeLoadException ex6)
			{
				try
				{
					Exception[] loaderExceptions = ex6.LoaderExceptions;
					if (loaderExceptions != null && loaderExceptions.Length != 0)
					{
						int num = 0;
						Exception[] array = loaderExceptions;
						foreach (Exception ex7 in array)
						{
							if (ex7 != null)
							{
								stringBuilder = sb;
								StringBuilder stringBuilder8 = stringBuilder;
								handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder);
								handler.AppendFormatted(text);
								handler.AppendLiteral("LoaderException[");
								handler.AppendFormatted(num++);
								handler.AppendLiteral("]:");
								stringBuilder8.AppendLine(ref handler);
								AppendException(sb, ex7, level + 1);
							}
						}
					}
				}
				catch (Exception ex8)
				{
					sb.AppendLine(text + "LoaderExceptions logging failed: " + SafeTypeAndMessage(ex8));
				}
			}
			if (ex is AggregateException { InnerExceptions: not null } ex9 && ex9.InnerExceptions.Count > 0)
			{
				int num3 = 0;
				{
					foreach (Exception innerException in ex9.InnerExceptions)
					{
						if (innerException != null)
						{
							stringBuilder = sb;
							StringBuilder stringBuilder9 = stringBuilder;
							handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder);
							handler.AppendFormatted(text);
							handler.AppendLiteral("Inner Aggregate[");
							handler.AppendFormatted(num3++);
							handler.AppendLiteral("]:");
							stringBuilder9.AppendLine(ref handler);
							AppendException(sb, innerException, level + 1);
						}
					}
					return;
				}
			}
			if (ex.InnerException != null)
			{
				stringBuilder = sb;
				StringBuilder stringBuilder10 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder);
				handler.AppendFormatted(text);
				handler.AppendLiteral("InnerException:");
				stringBuilder10.AppendLine(ref handler);
				AppendException(sb, ex.InnerException, level + 1);
			}
		}
		catch (Exception ex10)
		{
			try
			{
				sb.AppendLine(text + "[Error while building exception string: " + SafeExceptionToString(ex10) + "]");
			}
			catch
			{
			}
		}
	}

	private static void AppendExceptionProperty(StringBuilder sb, string indent, string name, Func<object> getter)
	{
		try
		{
			object obj = getter();
			sb.Append(indent);
			sb.Append(name);
			sb.Append(": ");
			sb.AppendLine(obj?.ToString() ?? "<null>");
		}
		catch (Exception ex)
		{
			sb.Append(indent);
			sb.Append(name);
			sb.Append(": <failed: ");
			sb.Append(SafeTypeAndMessage(ex));
			sb.AppendLine(">");
		}
	}

	private static void AppendSafe(StringBuilder sb, string name, Func<object> getter)
	{
		try
		{
			object obj = getter();
			sb.Append(name);
			sb.Append('=');
			sb.AppendLine(obj?.ToString() ?? "<null>");
		}
		catch (Exception ex)
		{
			sb.Append(name);
			sb.Append("=<failed: ");
			sb.Append(SafeTypeAndMessage(ex));
			sb.AppendLine(">");
		}
	}

	private static string SafeValue(Func<object> getter)
	{
		try
		{
			return getter()?.ToString() ?? "<null>";
		}
		catch (Exception ex)
		{
			return "<failed: " + SafeTypeAndMessage(ex) + ">";
		}
	}

	private static void AppendMultiline(StringBuilder sb, string indent, string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			sb.Append(indent);
			sb.AppendLine("<empty>");
			return;
		}
		try
		{
			string[] array = text.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				sb.Append(indent);
				sb.AppendLine("<empty>");
				return;
			}
			string[] array2 = array;
			foreach (string value in array2)
			{
				sb.Append(indent);
				sb.AppendLine(value);
			}
		}
		catch (Exception ex)
		{
			sb.Append(indent);
			sb.Append("<multiline formatting failed: ");
			sb.Append(SafeTypeAndMessage(ex));
			sb.AppendLine(">");
		}
	}

	private static string SafeExceptionToString(Exception ex)
	{
		if (ex == null)
		{
			return "<null>";
		}
		try
		{
			return ex.ToString();
		}
		catch
		{
			try
			{
				return SafeTypeAndMessage(ex);
			}
			catch
			{
				return "<Exception formatting failed>";
			}
		}
	}

	private static string SafeTypeAndMessage(Exception ex)
	{
		if (ex == null)
		{
			return "<null>";
		}
		string text;
		try
		{
			text = ex.GetType().FullName ?? ex.GetType().Name;
		}
		catch
		{
			text = "<unknown exception type>";
		}
		string text2;
		try
		{
			text2 = ex.Message ?? "<null>";
		}
		catch
		{
			text2 = "<Message getter failed>";
		}
		return text + ": " + text2;
	}
}
