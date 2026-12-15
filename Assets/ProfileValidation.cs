// Validation for local preferences. PlayerPrefs is user-editable and is not a secure store.
public static class ProfileValidation
{
    public static int Range(int value, int minimum, int maximum)
    {
        return value < minimum ? minimum : value > maximum ? maximum : value;
    }

    public static float Unit(float value, float fallback)
    {
        if (float.IsNaN(value) || float.IsInfinity(value)) return fallback;
        return value < 0 ? 0 : value > 1 ? 1 : value;
    }
}
