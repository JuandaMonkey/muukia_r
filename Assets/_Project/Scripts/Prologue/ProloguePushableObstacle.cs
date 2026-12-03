using System.Collections;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Obstáculo interactuable apartable dentro de los restos del autobús (Obstáculo 2 en PR03_Restos).
    /// Al presionar E se desliza lateralmente abriendo paso libre hacia el parabrisas roto y actualiza el checkpoint seguro.
    /// </summary>
    public sealed class ProloguePushableObstacle : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [Header("Desplazamiento")]
        [SerializeField] private Vector3 localSlideOffset = new Vector3(-0.58f, 0f, 0f);
        [SerializeField] private float slideDuration = 0.75f;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip slideClip;
        [SerializeField] private PrologueWreckDirector director;

        private bool cleared;
        private bool sliding;

        public void Configure(PrologueWreckDirector wreckDirector, TextTableSO table, AudioSource src, AudioClip clip)
        {
            director = wreckDirector;
            textTable = table;
            sfxSource = src;
            slideClip = clip;
        }

        public string GetInteractionPrompt()
        {
            if (cleared || sliding) return string.Empty;
            return TextLookup.Resolve("pr.prompt.push_luggage", textTable, "Apartar equipaje");
        }

        public void Interact(GameObject interactor)
        {
            if (cleared || sliding) return;
            StartCoroutine(SlideRoutine());
        }

        private IEnumerator SlideRoutine()
        {
            sliding = true;
            if (sfxSource != null && slideClip != null)
            {
                sfxSource.PlayOneShot(slideClip, 0.85f);
            }

            Vector3 startPos = transform.localPosition;
            Vector3 endPos = startPos + localSlideOffset;
            float elapsed = 0f;
            float dur = Mathf.Max(0.15f, slideDuration);
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / dur));
                transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }

            transform.localPosition = endPos;
            sliding = false;
            cleared = true;
            InventoryFlags.SetFlag(PrologueMetrics.FlagObstacle2Cleared, true);
            director?.NotifyObstacle2Cleared();
        }
    }
}
