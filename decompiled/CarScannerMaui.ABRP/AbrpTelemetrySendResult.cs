namespace CarScannerMaui.ABRP;

public readonly struct AbrpTelemetrySendResult
{
	public bool Success { get; }

	public bool IsEmpty { get; }

	public int? HttpStatusCode { get; }

	public string? Error { get; }

	private AbrpTelemetrySendResult(bool success, bool isEmpty, int? httpStatusCode, string? error)
	{
		Success = success;
		IsEmpty = isEmpty;
		HttpStatusCode = httpStatusCode;
		Error = error;
	}

	public static AbrpTelemetrySendResult Ok(int httpStatusCode)
	{
		return new AbrpTelemetrySendResult(success: true, isEmpty: false, httpStatusCode, null);
	}

	public static AbrpTelemetrySendResult Empty()
	{
		return new AbrpTelemetrySendResult(success: true, isEmpty: true, null, null);
	}

	public static AbrpTelemetrySendResult Fail(string error)
	{
		return new AbrpTelemetrySendResult(success: false, isEmpty: false, null, error);
	}
}
