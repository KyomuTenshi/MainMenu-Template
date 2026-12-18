using UnityEngine;
using UnityEngine.UI;

namespace MenuKit
{
    /// <summary>One save-slot card: title, progress, date, play time and a free details line, or "No Data".</summary>
    public class SaveSlotView : MonoBehaviour
    {
        public Image card;
        public Color filledTint = Color.white;
        public Color emptyTint = new Color(0.76f, 0.76f, 0.78f, 0.95f);
        public GameObject dataRoot;
        public Text nameText;
        public Text levelText;
        public Text dateValue;
        public Text playTimeValue;
        public Text locationValue;
        public Text noDataText;
        public SavedStamp stamp;

        public SaveRecord Record { get; private set; }

        public void Show(SaveRecord record)
        {
            Record = record;
            bool has = record != null;
            if (card != null) card.color = has ? filledTint : emptyTint;
            if (dataRoot != null) dataRoot.SetActive(has);
            if (noDataText != null) noDataText.gameObject.SetActive(!has);
            if (!has) return;
            if (nameText != null) nameText.text = string.IsNullOrEmpty(record.title) ? Loc.T("Сохранение") + " " + (record.slot + 1) : record.title;
            if (levelText != null)
            {
                levelText.text = record.progress ?? string.Empty;
                levelText.gameObject.SetActive(!string.IsNullOrEmpty(record.progress));
            }
            if (dateValue != null) dateValue.text = record.SavedAtText;
            if (playTimeValue != null) playTimeValue.text = SaveSystem.FormatTime(record.playSeconds);
            if (locationValue != null) locationValue.text = string.IsNullOrEmpty(record.details) ? "—" : record.details;
        }
    }
}
