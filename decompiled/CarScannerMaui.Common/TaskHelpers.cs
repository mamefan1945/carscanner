using System;
using System.Threading;
using System.Threading.Tasks;

namespace CarScannerMaui.Common;

public static class TaskHelpers
{
	public static Task TimeoutAfter(this Task task, TimeSpan timeout, CancellationToken cancellationToken = default(CancellationToken))
	{
		return task.WaitAsync(timeout, cancellationToken);
	}

	public static Task<TResult> TimeoutAfter<TResult>(this Task<TResult> task, TimeSpan timeout, CancellationToken cancellationToken = default(CancellationToken))
	{
		return task.WaitAsync(timeout, cancellationToken);
	}
}
