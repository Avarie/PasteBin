namespace pasteBin.Models
{
    /// <summary>Colour theme a paste was written in; it is shown in the same theme.</summary>
    public static class Theme
    {
        public const string Light = "light";
        public const string Dark = "dark";

        public static bool IsValid(string? value) => value is Light or Dark;
    }
}
