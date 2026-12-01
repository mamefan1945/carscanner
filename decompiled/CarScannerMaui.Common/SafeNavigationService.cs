using System;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.Common;

public static class SafeNavigationService
{
	private static readonly SemaphoreSlim _navLock = new SemaphoreSlim(1, 1);

	public static async Task<bool> RunAsync(Func<Task> navOp, bool dropIfNotResumed = true, CancellationToken ct = default(CancellationToken))
	{
		if (!PlatformHelper.CommonService.IsAppResumed)
		{
			return !dropIfNotResumed && false;
		}
		await _navLock.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!PlatformHelper.CommonService.IsAppResumed)
			{
				return false;
			}
			await MainThread.InvokeOnMainThreadAsync(async () =>
			{
				await navOp().ConfigureAwait(continueOnCapturedContext: false);
			});
			return true;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			_navLock.Release();
		}
	}
}
