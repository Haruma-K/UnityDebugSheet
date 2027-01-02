namespace UnityDebugSheet
{
    public interface IFontApplicable
    {
        /// <summary>
        ///     Called once for each new cell before its first setup when font settings are enabled.
        /// </summary>
        void ApplyFont(DebugSheetFontSettings settings);
    }
}
