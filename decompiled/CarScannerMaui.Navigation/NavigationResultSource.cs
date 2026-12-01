using System;
using System.Threading.Tasks;

namespace CarScannerMaui.Navigation;

public sealed class NavigationResultSource<TResult>
{
	private readonly TaskCompletionSource<TResult> _source = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);

	public Task<TResult> Task => _source.Task;

	public bool TrySetResult(TResult result)
	{
		return _source.TrySetResult(result);
	}

	public bool TrySetDefaultResult()
	{
		return _source.TrySetResult(default);
	}

	public bool TrySetException(Exception exception)
	{
		ArgumentNullException.ThrowIfNull(exception, "exception");
		return _source.TrySetException(exception);
	}
}
