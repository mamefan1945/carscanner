namespace CarScannerMaui;

public interface IKeyPairStorage
{
	bool KeyExists(string key);

	bool GetBool(string key);

	void SetBool(string key, bool b);

	string GetString(string key);

	void SetString(string key, string s);

	long GetLong(string key);

	void SetLong(string key, long l);

	double GetDouble(string key);

	void SetDouble(string key, double d);
}
