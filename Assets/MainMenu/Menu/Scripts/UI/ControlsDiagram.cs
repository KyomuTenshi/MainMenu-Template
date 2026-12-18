using UnityEngine;
using UnityEngine.UI;

namespace MenuKit
{
    /// <summary>
    /// Controls page: shows the keyboard + mouse or the gamepad diagram, whichever the player uses now.
    /// Gamepad button names follow Xbox, PlayStation or Nintendo.
    /// </summary>
    public class ControlsDiagram : MonoBehaviour
    {
        public GameObject keyboardDiagram;
        public GameObject gamepadDiagram;
        public Image gamepadImage;
        public Sprite xboxSprite;
        public Sprite playStationSprite;
        public Sprite nintendoSprite;
        [Tooltip("Button labels under the gamepad callout titles. / Подписи кнопок под заголовками сносок геймпада")]
        public Text[] buttonLabels;
        // Labels in buttonLabels order, one array per gamepad family
        public string[] xbox;
        public string[] playStation;
        public string[] nintendo;

        InputScheme shown = (InputScheme)(-1);

        void OnEnable() => Refresh(true);
        void Update() => Refresh(false);

        void Refresh(bool force)
        {
            InputScheme scheme = InputSchemes.Current;
            if (!force && scheme == shown) return;
            shown = scheme;

            bool pad = scheme != InputScheme.KeyboardMouse;
            if (keyboardDiagram != null) keyboardDiagram.SetActive(!pad);
            if (gamepadDiagram != null) gamepadDiagram.SetActive(pad);
            if (!pad || buttonLabels == null) return;

            if (gamepadImage != null)
            {
                Sprite sprite = scheme == InputScheme.PlayStation ? playStationSprite : scheme == InputScheme.Nintendo ? nintendoSprite : xboxSprite;
                if (sprite != null) gamepadImage.sprite = sprite;
            }

            string[] names = scheme == InputScheme.PlayStation ? playStation : scheme == InputScheme.Nintendo ? nintendo : xbox;
            for (int i = 0; i < buttonLabels.Length && names != null && i < names.Length; i++)
                if (buttonLabels[i] != null) buttonLabels[i].text = Loc.T(names[i]);
        }
    }
}
