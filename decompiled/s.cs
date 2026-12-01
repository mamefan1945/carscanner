using CarScannerMaui.Common;

[BabelRename]
internal interface s : r
{
	void Create(uint historySize, uint keepAddBufferBefore, uint matchMaxLen, uint keepAddBufferAfter);

	uint GetMatches(uint[] distances);

	void Skip(uint num);
}
