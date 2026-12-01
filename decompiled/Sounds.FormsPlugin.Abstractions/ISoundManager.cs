using System;
using System.Threading.Tasks;

namespace Sounds.FormsPlugin.Abstractions;

public interface ISoundManager
{
	string Filename { get; set; }

	bool IsPlaying { get; }

	event EventHandler FinishedPlaying;

	Task Play();

	Task Stop();

	Task Pause();

	Task Volume(double volume);
}
