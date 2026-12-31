using UnityEngine;

public static class LevelSelection
{
    public const int SunsetCanyon = 0;
    public const int FernHollow = 1;
    public const int TarPits = 2;

    public static int SelectedIndex { get; private set; } = SunsetCanyon;

    public static void Select(int index)
    {
        SelectedIndex = index >= SunsetCanyon && index <= TarPits ? index : SunsetCanyon;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        SelectedIndex = SunsetCanyon;
    }
}
