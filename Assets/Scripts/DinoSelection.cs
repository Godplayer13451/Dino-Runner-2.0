using UnityEngine;

public static class DinoSelection
{
    public const int Spinosaurus = 0;
    public const int Deinonychus = 1;

    public static int SelectedIndex { get; private set; } = Spinosaurus;

    public static void Select(int index)
    {
        SelectedIndex = index == Deinonychus ? Deinonychus : Spinosaurus;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        SelectedIndex = Spinosaurus;
    }
}
