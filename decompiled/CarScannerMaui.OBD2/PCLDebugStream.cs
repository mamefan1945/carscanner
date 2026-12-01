using System;
using System.Buffers;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2;

public sealed class PCLDebugStream : IDisposable
{
	private readonly struct LogCommand
	{
		public LogCommandKind Kind { get; }

		public byte[]? Buffer { get; }

		public int Count { get; }

		public TaskCompletionSource<bool>? Completion { get; }

		private LogCommand(LogCommandKind kind, byte[]? buffer, int count, TaskCompletionSource<bool>? completion)
		{
			Kind = kind;
			Buffer = buffer;
			Count = count;
			Completion = completion;
		}

		public static LogCommand CreateWrite(byte[] buffer, int count)
		{
			return new LogCommand(LogCommandKind.Write, buffer, count, null);
		}

		public static LogCommand CreateFlush(TaskCompletionSource<bool> completion)
		{
			return new LogCommand(LogCommandKind.Flush, null, 0, completion);
		}

		public static LogCommand CreateClose(TaskCompletionSource<bool> completion)
		{
			return new LogCommand(LogCommandKind.Close, null, 0, completion);
		}

		public static LogCommand CreateDispose(TaskCompletionSource<bool> completion)
		{
			return new LogCommand(LogCommandKind.Dispose, null, 0, completion);
		}
	}

	private enum LogCommandKind
	{
		Write,
		Flush,
		Close,
		Dispose
	}

	private static PCLDebugStream _instance;

	private const long MaxFileSizeBytes = 10485760L;

	private const long TrimmedFileSizeBytes = 6291456L;

	private const int FileStreamBufferSize = 65536;

	private readonly string _filePath;

	private readonly Channel<LogCommand> _channel;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Task _workerTask;

	private readonly Encoding _encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private volatile bool _disposed;

