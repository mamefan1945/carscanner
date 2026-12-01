using System.Threading.Tasks;

namespace CarScannerMaui.Common;

public sealed class QueueDrainGate
{
	private readonly object _sync = new object();

	private TaskCompletionSource<bool> _drainedTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

	public QueueDrainGate()
	{
		_drainedTcs.TrySetResult(result: true);
	}

	public Task WaitForCommandQueue()
	{
		lock (_sync)
		{
			return _drainedTcs.Task;
		}
	}

	public void NotifyWorkScheduled()
	{
		lock (_sync)
		{
			if (_drainedTcs.Task.IsCompleted)
			{
				_drainedTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			}
		}
	}

	public void NotifyQueueDrained()
	{
		lock (_sync)
		{
			_drainedTcs.TrySetResult(result: true);
		}
	}
}
