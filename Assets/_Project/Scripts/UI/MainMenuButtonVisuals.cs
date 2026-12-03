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
        [SerializeField] private Color normalColor = new Color(0.84f, 0.80f, 0.74f, 0.90f);
        [SerializeField] private Color highlightedColor = new Color(0.95f, 0.74f, 0.36f, 1.0f);
        [SerializeField] private Color disabledColor = new Color(0.40f, 0.38f, 0.35f, 0.30f);

        [Header("Contorno Redondeado Animado")]
        [SerializeField] private Image selectionOutline;
        [SerializeField] private float hoverShiftX = 4f;
        [SerializeField] private float outlinePulseSpeed = 4.2f;

        private Text legacyText;
        private TMP_Text tmpText;
        private Button button;
        private RectTransform rectTransform;
        private Vector2 originalPosition;
        private bool isSelected = false;
        private bool isHovered = false;

        private void Awake()
        {
            button = GetComponent<Button>();
            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null) originalPosition = rectTransform.anchoredPosition;

            legacyText = GetComponentInChildren<Text>();
            tmpText = GetComponentInChildren<TMP_Text>();
            if (selectionOutline == null)
            {
                Transform t = transform.Find("SelectionOutline");
                if (t != null) selectionOutline = t.GetComponent<Image>();
            }
        }

        private void OnEnable()
        {
            isSelected = false;
            isHovered = false;
            ApplyVisualState(false);
        }

        private void Update()
        {
            if (selectionOutline == null) return;

            bool active = (isSelected || isHovered) && (button == null || button.interactable);
            if (active)
            {
                float pulse = (Mathf.Sin(Time.unscaledTime * outlinePulseSpeed) + 1f) * 0.5f;
                Color c = selectionOutline.color;
                c.a = Mathf.Lerp(0.48f, 0.95f, pulse);
                selectionOutline.color = c;
                float s = Mathf.Lerp(1.0f, 1.025f, pulse);
                selectionOutline.rectTransform.localScale = new Vector3(s, s, 1f);
            }
            else if (selectionOutline.color.a > 0.005f)
            {
                Color c = selectionOutline.color;
                c.a = Mathf.MoveTowards(c.a, 0f, 6f * Time.unscaledDeltaTime);
                selectionOutline.color = c;
                selectionOutline.rectTransform.localScale = Vector3.one;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button != null && !button.interactable) return;
            isHovered = true;
            ApplyVisualState(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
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
            ApplyVisualState(isHovered);
        }

        public void Refresh()
        {
            ApplyVisualState(isSelected || isHovered);
        }

        private void ApplyVisualState(bool active)
        {
            bool interactable = button == null || button.interactable;
            Color targetCol = !interactable ? disabledColor : (active ? highlightedColor : normalColor);

            if (legacyText != null) legacyText.color = targetCol;
            if (tmpText != null) tmpText.color = targetCol;

            if (selectionOutline != null)
            {
                Color outlineCol = highlightedColor;
                outlineCol.a = (active && interactable) ? 0.75f : 0f;
                selectionOutline.color = outlineCol;
            }

            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = originalPosition + new Vector2(active && interactable ? hoverShiftX : 0f, 0f);
            }
        }
    }
}
