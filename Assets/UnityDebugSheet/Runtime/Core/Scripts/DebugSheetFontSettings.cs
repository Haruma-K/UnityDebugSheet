using UnityEngine;
using UnityEngine.UI;

namespace UnityDebugSheet
{
    public sealed class DebugSheetFontSettings
    {
        public DebugSheetFontSettings(Font overrideFont, float fontSizeScale)
        {
            OverrideFont = overrideFont;
            FontSizeScale = fontSizeScale;
        }

        public Font OverrideFont { get; }
        public float FontSizeScale { get; }

        /// <summary>
        ///     Applies the font and scales the current font size. Call once per text component.
        /// </summary>
        public void ApplyTo(Text text)
        {
            if (text == null)
                return;

            if (OverrideFont != null)
                text.font = OverrideFont;

            var scaleFontSize = !Mathf.Approximately(FontSizeScale, 1f);
            if (scaleFontSize)
                text.fontSize = Mathf.FloorToInt(text.fontSize * FontSizeScale);

            var scaledUp = scaleFontSize && FontSizeScale > 1f;
            if (text.font == null || (OverrideFont == null && !scaledUp))
                return;

            // Changing the font or increasing its size can hide all text if one line no longer fits.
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
