using UnityEngine;

internal sealed class EscapeBotProfile
{
    public int Cleared { get; private set; }
    public readonly float[] Hue = new float[2];
    public readonly float[] Saturation = new float[2];
    public readonly int[,] Styles = new int[2, 3];

    public EscapeBotProfile()
    {
        Cleared = Mathf.Clamp(PlayerPrefs.GetInt("EscapeBot.Cleared"), 0, OutpostLevel.Count);
        for (int robot = 0; robot < 2; robot++)
        {
            Hue[robot] = PlayerPrefs.GetFloat(Key(robot, "Hue"), robot == 0 ? 0.51f : 0.09f);
            Saturation[robot] = PlayerPrefs.GetFloat(Key(robot, "Sat"), 0.75f);
            for (int slot = 0; slot < 3; slot++)
                Styles[robot, slot] = Mathf.Clamp(PlayerPrefs.GetInt(Key(robot, "Style" + slot)), 0, Options(slot));
        }
    }

    public Color Paint(int robot) => Color.HSVToRGB(Hue[robot], Saturation[robot], 0.92f);
    public int Options(int slot) => (Cleared + 2 - slot) / 3;

    public void Clear(int level)
    {
        if (level <= Cleared)
            return;
        Cleared = level;
        PlayerPrefs.SetInt("EscapeBot.Cleared", Cleared);
        PlayerPrefs.Save();
    }

    public void Save(int robot)
    {
        PlayerPrefs.SetFloat(Key(robot, "Hue"), Hue[robot]);
        PlayerPrefs.SetFloat(Key(robot, "Sat"), Saturation[robot]);
        for (int slot = 0; slot < 3; slot++)
            PlayerPrefs.SetInt(Key(robot, "Style" + slot), Styles[robot, slot]);
        PlayerPrefs.Save();
    }

    private static string Key(int robot, string item) => "EscapeBot." + robot + "." + item;
}
