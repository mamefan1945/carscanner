namespace CarScannerMaui.OBD2;

public delegate void ResponseDecodedDelegate(OBDRequest request, byte[] data, bool decodeResult, string responseHeader);
