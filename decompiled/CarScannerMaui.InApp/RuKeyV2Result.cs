namespace CarScannerMaui.InApp;

public sealed class RuKeyV2Result
{
	public string Status { get; init; } = "CONNECTION_ERROR";

	public string? Error { get; init; }

	public string? Message { get; init; }

	public long? Expiration { get; init; }

	public string? ActivationMode { get; init; }

	public int? ActivationsLeft { get; init; }

	public int? ActivationsCount { get; init; }

	public int? ActivationsLimit { get; init; }

	public string? MaskedEmail { get; init; }

	public long? CodeExpiresAt { get; init; }

	public long? RetryAfter { get; init; }

	public int? AttemptsLeft { get; init; }

	public bool CanTransfer { get; init; }

	public bool IsSuccess
	{
		get
		{
			string status = Status;
			if (status == "VALID" || status == "ACTIVATED")
			{
				return true;
			}
			return false;
		}
	}

	public bool IsTransportOrProtocolError
	{
		get
		{
			string status = Status;
			if (status == "CONNECTION_ERROR" || status == "PROTOCOL_ERROR")
			{
				return true;
			}
			return false;
		}
	}

	public bool IsAuthoritativeLicenseRejection
	{
		get
		{
			switch (Status)
			{
			case "WRONG_DEVICE":
			case "INVALID_KEY":
			case "EXPIRED":
				return true;
			default:
				return false;
			}
		}
	}

	public static RuKeyV2Result Failure(string status, string? error = null)
	{
		return new RuKeyV2Result
		{
			Status = status,
			Error = error
		};
	}
}
