using System;
using SkiaSharp;

namespace CarScannerMaui.Controls;

internal static class SKShadersCollection
{
	private static SKShader _AluminiumShader;

	private static SKShader _ChromeShader;

	private static SKShader _CarbonFiberShader;

	private static SKShader _CheckerboardShader;

	private static SKShader _BrushedMetalShader;

	private static SKShader _WoodGrainShader;

	private static SKShader _HoneycombShaderShader;

	private static SKShader _PerlinNoiseShader;

	private static SKShader _FineGridShader;

	private static SKShader _DiagonalGridShader;

	public static SKShader AluminiumShader
	{
		get
		{
			if (_AluminiumShader == null)
			{
				_AluminiumShader = CreateAluminumShader();
			}
			return _AluminiumShader;
		}
	}

	public static SKShader ChromeShader
	{
		get
		{
			if (_ChromeShader == null)
			{
				_ChromeShader = CreateChromeShader();
			}
			return _ChromeShader;
		}
	}

	public static SKShader CarbonFiberShader
	{
		get
		{
			if (_CarbonFiberShader == null)
			{
				_CarbonFiberShader = CreateCarbonFiberShader();
			}
			return _CarbonFiberShader;
		}
	}

	public static SKShader CheckerboardShader
	{
		get
		{
			if (_CheckerboardShader == null)
			{
				_CheckerboardShader = CreateCheckerboardShader(32f);
			}
			return _CheckerboardShader;
		}
	}

	public static SKShader BrushedMetalShader
	{
		get
		{
			if (_BrushedMetalShader == null)
			{
				_BrushedMetalShader = CreateBrushedMetalShader(32);
			}
			return _BrushedMetalShader;
		}
	}

	public static SKShader WoodGrainShader
	{
		get
		{
			if (_WoodGrainShader == null)
			{
				_WoodGrainShader = CreateWoodGrainShader();
			}
			return _WoodGrainShader;
		}
	}

	public static SKShader HoneycombShaderShader
	{
		get
		{
			if (_HoneycombShaderShader == null)
			{
				_HoneycombShaderShader = CreateHoneycombShader(32f);
			}
			return _HoneycombShaderShader;
		}
	}

	public static SKShader PerlinNoiseShader
	{
		get
		{
			if (_PerlinNoiseShader == null)
			{
				_PerlinNoiseShader = CreatePerlinNoiseShader(0.01f, 0.01f, 6, 7f);
			}
			return _PerlinNoiseShader;
		}
	}

	public static SKShader FineGridShader
	{
		get
		{
			if (_FineGridShader == null)
			{
				_FineGridShader = CreateFineGridShader(32f, 4f);
			}
			return _FineGridShader;
		}
	}

	public static SKShader DiagonalGridShader
	{
		get
		{
			if (_DiagonalGridShader == null)
			{
				_DiagonalGridShader = CreateDiagonalGridShader(32f, 4f);
			}
			return _DiagonalGridShader;
		}
	}

	public static SKShader GetShader(ShadersCollection shaderType)
	{
		return shaderType switch
		{
			ShadersCollection.Aluminum => AluminiumShader, 
			ShadersCollection.Chrome => ChromeShader, 
			ShadersCollection.CarbonFiber => CarbonFiberShader, 
			ShadersCollection.Checkerboard => CheckerboardShader, 
			ShadersCollection.BrushedMetal => BrushedMetalShader, 
			ShadersCollection.WoodGrain => WoodGrainShader, 
			ShadersCollection.Honeycomb => HoneycombShaderShader, 
			ShadersCollection.PerlinNoise => PerlinNoiseShader, 
			ShadersCollection.FineGrid => FineGridShader, 
			ShadersCollection.DiagonalGrid => DiagonalGridShader, 
			_ => null, 
		};
	}

	private static SKShader CreateAluminumShader(int width = 256, int height = 256)
	{
		using SKBitmap sKBitmap = new SKBitmap(width, height);
		using SKCanvas sKCanvas = new SKCanvas(sKBitmap);
		sKCanvas.Clear(SKColors.LightGray);
		using (SKPaint sKPaint = new SKPaint
		{
			Style = SKPaintStyle.Stroke,
			IsAntialias = false,
			StrokeWidth = 1f
		})
		{
			Random random = new Random();
			for (int num = 0; num < height; num++)
			{
				byte b2 = (byte)(200 + random.Next(-15, 15));
				sKPaint.Color = new SKColor(b2, b2, b2);
				sKCanvas.DrawLine(0f, num, width, num, sKPaint);
			}
		}
		using (SKPaint sKPaint2 = new SKPaint())
		{
			sKPaint2.Shader = SKShader.CreateLinearGradient(new SKPoint(0f, 0f), new SKPoint(0f, height), new SKColor[2]
			{
				SKColors.White.WithAlpha(50),
				SKColors.Black.WithAlpha(30)
			}, null, SKShaderTileMode.Clamp);
			sKCanvas.DrawRect(0f, 0f, width, height, sKPaint2);
		}
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}

