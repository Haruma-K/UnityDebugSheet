using UnityEngine;
using UnityEngine.UI;

namespace UnityDebugSheet
{
    public sealed class DebugSheetFontSettings
    {
        public DebugSheetFontSettings(Font font, float fontSizeScale)
        {
            Font = font;
            FontSizeScale = fontSizeScale;
        }

        public Font Font { get; }
        public float FontSizeScale { get; }

        /// <summary>
        ///     Applies the font and scales the current font size. Call once per text component.
        /// </summary>
        public void ApplyTo(Text text)
        {
            if (text == null)
                return;

            if (Font != null)
                text.font = Font;

            if (!Mathf.Approximately(FontSizeScale, 1f))
                text.fontSize = Mathf.FloorToInt(text.fontSize * FontSizeScale);
        }
    }
}
