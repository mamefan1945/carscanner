using System;
using System.Threading;
using System.Threading.Tasks;

namespace CarScannerMaui.Common;

public sealed class LongOperationManager
{
	private readonly object _gate = new object();

	private Task? _currentTask;

	private CancellationTokenSource? _cts;

	public OperationState State { get; private set; }

	public Exception? LastError { get; private set; }

	public bool IsRunning => State == OperationState.Running;

	public bool IsCompletedSuccessfully
	{
		get
		{
			if (State == OperationState.Completed)
			{
				return LastError == null;
			}
			return false;
		}
	}

	public Task StartOrJoinAsync(Func<CancellationToken, Task> work, bool restartIfCompleted = false)
	{
		lock (_gate)
		{
			if (_currentTask == null || (_currentTask.IsCompleted & restartIfCompleted))
			{
				_cts?.Dispose();
				_cts = new CancellationTokenSource();
				State = OperationState.Running;
				LastError = null;
				_currentTask = Task.Run(async () =>
				{
					try
					{
						await work(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
						State = (_cts.IsCancellationRequested ? OperationState.Canceled : OperationState.Completed);
					}
					catch (OperationCanceledException)
					{
						State = OperationState.Canceled;
						throw;
					}
					catch (Exception lastError)
					{
						LastError = lastError;
						State = OperationState.Faulted;
						throw;
					}
				});
			}
			return _currentTask;
		}
	}

	public Task WaitAsync()
	{
		lock (_gate)
		{
			return _currentTask ?? Task.CompletedTask;
		}
	}

	public bool TryCancel()
	{
		lock (_gate)
		{
			if (_cts == null || _cts.IsCancellationRequested)
			{
				return false;
			}
			_cts.Cancel();
			return true;
		}
	}
}