	public static PCLDebugStream CurrentInstance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PCLDebugStream();
			}
			return _instance;
		}
	}

	public static string GetFilepath()
	{
		return FileSystemHelper.GetLocalFilePath("log.txt");
	}

	public PCLDebugStream()
	{
		_filePath = FileSystemHelper.GetLocalFilePath("log.txt");
		_channel = Channel.CreateUnbounded<LogCommand>(new UnboundedChannelOptions
		{
			SingleReader = true,
			SingleWriter = false,
			AllowSynchronousContinuations = false
		});
		_workerTask = Task.Run((Func<Task?>)ProcessQueueAsync);
	}

	public void Write(string data)
	{
		if (!_disposed && data != null && data.Length != 0)
		{
			EnqueueWrite(Encoding.UTF8.GetBytes(data));
		}
	}

	public void Write(byte[] data)
	{
		if (!_disposed && data != null && data.Length != 0)
		{
			EnqueueWrite(data);
		}
	}

	public async Task WriteWithFlushAsync(byte[] data)
	{
		if (!_disposed && data != null && data.Length != 0)
		{
			EnqueueWrite(data);
			await FlushAsyncInternal().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task WriteWithFlushAsync(string data)
	{
		if (_disposed || string.IsNullOrEmpty(data))
		{
			await FlushAsyncInternal().ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		EnqueueWrite(data);
		await FlushAsyncInternal().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task WriteAsync(byte[] data)
	{
		if (!_disposed && data != null && data.Length != 0)
		{
			EnqueueWrite(data);
			await Task.CompletedTask;
		}
	}

	public void WriteByte(byte b)
	{
		if (!_disposed)
		{
			byte[] array = ArrayPool<byte>.Shared.Rent(1);
			array[0] = b;
			LogCommand command = LogCommand.CreateWrite(array, 1);
			if (!_channel.Writer.TryWrite(command))
			{
				ReturnWriteCommandBuffer(in command);
			}
		}
	}

	public async Task WriteAsync(string s)
	{
		if (!_disposed && !string.IsNullOrEmpty(s))
		{
			EnqueueWrite(s);
			await Task.CompletedTask;
		}
	}

	public async Task WriteLineAsync(string s)
	{
		if (!_disposed)
		{
			if (s == null)
			{
				s = string.Empty;
			}
			EnqueueWrite(s + Environment.NewLine);
			await Task.CompletedTask;
		}
	}

	public void Flush()
	{
		if (_disposed)
		{
			return;
		}
		try
		{
			FlushAsyncInternal().GetAwaiter().GetResult();
		}
		catch
		{
		}
	}

	public void Close()
	{
		if (_disposed)
		{
			return;
		}
		try
		{
			TaskCompletionSource<bool> taskCompletionSource = CreateTcs();
			LogCommand item = LogCommand.CreateClose(taskCompletionSource);
			if (_channel.Writer.TryWrite(item))
			{
				taskCompletionSource.Task.GetAwaiter().GetResult();
			}
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			TaskCompletionSource<bool> taskCompletionSource = CreateTcs();
			_channel.Writer.TryWrite(LogCommand.CreateDispose(taskCompletionSource));
			try
			{
				taskCompletionSource.Task.GetAwaiter().GetResult();
			}
			catch
			{
			}
			_channel.Writer.TryComplete();
			try
			{
				_workerTask.GetAwaiter().GetResult();
			}
			catch
			{
			}
		}
		finally
		{
			_cts.Cancel();
			_cts.Dispose();
		}
		GC.SuppressFinalize(this);
	}

	~PCLDebugStream()
	{
		Dispose();
	}

	private void EnqueueWrite(byte[] data)
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(data.Length);
		Buffer.BlockCopy(data, 0, array, 0, data.Length);
		LogCommand command = LogCommand.CreateWrite(array, data.Length);
		if (!_channel.Writer.TryWrite(command))
		{
			ReturnWriteCommandBuffer(in command);
		}
	}

	private void EnqueueWrite(string s)
	{
		int byteCount = _encoding.GetByteCount(s);
		byte[] array = ArrayPool<byte>.Shared.Rent(byteCount);
		int bytes = _encoding.GetBytes(s, 0, s.Length, array, 0);
		LogCommand command = LogCommand.CreateWrite(array, bytes);
		if (!_channel.Writer.TryWrite(command))
		{
			ReturnWriteCommandBuffer(in command);
		}
	}

	private async Task FlushAsyncInternal()
	{
		if (_disposed)
		{
			return;
		}
		try
		{
			TaskCompletionSource<bool> tcs = CreateTcs();
			LogCommand item = LogCommand.CreateFlush(tcs);
			await _channel.Writer.WriteAsync(item).ConfigureAwait(continueOnCapturedContext: false);
			await tcs.Task.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
	}

	private async Task ProcessQueueAsync()
	{
		FileStream stream = null;
		try
		{
			_ = 5;
			try
			{
				await foreach (LogCommand item in _channel.Reader.ReadAllAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false))
				{
					LogCommand command = item;
					switch (command.Kind)
					{
					case LogCommandKind.Write:
						try
						{
							stream = EnsureStreamOpened(stream);
							if (stream != null)
							{
								await stream.WriteAsync(command.Buffer, 0, command.Count, _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
							}
						}
						catch
						{
						}
						finally
						{
							ReturnWriteCommandBuffer(in command);
						}
						break;
					case LogCommandKind.Flush:
						try
						{
							if (stream != null)
							{
								await stream.FlushAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
							}
						}
						catch
						{
						}
						finally
						{
							command.Completion?.TrySetResult(result: true);
						}
						break;
					case LogCommandKind.Close:
						try
						{
							if (stream != null)
							{
								try
								{
									await stream.FlushAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
								}
								catch
								{
								}
								try
								{
									stream.Dispose();
								}
								catch
								{
								}
								stream = null;
							}
						}
						finally
						{
							command.Completion?.TrySetResult(result: true);
						}
						break;
					case LogCommandKind.Dispose:
						try
						{
							if (stream != null)
							{
								try
								{
									await stream.FlushAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
								}
								catch
								{
								}
								try
								{
									stream.Dispose();
								}
								catch
								{
								}
								stream = null;
							}
						}
						finally
						{
							command.Completion?.TrySetResult(result: true);
						}
						goto end_IL_003f;
					}
				}
				goto end_IL_002f;
				end_IL_003f:;
			}
			catch
			{
				goto end_IL_002f;
			}
			end_IL_002f:;
		}
		finally
		{
			if (stream != null)
			{
				try
				{
					await stream.FlushAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
				try
				{
					stream.Dispose();
				}
				catch
				{
				}
			}
		}
	}

	private FileStream? EnsureStreamOpened(FileStream? currentStream)
	{
		if (currentStream != null)
		{
			return currentStream;
		}
		try
		{
			EnsureDirectoryExists();
			TrimFileIfNeeded();
			FileStream fileStream = new FileStream(_filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read, 65536, FileOptions.Asynchronous | FileOptions.SequentialScan);
			fileStream.Seek(0L, SeekOrigin.End);
			return fileStream;
		}
		catch
		{
			return null;
		}
	}

	private void EnsureDirectoryExists()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(_filePath);
			if (!string.IsNullOrWhiteSpace(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
		}
		catch
		{
		}
	}

	private void TrimFileIfNeeded()
	{
		try
		{
			if (!File.Exists(_filePath) || new FileInfo(_filePath).Length <= 10485760)
			{
				return;
			}
			string text = _filePath + ".trimtmp";
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch
			{
			}
			using (FileStream fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 65536, FileOptions.SequentialScan))
			{
				using FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None, 65536, FileOptions.SequentialScan);
				long offset = Math.Max(0L, fileStream.Length - 6291456);
				fileStream.Seek(offset, SeekOrigin.Begin);
				fileStream.CopyTo(fileStream2, 65536);
				fileStream2.Flush();
			}
			try
			{
				File.Delete(_filePath);
			}
			catch
			{
			}
			try
			{
				File.Move(text, _filePath);
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private static TaskCompletionSource<bool> CreateTcs()
	{
		return new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
	}

	private static void ReturnWriteCommandBuffer(in LogCommand command)
	{
		if (command.Kind == LogCommandKind.Write && command.Buffer != null)
		{
			try
			{
				ArrayPool<byte>.Shared.Return(command.Buffer);
			}
			catch
			{
			}
		}
	}
}
