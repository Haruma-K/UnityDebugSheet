using UnityEngine;
using UnityEngine.UI;

namespace UnityDebugSheet
{
    public sealed class DebugSheetFontSettings
    {
        private const int MaxSizeAdjustments = 32;

        public DebugSheetFontSettings(Font overrideFont)
        {
            OverrideFont = overrideFont;
        }

        public Font OverrideFont { get; }

        /// <summary>
        ///     Applies the font and reduces its size if one line is too tall. Call once per text component.
        /// </summary>
        public void ApplyTo(Text text)
        {
            if (text == null || OverrideFont == null)
                return;

            text.font = OverrideFont;
            var rectHeight = text.rectTransform.rect.height;
            // The height may be unset before layout or unconstrained.
            if (rectHeight <= 0f)
                return;

            var lineHeight = GetLineHeight(text);
            if (lineHeight <= rectHeight || text.fontSize <= 1)
                return;

            var estimatedSize = Mathf.FloorToInt(text.fontSize * rectHeight / lineHeight);
            text.fontSize = Mathf.Clamp(estimatedSize, 1, text.fontSize);

            // Font metrics can round differently at the new size.
            for (var i = 0; i < MaxSizeAdjustments; i++)
            {
                if (GetLineHeight(text) <= rectHeight || text.fontSize <= 1)
                    break;

                text.fontSize--;
            }
        }

        private static float GetLineHeight(Text text)
        {
            var settings = text.GetGenerationSettings(Vector2.zero);
            settings.horizontalOverflow = HorizontalWrapMode.Overflow;
            return text.cachedTextGeneratorForLayout.GetPreferredHeight("Ag", settings) / text.pixelsPerUnit;
        }
    }
}
