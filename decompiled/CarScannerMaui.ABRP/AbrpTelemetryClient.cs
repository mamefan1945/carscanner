using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.ABRP;

public sealed class AbrpTelemetryClient
{
	private const string BaseUrl = "https://api.iternio.com/2";

	private const string TelemetryEndpoint = "https://api.iternio.com/2/app/tlm";

	private readonly HttpClient _httpClient;

	[BabelProtect]
	private static string a()
	{
		return af.a(22940);
	}

	public AbrpTelemetryClient()
	{
		_httpClient = HttpDownloader.Client;
	}

	private void FixChargingState(List<AbrpTelemetryPoint> points)
	{
		if (points != null && points.Count != 0 && points.Any((AbrpTelemetryPoint abrpTelemetryPoint) => abrpTelemetryPoint.PointType == ABRPRoles.chargingState && abrpTelemetryPoint.IntValue > 0))
		{
			points.RemoveAll((AbrpTelemetryPoint abrpTelemetryPoint) => abrpTelemetryPoint.PointType == ABRPRoles.chargingState && abrpTelemetryPoint.IntValue == 0);
		}
	}

	public async Task<AbrpTelemetrySendResult> SendBatchAsync(string vehicleToken, List<AbrpTelemetryPoint> points, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(a()))
		{
			return AbrpTelemetrySendResult.Fail("ABRP apiKey is empty.");
		}
		if (string.IsNullOrWhiteSpace(vehicleToken))
		{
			return AbrpTelemetrySendResult.Fail("ABRP vehicleToken is empty.");
		}
		if (points == null || points.Count == 0)
		{
			return AbrpTelemetrySendResult.Empty();
		}
		FixChargingState(points);
		if (points.Count == 0)
		{
			return AbrpTelemetrySendResult.Empty();
		}
		using HttpContent content = AbrpTelemetryV2JsonContentFactory.CreateBatchContent(points);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api.iternio.com/2/app/tlm")
		{
			Content = content
		};
		request.Headers.TryAddWithoutValidation("X-ABRP-SESSION", a());
		request.Headers.TryAddWithoutValidation("X-TLM-TOKEN", vehicleToken);
		try
		{
			using HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return AbrpTelemetrySendResult.Ok((int)response.StatusCode);
			}
			string responseText = null;
			try
			{
				responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
			}
			return AbrpTelemetrySendResult.Fail($"ABRP v2 telemetry send failed. HTTP {(int)response.StatusCode} {response.ReasonPhrase}. {responseText}");
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			return AbrpTelemetrySendResult.Fail(ex3.Message);
		}
	}
}
