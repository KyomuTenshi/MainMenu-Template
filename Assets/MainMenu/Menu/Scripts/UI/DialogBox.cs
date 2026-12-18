using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace MenuKit
{
    /// <summary>Paper note dialog: a message, optional record details and up to three horizontal options.</summary>
    public class DialogBox : MonoBehaviour
    {
        public ScreenPanel panel;
        public Text message;
        public Text detailLabels;
        public Text detailValues;
        public GameObject detailsRoot;
        public MenuList options;
        public RectTransform sheet;
        public float sheetHeightPlain = 396f;
        public float sheetHeightDetails = 560f;

        Action<int> callback;
        public bool IsOpen { get; private set; }

        public void Open(string text, string[] choices, Action<int> onChoice, int defaultIndex = 0,
                         string labels = null, string values = null)
        {
            IsOpen = true;
            callback = onChoice;
            if (nameField != null) nameField.gameObject.SetActive(inputMode);
            message.text = Loc.T(text);
            bool hasDetails = !string.IsNullOrEmpty(labels);
            if (detailsRoot != null) detailsRoot.SetActive(hasDetails);
            if (detailLabels != null) detailLabels.text = labels ?? string.Empty;
            if (detailValues != null) detailValues.text = values ?? string.Empty;
            if (sheet != null) sheet.sizeDelta = new Vector2(sheet.sizeDelta.x, hasDetails ? sheetHeightDetails : sheetHeightPlain);

            for (int i = 0; i < options.items.Count; i++)
            {
                var item = options.items[i];
                bool used = i < choices.Length;
                item.gameObject.SetActive(used);
                if (!used) continue;
                item.SetLabel(Loc.T(choices[i]));
                int captured = i;
                item.onSubmit = () => Choose(captured);
            }
            LayoutOptions(choices.Length);
            options.onCancel = () => Choose(choices.Length - 1);
            panel.Show();
            options.ClearSelection();
            options.Activate(Mathf.Clamp(defaultIndex, 0, choices.Length - 1));
            options.Intro(0.12f);
            MenuAudio.Play(Sfx.PageTurn, 0.8f);
        }

        void LayoutOptions(int count)
        {
            const float spacing = 230f;
            float start = -(count - 1) * spacing * 0.5f;
            int n = 0;
            foreach (var item in options.items)
            {
                if (!item.gameObject.activeSelf) continue;
                options.SetHomeX(item, start + n * spacing);
                n++;
            }
        }

        void Choose(int index)
        {
            if (!IsOpen) return;
            IsOpen = false;
            inputMode = false;
            options.Deactivate();
            panel.Hide();
            var cb = callback; callback = null;
            cb?.Invoke(index);
        }

        public bool HandleInput()
        {
            if (!IsOpen) return false;
            if (inputMode)
            {
                // While typing a name, letters, Space and Backspace belong to the text field: only Enter / Esc and the pad act.
                var kb = Keyboard.current; var pad = Gamepad.current;
                if ((kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)) || (pad != null && pad.buttonSouth.wasPressedThisFrame)) { MenuAudio.Play(Sfx.Confirm, 0.7f); Choose(0); }
                else if ((kb != null && kb.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) { MenuAudio.Play(Sfx.Back); Choose(1); }
                MenuInput.Consume();
                return true;
            }
            return options.HandleInput();
        }

        // ---------- Save name ----------
        InputField nameField;
        bool inputMode;

        /// <summary>Asks for a name (for example of a new save). onDone gets the typed name, the default when left empty, or null on cancel.</summary>
        public void OpenInput(string text, string defaultName, Action<string> onDone)
        {
            EnsureField();
            inputMode = true;
            nameField.text = defaultName;
            Open(text, new[] { "Принять", "Отмена" }, choice =>
            {
                string v = nameField.text.Trim();
                nameField.DeactivateInputField();
                nameField.gameObject.SetActive(false);
                onDone?.Invoke(choice == 0 ? (v.Length > 0 ? v : defaultName) : null);
            });
            nameField.gameObject.SetActive(true);
            nameField.Select();
            nameField.ActivateInputField();
            StartCoroutine(SelectAllNextFrame());
        }

        System.Collections.IEnumerator SelectAllNextFrame()
        {
            yield return null;
            if (nameField == null || !inputMode) yield break;
            nameField.selectionAnchorPosition = 0;
            nameField.selectionFocusPosition = nameField.text.Length;
            nameField.ForceLabelUpdate();
        }

        void EnsureField()
        {
            if (nameField != null) return;
            Transform band = message.transform.parent;
            var go = new GameObject("Name Input", typeof(RectTransform), typeof(Image), typeof(InputField));
            var rt = (RectTransform)go.transform;
            rt.SetParent(band, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 12f);
            rt.sizeDelta = new Vector2(560f, 56f);
            var bg = go.GetComponent<Image>();
            bg.color = new Color(message.color.r, message.color.g, message.color.b, 0.08f);
            Text MakeText(string n, FontStyle style, float alpha)
            {
                var t = new GameObject(n, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
                t.transform.SetParent(rt, false);
                t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
                t.rectTransform.offsetMin = new Vector2(16f, 4f); t.rectTransform.offsetMax = new Vector2(-16f, -4f);
                t.font = message.font; t.fontSize = Mathf.Max(26, Mathf.RoundToInt(message.fontSize * 0.9f)); t.fontStyle = style;
                t.color = new Color(message.color.r, message.color.g, message.color.b, alpha);
                t.alignment = TextAnchor.MiddleCenter; t.supportRichText = false; t.raycastTarget = false;
                return t;
            }
            nameField = go.GetComponent<InputField>();
            nameField.textComponent = MakeText("Text", FontStyle.Normal, 1f);
            var ph = MakeText("Placeholder", FontStyle.Italic, 0.45f);
            ph.text = Loc.T("Название сохранения");
            nameField.placeholder = ph;
            nameField.characterLimit = 24;
            nameField.lineType = InputField.LineType.SingleLine;
            nameField.targetGraphic = bg;
            var colors = nameField.colors; colors.normalColor = colors.highlightedColor = colors.selectedColor = Color.white; nameField.colors = colors;
            nameField.selectionColor = new Color(message.color.r, message.color.g, message.color.b, 0.25f);
            go.SetActive(false);
        }
    }
}
