using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MUUKIA
{
    /// <summary>Cierre fijo del capítulo: línea placeholder de Sofi, negro, tenábaris y créditos.</summary>
    public sealed class ChapterEndSequence : MonoBehaviour
    {
        [SerializeField] private DialogueSequenceSO sofiVoicePlaceholder;
        [SerializeField] private AudioSource tenabarisAudio;
        [SerializeField] private AudioClip tenabarisPlaceholder;
        [SerializeField] private CanvasGroup blackGroup;
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private TextTableSO textTable;

        public void Configure(DialogueSequenceSO voice, AudioSource audio, AudioClip tenabaris, CanvasGroup black,
            TMP_Text credits, TextTableSO table)
        {
            sofiVoicePlaceholder = voice; tenabarisAudio = audio; tenabarisPlaceholder = tenabaris;
            blackGroup = black; creditsText = credits; textTable = table;
        }

        private void Start()
        {
            PlayerMovement movement = FindAnyObjectByType<PlayerMovement>();
            if (movement != null) movement.enabled = false;
            PlayerLook look = FindAnyObjectByType<PlayerLook>();
            if (look != null) look.enabled = false;
            if (tenabarisAudio != null && tenabarisPlaceholder != null)
            {
                tenabarisAudio.clip = tenabarisPlaceholder;
                tenabarisAudio.loop = true;
                tenabarisAudio.Play();
            }
            if (blackGroup != null) blackGroup.alpha = 0f;
            if (DialogueManager.Instance != null && sofiVoicePlaceholder != null)
                DialogueManager.Instance.PlaySequence(sofiVoicePlaceholder, ShowCredits);
            else StartCoroutine(VoicePlaceholderDelay());
        }

        private IEnumerator VoicePlaceholderDelay()
        {
            yield return new WaitForSeconds(2.5f);
            ShowCredits();
        }

        private void ShowCredits()
        {
            if (blackGroup != null) blackGroup.alpha = 1f;
            if (creditsText != null)
                creditsText.text = TextLookup.Resolve("ch01.end.credits.pending", textTable, "MUUKIA — FIN DEL CAPÍTULO 1\n\nGracias por jugar");
            StartCoroutine(ReturnToMainMenuRoutine());
        }

        private IEnumerator ReturnToMainMenuRoutine()
        {
            yield return new WaitForSeconds(4.5f);
            if (SceneTransitionManager.Instance != null)
                SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_MAIN_MENU, 0.8f);
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneTransitionManager.SCENE_MAIN_MENU);
        }
    }
}
