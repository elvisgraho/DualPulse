namespace DualPulse.Core.Protocol;

// One button sent to games as another; To = None switches the button off. A remapped button no longer sends itself,
// and its target still sends itself, so two remaps can swap buttons.
public sealed record ButtonRemap(Buttons From, Buttons To)
{
	public static Buttons Apply(Buttons pressed, IReadOnlyList<ButtonRemap> remaps)
	{
		// Keep targets separate so swaps work regardless of order. Avoid boxing an enumerator per report.
		Buttons removed = Buttons.None;
		Buttons added = Buttons.None;
		for (int i = 0; i < remaps.Count; i++)
		{
			ButtonRemap remap = remaps[i];
			removed |= remap.From;
			if ((pressed & remap.From) != 0)
			{
				added |= remap.To;
			}
		}
		return (pressed & ~removed) | added;
	}
}
