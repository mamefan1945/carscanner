using System.IO;
using System.Threading.Tasks;

namespace CarScannerMaui.Common;

public interface IPhotoPickerService
{
	Task<Stream> GetImageStreamAsync();
}
