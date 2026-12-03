using UnityEngine;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Vincula un TMP_Text a una clave de TextTableSO y actualiza automáticamente al cambiar el idioma.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class LocalizedTextTMP : MonoBehaviour
    {
        [SerializeField] private string textKey;
        [SerializeField] private TextTableSO textTable;

        private TMP_Text targetText;

        private void Awake()
        {
            targetText = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            GameSettings.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            GameSettings.Changed -= Refresh;
        }

        public void Configure(string key, TextTableSO table = null)
        {
            textKey = key;
            if (table != null) textTable = table;
            Refresh();
        }

        public void Refresh()
        {
            if (targetText == null) targetText = GetComponent<TMP_Text>();
            if (targetText == null || string.IsNullOrEmpty(textKey)) return;

            if (textTable != null) TextLookup.RegisterTable(textTable);
            targetText.text = TextLookup.Resolve(textKey, textTable);
        }
    }
}
