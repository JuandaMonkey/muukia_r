using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Resalta visualmente las opciones del menu al pasar el cursor o navegar con teclado.
    /// Inspirado en menus de Silent Hill y Resident Evil de PS2:
    /// - Color calido anaranjado/rojizo al seleccionar.
    /// - Ligero desplazamiento o prefix indicador.
    /// </summary>
    public class MainMenuButtonVisuals : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [Header("Colores")]
        [SerializeField] private Color normalColor = new Color(0.88f, 0.85f, 0.82f, 0.95f);
        [SerializeField] private Color highlightedColor = new Color(1.0f, 0.65f, 0.22f, 1.0f);
        [SerializeField] private Color disabledColor = new Color(0.40f, 0.38f, 0.35f, 0.30f);

        [Header("Desplazamiento al seleccionar")]
        [SerializeField] private float hoverShiftX = 8f;

        private Text legacyText;
        private TMP_Text tmpText;
        private Button button;
        private RectTransform rectTransform;
        private Vector2 originalPosition;
        private bool isSelected = false;

        private void Awake()
        {
            button = GetComponent<Button>();
            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null) originalPosition = rectTransform.anchoredPosition;

            legacyText = GetComponentInChildren<Text>();
            tmpText = GetComponentInChildren<TMP_Text>();
        }

        private void OnEnable()
        {
            ApplyVisualState(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button != null && !button.interactable) return;
            ApplyVisualState(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isSelected) ApplyVisualState(false);
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (button != null && !button.interactable) return;
            isSelected = true;
            ApplyVisualState(true);

            MainMenuController ctrl = GetComponentInParent<MainMenuController>();
            if (ctrl != null) ctrl.PlayHoverSound();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            isSelected = false;
            ApplyVisualState(false);
        }

        public void Refresh()
        {
            ApplyVisualState(isSelected);
        }

        private void ApplyVisualState(bool active)
        {
            bool interactable = button == null || button.interactable;
            Color targetCol = !interactable ? disabledColor : (active ? highlightedColor : normalColor);

            if (legacyText != null) legacyText.color = targetCol;
            if (tmpText != null) tmpText.color = targetCol;

            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = originalPosition + new Vector2(active && interactable ? hoverShiftX : 0f, 0f);
            }
        }
    }
}
