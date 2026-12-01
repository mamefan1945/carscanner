using System.IO;
using CarScannerMaui.Common;

[BabelRename]
internal interface r
{
	void SetStream(Stream inStream);

	void Init();

	void ReleaseStream();

	byte GetIndexByte(int index);

	uint GetMatchLen(int index, uint distance, uint limit);

	uint GetNumAvailableBytes();
}
