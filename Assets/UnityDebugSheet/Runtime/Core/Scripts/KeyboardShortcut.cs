using System;
using UnityEngine;

namespace UnityDebugSheet
{
    [Serializable]
    public sealed class KeyboardShortcut
    {
        [SerializeField] private bool _enabled = true;

        [SerializeField] [Tooltip("Windows: Control / Mac: Command")]
        private bool _control = true;

        [SerializeField] [Tooltip("Windows: Alt / Mac: Option")]
        private bool _alt;

        [SerializeField] [Tooltip("Windows: Shift / Mac: Shift")]
        private bool _shift = true;

        [SerializeField] private KeyCode _key = KeyCode.D;

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        public bool Control
        {
            get => _control;
            set => _control = value;
        }

        public bool Alt
        {
            get => _alt;
            set => _alt = value;
        }

        public bool Shift
        {
            get => _shift;
            set => _shift = value;
        }

        public KeyCode Key
        {
            get => _key;
            set => _key = value;
        }

        public bool Evaluate()
        {
            if (!_enabled)
                return false;

            if (_control && !GetControlKey())
                return false;

            if (_alt && !InputAdapter.GetKey(KeyCode.LeftAlt) && !InputAdapter.GetKey(KeyCode.RightAlt))
                return false;

            if (_shift && !InputAdapter.GetKey(KeyCode.LeftShift) && !InputAdapter.GetKey(KeyCode.RightShift))
                return false;

            return InputAdapter.GetKeyDown(_key);
        }

        private static bool? s_usesCommandKey;
        private static bool UsesCommandKey => s_usesCommandKey ??= IsAppleOS(SystemInfo.operatingSystem);

        private static bool IsAppleOS(string os)
        {
            return os.StartsWith("Mac", StringComparison.OrdinalIgnoreCase)
                   || os.StartsWith("iOS", StringComparison.Ordinal)
                   || os.StartsWith("iPad", StringComparison.Ordinal)
                   || os.StartsWith("iPhone", StringComparison.Ordinal);
        }

        private bool GetControlKey()
        {
            if (UsesCommandKey)
            {
                return InputAdapter.GetKey(KeyCode.LeftCommand) || InputAdapter.GetKey(KeyCode.RightCommand);
            }

            return InputAdapter.GetKey(KeyCode.LeftControl) || InputAdapter.GetKey(KeyCode.RightControl);
        }
    }
}
