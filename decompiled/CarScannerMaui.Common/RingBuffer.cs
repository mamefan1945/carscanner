using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace CarScannerMaui.Common;

public class RingBuffer<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>
{
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly RingBuffer<T> _buf;

		private int _idx;

		public T Current => _buf._buffer[(_buf._head + _idx) & _buf._mask];

		object IEnumerator.Current => Current;

		internal Enumerator(RingBuffer<T> buf)
		{
			_buf = buf;
			_idx = -1;
		}

		public bool MoveNext()
		{
			return ++_idx < _buf._count;
		}

		public void Reset()
		{
			_idx = -1;
		}

		public void Dispose()
		{
		}
	}

	private T[] _buffer;

	private int _head;

	private int _count;

	private object lockObject = new object();

	private int _mask => _buffer.Length - 1;

	public int Count => _count;

	public int Capacity => _buffer.Length;

	public T this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			if ((uint)index >= (uint)_count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return _buffer[(_head + index) & _mask];
		}
	}

	public RingBuffer(int capacity = 128)
	{
		if (capacity <= 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		_buffer = new T[RoundUpPow2(capacity)];
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T GetFirstItem()
	{
		if (_count != 0)
		{
			return _buffer[_head];
		}
		return ThrowEmpty();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T GetLastItem()
	{
		if (_count != 0)
		{
			return _buffer[(_head + _count - 1) & _mask];
		}
		return ThrowEmpty();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void InsertFirstItem(T item)
	{
		lock (lockObject)
		{
			EnsureCapacityForOneMore();
			_head = (_head - 1) & _mask;
			_buffer[_head] = item;
			_count++;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void AddLastItem(T item)
	{
		lock (lockObject)
		{
			EnsureCapacityForOneMore();
			_buffer[(_head + _count) & _mask] = item;
			_count++;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T RemoveFirstItem()
	{
		lock (lockObject)
		{
			T firstItem = GetFirstItem();
			_buffer[_head] = default;
			_head = (_head + 1) & _mask;
			_count--;
			return firstItem;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T RemoveLastItem()
	{
		lock (lockObject)
		{
			int num = (_head + _count - 1) & _mask;
			T result = ((_count == 0) ? ThrowEmpty() : _buffer[num]);
			_buffer[num] = default;
			_count--;
			return result;
		}
	}

	public void Clear()
	{
		lock (lockObject)
		{
			Array.Clear(_buffer, 0, _buffer.Length);
			_head = (_count = 0);
		}
	}

	private void InternalCopyToArray(T[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0 || arrayIndex + _count > array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		if (_count != 0)
		{
			if (_head + _count <= _buffer.Length)
			{
				Array.Copy(_buffer, _head, array, arrayIndex, _count);
				return;
			}
			int num = _buffer.Length - _head;
			Array.Copy(_buffer, _head, array, arrayIndex, num);
			Array.Copy(_buffer, 0, array, arrayIndex + num, _count - num);
		}
	}

	public T[] ToArrayFromPool()
	{
		lock (lockObject)
		{
			if (_count == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = ArrayPool<T>.Shared.Rent(_count);
			InternalCopyToArray(array, 0);
			return array;
		}
	}

	public List<T> ToListFromPool()
	{
		lock (lockObject)
		{
			if (_count == 0)
			{
				return ListPool<T>.Rent();
			}
			List<T> list = ListPool<T>.Rent();
			if (list == null)
			{
				list = new List<T>(_count);
			}
			list.AddRange(this);
			return list;
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void EnsureCapacityForOneMore()
	{
		if (_count >= _buffer.Length)
		{
			Grow();
		}
	}

	private void Grow()
	{
		T[] array = new T[_buffer.Length << 1];
		if (_head + _count <= _buffer.Length)
		{
			Array.Copy(_buffer, _head, array, 0, _count);
		}
		else
		{
			int num = _buffer.Length - _head;
			Array.Copy(_buffer, _head, array, 0, num);
			Array.Copy(_buffer, 0, array, num, _count - num);
		}
		_buffer = array;
		_head = 0;
	}

	private static int RoundUpPow2(int v)
	{
		v--;
		v |= v >> 1;
		v |= v >> 2;
		v |= v >> 4;
		v |= v >> 8;
		v |= v >> 16;
		v++;
		return v;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static T ThrowEmpty()
	{
		throw new InvalidOperationException("RingBuffer is empty.");
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T GetItemAt(int index)
	{
		return this[index];
	}
}
