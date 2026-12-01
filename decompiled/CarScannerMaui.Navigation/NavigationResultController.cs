using System;
using System.Threading;
using System.Threading.Tasks;

namespace CarScannerMaui.Navigation;

public sealed class NavigationResultController<TResult>
{
	private NavigationResultSource<TResult>? _source;

	private int _completionStarted;

	public void Initialize(NavigationResultSource<TResult> source)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		NavigationResultSource<TResult> navigationResultSource = Interlocked.CompareExchange(ref _source, source, null);
		if (navigationResultSource == null || navigationResultSource == source)
		{
			return;
		}
		throw new InvalidOperationException("Navigation result source has already been initialized with a different source.");
	}

	public async Task CompleteAndGoBackAsync(TResult result, bool animate = true)
	{
		NavigationResultSource<TResult> source = GetSource();
		if (Interlocked.CompareExchange(ref _completionStarted, 1, 0) != 0)
		{
			return;
		}
		try
		{
			await AppNavigation.GoBackAsync(animate);
			source.TrySetResult(result);
		}
		catch (Exception exception)
		{
			source.TrySetException(exception);
		}
	}

	public void CompleteDefaultIfPending()
	{
		NavigationResultSource<TResult> source = _source;
		if (source != null && Interlocked.CompareExchange(ref _completionStarted, 1, 0) == 0)
		{
			source.TrySetDefaultResult();
		}
	}

	public void CompleteIfPending(TResult result)
	{
		NavigationResultSource<TResult> source = _source;
		if (source != null && Interlocked.CompareExchange(ref _completionStarted, 1, 0) == 0)
		{
			source.TrySetResult(result);
		}
	}

	private NavigationResultSource<TResult> GetSource()
	{
		return _source ?? throw new InvalidOperationException("Navigation result source has not been initialized. ApplyQueryAttributes was probably not called.");
	}
}
