namespace CarScannerMaui.Coding;

public enum CodingRequestResult
{
	Success,
	WrongAccessKey,
	WrongConditions,
	UnknownError,
	WrongDate,
	CodingPatternRefused,
	InitialDataIncorrect,
	WrongDevice,
	InitialDataEmpty,
	WrongInputValue,
	CodingPatternEmpty,
	WrongSeed,
	NotSupported,
	NoData,
	ELMBufferFull,
	OperationInProgress
}
