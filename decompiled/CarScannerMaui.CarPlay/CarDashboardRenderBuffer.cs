using System;
using SkiaSharp;

namespace CarScannerMaui.CarPlay;

internal sealed class CarDashboardRenderBuffer : IDisposable
{
	private SKBitmap? _bitmap;

	private SKCanvas? _canvas;

	private int _width;

	private int _height;

	public SKBitmap Bitmap => _bitmap ?? throw new InvalidOperationException("Render buffer is not initialized.");

	public SKCanvas Begin(int width, int height)
	{
		if (_bitmap == null || _canvas == null || _width != width || _height != height)
		{
			Recreate(width, height);
		}
		_canvas.Clear(SKColors.Transparent);
		return _canvas;
	}

	private void Recreate(int width, int height)
	{
		_canvas?.Dispose();
		_bitmap?.Dispose();
		_width = width;
		_height = height;
		SKImageInfo sKImageInfo = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
		_bitmap = new SKBitmap(sKImageInfo);
		_canvas = new SKCanvas(_bitmap);
	}

	public void Dispose()
	{
		_canvas?.Dispose();
		_bitmap?.Dispose();
		_canvas = null;
		_bitmap = null;
	}
}