	public static SKShader CreateChromeShader(int width = 256, int height = 256)
	{
		using SKBitmap sKBitmap = new SKBitmap(width, height);
		using SKCanvas sKCanvas = new SKCanvas(sKBitmap);
		sKCanvas.Clear(SKColors.White);
		using (SKPaint sKPaint = new SKPaint())
		{
			SKColor[] array = new SKColor[5]
			{
				SKColors.White,
				SKColors.LightGray,
				SKColors.DarkGray,
				SKColors.LightGray,
				SKColors.White
			};
			float[] array2 = new float[5] { 0f, 0.25f, 0.5f, 0.75f, 1f };
			sKPaint.Shader = SKShader.CreateRadialGradient(new SKPoint((float)width / 2f, (float)height / 2f), (float)width / 2f, array, array2, SKShaderTileMode.Clamp);
			sKCanvas.DrawRect(0f, 0f, width, height, sKPaint);
		}
		using (SKPaint sKPaint2 = new SKPaint
		{
			Style = SKPaintStyle.Stroke,
			StrokeWidth = 1f,
			Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 20),
			IsAntialias = false
		})
		{
			Random random = new Random();
			for (int num = 0; num < 50; num++)
			{
				int num2 = random.Next(height);
				sKCanvas.DrawLine(0f, num2, width, num2, sKPaint2);
			}
		}
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}

	public static SKShader CreateCarbonFiberShader(float scale = 1f)
	{
		int num = (int)(10f * scale);
		int num2 = num * 2;
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(num2, num2));
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(SKColors.Black);
		new SKColor(25, 25, 25);
		SKColor color = new SKColor(70, 70, 70);
		SKColor sKColor = new SKColor(120, 120, 120);
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true
		};
		for (int num3 = 0; num3 < 2; num3++)
		{
			float num4 = num3 * num;
			sKPaint.Color = color;
			canvas.DrawRect(0f, num4, num2, (float)num * 0.7f, sKPaint);
			SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, num4), new SKPoint(0f, num4 + (float)num * 0.7f), new SKColor[2]
			{
				sKColor.WithAlpha(80),
				SKColors.Transparent
			}, null, SKShaderTileMode.Clamp);
			sKPaint.Shader = shader;
			canvas.DrawRect(0f, num4, num2, (float)num * 0.7f, sKPaint);
			sKPaint.Shader = null;
		}
		for (int num5 = 0; num5 < 2; num5++)
		{
			float num6 = num5 * num;
			sKPaint.Color = color;
			canvas.DrawRect(num6, 0f, (float)num * 0.7f, num2, sKPaint);
			SKShader shader2 = SKShader.CreateLinearGradient(new SKPoint(num6, 0f), new SKPoint(num6 + (float)num * 0.7f, 0f), new SKColor[2]
			{
				sKColor.WithAlpha(70),
				SKColors.Transparent
			}, null, SKShaderTileMode.Clamp);
			sKPaint.Shader = shader2;
			canvas.DrawRect(num6, 0f, (float)num * 0.7f, num2, sKPaint);
			sKPaint.Shader = null;
		}
		using SKImage sKImage = sKSurface.Snapshot();
		using SKBitmap sKBitmap = new SKBitmap(num2, num2, SKColorType.Rgba8888, SKAlphaType.Premul);
		sKImage.ReadPixels(sKBitmap.Info, sKBitmap.GetPixels(), sKBitmap.RowBytes, 0, 0);
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}

	private static SKShader CreateCheckerboardShader(float squareSize)
	{
		int num = (int)Math.Ceiling(squareSize);
		using SKBitmap sKBitmap = new SKBitmap(num * 2, num * 2);
		using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
		{
			sKCanvas.Clear(SKColors.White);
			using SKPaint sKPaint = new SKPaint
			{
				IsAntialias = false,
				Style = SKPaintStyle.Fill,
				Color = SKColors.Black
			};
			sKCanvas.DrawRect(new SKRect(0f, 0f, num, num), sKPaint);
			sKCanvas.DrawRect(new SKRect(num, num, 2 * num, 2 * num), sKPaint);
		}
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}

	public static SKShader CreateBrushedMetalShader(int length, int blur = 4)
	{
		using SKBitmap sKBitmap = new SKBitmap(length, 1);
		using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
		{
			SKPaint sKPaint = new SKPaint();
			sKPaint.Shader = SKShader.CreateLinearGradient(new SKPoint(0f, 0f), new SKPoint(length, 0f), new SKColor[3]
			{
				SKColors.LightGray,
				SKColors.DarkGray,
				SKColors.LightGray
			}, new float[3] { 0f, 0.5f, 1f }, SKShaderTileMode.Clamp);
			using SKPaint sKPaint2 = sKPaint;
			sKCanvas.DrawRect(0f, 0f, length, 1f, sKPaint2);
		}
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Clamp);
	}

	public static SKShader CreateWoodGrainShader(int width = 64, int rings = 6)
	{
		using SKBitmap sKBitmap = new SKBitmap(width, width);
		using SKCanvas sKCanvas = new SKCanvas(sKBitmap);
		sKCanvas.Clear(SKColors.BurlyWood);
		using SKPaint sKPaint = new SKPaint
		{
			Style = SKPaintStyle.Stroke,
			StrokeWidth = (float)width / ((float)rings * 10f),
			Color = SKColors.SaddleBrown
		};
		for (int num = 1; num < rings; num++)
		{
			float num2 = (float)num * ((float)width / (float)rings);
			sKCanvas.DrawCircle((float)width / 2f, (float)width / 2f, num2, sKPaint);
		}
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}

	public static SKShader CreateHoneycombShader(float cellSize)
	{
		int num = (int)Math.Ceiling(cellSize * 2f);
		int num2 = (int)Math.Ceiling(cellSize * 1.732f);
		using SKBitmap sKBitmap = new SKBitmap(num, num2);
		using SKCanvas sKCanvas = new SKCanvas(sKBitmap);
		sKCanvas.Clear(SKColors.Transparent);
		using SKPaint sKPaint = new SKPaint
		{
			Style = SKPaintStyle.Stroke,
			StrokeWidth = 1f,
			IsAntialias = true,
			Color = SKColors.Black
		};
		float num3 = (float)num / 2f;
		float num4 = (float)num2 / 2f;
		SKPath sKPath = new SKPath();
		for (int num5 = 0; num5 < 6; num5++)
		{
			float num6 = (float)(Math.PI / 3.0 * (double)num5 - Math.PI / 6.0);
			float num7 = num3 + cellSize * (float)Math.Cos(num6);
			float num8 = num4 + cellSize * (float)Math.Sin(num6);
			if (num5 == 0)
			{
				sKPath.MoveTo(num7, num8);
			}
			else
			{
				sKPath.LineTo(num7, num8);
			}
		}
		sKPath.Close();
		sKCanvas.DrawPath(sKPath, sKPaint);
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}

	public static SKShader CreatePerlinNoiseShader(float freqX, float freqY, int octaves, float seed)
	{
		return SKShader.CreatePerlinNoiseFractalNoise(freqX, freqY, octaves, seed);
	}

	public static SKShader CreateFineGridShader(float spacing, float lineWidth)
	{
		int num = (int)Math.Ceiling(spacing);
		SKBitmap sKBitmap = new SKBitmap(num, num);
		using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
		{
			sKCanvas.Clear(SKColors.Transparent);
			using SKPaint sKPaint = new SKPaint
			{
				Style = SKPaintStyle.Stroke,
				StrokeWidth = lineWidth,
				IsAntialias = false,
				Color = SKColors.Black
			};
			sKCanvas.DrawLine(0f, 0f, num, 0f, sKPaint);
			sKCanvas.DrawLine(0f, 0f, 0f, num, sKPaint);
		}
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}

	public static SKShader CreateDiagonalGridShader(float spacing, float lineWidth)
	{
		int num = (int)Math.Ceiling(spacing);
		SKBitmap sKBitmap = new SKBitmap(num, num);
		using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
		{
			sKCanvas.Clear(SKColors.Transparent);
			using SKPaint sKPaint = new SKPaint
			{
				Style = SKPaintStyle.Stroke,
				StrokeWidth = lineWidth,
				IsAntialias = false,
				Color = SKColors.Black
			};
			sKCanvas.DrawLine(0f, num, num, 0f, sKPaint);
			sKCanvas.DrawLine(0f, 0f, num, num, sKPaint);
		}
		return SKShader.CreateBitmap(sKBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
	}
}
