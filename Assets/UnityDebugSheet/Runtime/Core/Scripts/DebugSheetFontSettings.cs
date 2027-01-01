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

            if (Font == null)
                return;

            // A taller font can be truncated entirely if the rect cannot fit even one line.
            var settings = text.GetGenerationSettings(Vector2.zero);
            settings.horizontalOverflow = HorizontalWrapMode.Overflow;
            var lineHeight = Mathf.Ceil(
                text.cachedTextGeneratorForLayout.GetPreferredHeight("Ag", settings) / text.pixelsPerUnit);

            var rect = text.rectTransform;
            if (rect.rect.height < lineHeight)
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, lineHeight);
        }
    }
}
