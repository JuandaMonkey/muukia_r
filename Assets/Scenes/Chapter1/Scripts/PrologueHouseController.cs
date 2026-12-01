using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Controlador narrativo de la Sección 1 — Casa de Gustavo.
    /// Gestiona la mañana tranquila en Sonora, los diálogos con Mamá y Sofi,
    /// la obtención y entrega significativa del espejo portátil, y la salida hacia el autobús.
    /// </summary>
    public class PrologueHouseController : MonoBehaviour
    {
        [Header("Personajes de la Escena")]
        [SerializeField] private Transform motherTransform;
        [SerializeField] private PS2CharacterAnimator motherAnimator;
        [SerializeField] private Transform sofiTransform;
        [SerializeField] private PS2CharacterAnimator sofiAnimator;

        [Header("Puntos de Movimiento")]
        [SerializeField] private Transform sofiNearGustavoPoint;
        [SerializeField] private Transform sofiExitDoorPoint;

        [Header("Objetos Narrativos Clave")]
        [SerializeField] private PrologueInteractableClue motherInteractable;
        [SerializeField] private GameObject motherCamcorderHeldProp;
        [SerializeField] private PrologueInteractableClue backpackInteractable;
        [SerializeField] private GameObject backpackMirrorProp;
        [SerializeField] private GameObject sofiMirrorHeldProp;
        [SerializeField] private Transform sofiRightHandSocket;
        [SerializeField] private PrologueInteractableClue sofiInteractable;
        [SerializeField] private PrologueInteractableClue frontExitDoor;
        [SerializeField] private Transform frontDoorHingePivot;
        [SerializeField] private PrologueFirstPersonHand playerHand;

        [Header("Audio")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip backpackZipClip;
        [SerializeField] private AudioClip mirrorChimeClip;
        [SerializeField] private AudioClip doorOpenClip;

        [Header("Escena Siguiente")]
        [SerializeField] private string nextBusSceneName = "CH01_Prologo_Autobus";

        private enum HouseStep
        {
            IntroDialogue,
            NeedMirrorFromBackpack,
            NeedToGiveMirrorToSofi,
            NeedCameraFromMother,
            ReadyToLeaveHouse,
            Transitioning
        }

        private HouseStep currentStep = HouseStep.IntroDialogue;
        private bool isBusy = false;

        private void Start()
        {
            if (RetroFogController.Instance != null)
            {
                RetroFogController.Instance.TransitionToHouse();
            }

            // En el Prólogo la videocámara permanece bloqueada hasta que Mamá la entrega
            PlayerPrefs.SetInt(VideoCameraRig.PrologueCameraUnlockedKey, 0);
            PlayerPrefs.Save();
            VideoCameraRig camRig = VideoCameraRig.Instance != null ? VideoCameraRig.Instance : FindAnyObjectByType<VideoCameraRig>();
            if (camRig != null)
            {
                camRig.SetCameraEquipped(false);
                camRig.LockToggle(false);
            }

            if (motherCamcorderHeldProp != null) motherCamcorderHeldProp.SetActive(false);
            if (sofiMirrorHeldProp != null) sofiMirrorHeldProp.SetActive(false);
            if (backpackMirrorProp != null) backpackMirrorProp.SetActive(true);

            // Conectar eventos con protección contra duplicación
            if (motherInteractable != null)
            {
                motherInteractable.onClueExamined.RemoveListener(HandleMotherInteracted);
                motherInteractable.onClueExamined.AddListener(HandleMotherInteracted);
            }

            if (backpackInteractable != null)
            {
                backpackInteractable.onClueExamined.RemoveListener(HandleBackpackInteracted);
                backpackInteractable.onClueExamined.AddListener(HandleBackpackInteracted);
            }

            if (sofiInteractable != null)
            {
                sofiInteractable.onClueExamined.RemoveListener(HandleSofiInteracted);
                sofiInteractable.onClueExamined.AddListener(HandleSofiInteracted);
            }

            if (frontExitDoor != null)
            {
                frontExitDoor.onClueExamined.RemoveListener(HandleExitDoorInteracted);
                frontExitDoor.onClueExamined.AddListener(HandleExitDoorInteracted);
            }

            StartCoroutine(HouseOpeningSequenceRoutine());
        }

        private IEnumerator HouseOpeningSequenceRoutine()
        {
            yield return new WaitForSeconds(0.8f);

            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.House_PrepareExcursion,
                "Prepárate para la excursión");

            yield return new WaitForSeconds(0.6f);

            if (motherAnimator != null) motherAnimator.SetState(PS2CharacterAnimator.AnimationState.Idle);
            if (sofiAnimator != null) sofiAnimator.SetState(PS2CharacterAnimator.AnimationState.Idle);

            // Diálogo inicial de la mañana
            List<DialogueLine> openingLines = new List<DialogueLine>
            {
                new DialogueLine { speakerName = "MAMÁ", text = "¡Gustavo! No te me separes de tu hermana, ¿eh?", typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "GUSTAVO", text = "Sí, mamá.", typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "SOFI", text = "¡Ya vámonos! ¡Nos van a ganar los lugares!", typewriterSpeed = 0.022f }
            };

            bool dialogueFinished = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogueSequence(openingLines, () => dialogueFinished = true);
                while (!dialogueFinished) yield return null;
            }

            // Sofi se acerca a Gustavo
            if (sofiTransform != null && sofiNearGustavoPoint != null)
            {
                yield return MoveCharacterRoutine(sofiTransform, sofiAnimator, sofiNearGustavoPoint.position, 1.55f);

                // Girar suavemente hacia Gustavo
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    yield return TurnCharacterRoutine(sofiTransform, playerObj.transform.position, 0.35f);
                }
            }

            // Sofi dice que se manchó
            if (sofiAnimator != null) sofiAnimator.SetTalking(true);
            bool sofiSpoke = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlaySingleLine(
                    new DialogueLine { speakerName = "SOFI", text = "Gus… creo que me manché.", typewriterSpeed = 0.03f },
                    () => sofiSpoke = true);
                while (!sofiSpoke) yield return null;
            }
            if (sofiAnimator != null) sofiAnimator.SetTalking(false);

            currentStep = HouseStep.NeedMirrorFromBackpack;
            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.House_PrepareExcursion,
                "Busca el espejo portátil en tu mochila");
        }

        private void HandleBackpackInteracted()
        {
            if (isBusy) return;

            if (currentStep == HouseStep.IntroDialogue)
            {
                ShowNotification("Escucha primero a mamá y a Sofi.");
                return;
            }

            if (currentStep == HouseStep.NeedMirrorFromBackpack)
            {
                StartCoroutine(TakeMirrorFromBackpackRoutine());
            }
            else if (currentStep == HouseStep.NeedToGiveMirrorToSofi)
            {
                ShowNotification("Ya tienes el espejo portátil. Dáselo a Sofi.");
            }
            else if (currentStep == HouseStep.NeedCameraFromMother)
            {
                ShowNotification("Habla con tu mamá antes de salir.");
            }
        }

        private void HandleMotherInteracted()
        {
            if (isBusy) return;

            if (currentStep == HouseStep.IntroDialogue)
            {
                ShowNotification("Escucha primero a mamá y a Sofi.");
                return;
            }

            if (currentStep == HouseStep.NeedMirrorFromBackpack)
            {
                ShowNotification("Primero busca el espejo portátil en tu mochila.");
                return;
            }

            if (currentStep == HouseStep.NeedToGiveMirrorToSofi)
            {
                ShowNotification("Dale primero el espejo portátil a Sofi.");
                return;
            }

            if (currentStep == HouseStep.NeedCameraFromMother)
            {
                StartCoroutine(TakeCameraFromMotherRoutine());
                return;
            }

            if (currentStep == HouseStep.ReadyToLeaveHouse)
            {
                if (DialogueManager.Instance != null && !DialogueManager.Instance.IsDialogueActive)
                {
                    DialogueManager.Instance.PlaySingleLine(new DialogueLine
                    {
                        speakerName = "MAMÁ",
                        text = "Cuida a Sofi y recuerda grabar todo con la videocámara.",
                        typewriterSpeed = 0.025f
                    });
                }
            }
        }

        private IEnumerator TakeMirrorFromBackpackRoutine()
        {
            isBusy = true;

            if (sfxSource != null && backpackZipClip != null)
            {
                sfxSource.PlayOneShot(backpackZipClip, 0.85f);
            }

            if (playerHand == null) playerHand = FindAnyObjectByType<PrologueFirstPersonHand>();
            if (playerHand != null && backpackMirrorProp != null)
            {
                yield return playerHand.PlayPickupAndStowRoutine(backpackMirrorProp.transform, true, 0.14f);
            }
            else
            {
                yield return new WaitForSeconds(0.25f);
                if (backpackMirrorProp != null) backpackMirrorProp.SetActive(false);
            }

            if (sfxSource != null && mirrorChimeClip != null)
            {
                sfxSource.PlayOneShot(mirrorChimeClip, 0.7f);
            }

            ShowNotification("Has tomado el espejo portátil");

            bool lineDone = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlaySingleLine(
                    new DialogueLine
                    {
                        speakerName = "GUSTAVO",
                        text = "(Mi pequeño espejo de bolsillo… seguro le sirve a Sofi para verse.)",
                        typewriterSpeed = 0.024f
                    },
                    () => lineDone = true);
                while (!lineDone) yield return null;
            }

            currentStep = HouseStep.NeedToGiveMirrorToSofi;
            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.House_GiveMirrorToSofi,
                "Entrega el espejo portátil a Sofi");

            isBusy = false;
        }

        private void HandleSofiInteracted()
        {
            if (isBusy) return;

            if (currentStep == HouseStep.NeedMirrorFromBackpack)
            {
                if (DialogueManager.Instance != null && !DialogueManager.Instance.IsDialogueActive)
                {
                    DialogueManager.Instance.PlaySingleLine(new DialogueLine
                    {
                        speakerName = "SOFI",
                        text = "Creo que traigo una mancha en la cara… ¿tienes un espejito en tu mochila?",
                        typewriterSpeed = 0.025f
                    });
                }
                return;
            }

            if (currentStep == HouseStep.NeedToGiveMirrorToSofi)
            {
                StartCoroutine(GiveMirrorToSofiSequence());
            }
            else if (currentStep == HouseStep.ReadyToLeaveHouse)
            {
                if (DialogueManager.Instance != null && !DialogueManager.Instance.IsDialogueActive)
                {
                    DialogueManager.Instance.PlaySingleLine(new DialogueLine
                    {
                        speakerName = "SOFI",
                        text = "¡Ándale, Gus, ya hay que salir!",
                        typewriterSpeed = 0.022f
                    });
                }
            }
        }

        private IEnumerator GiveMirrorToSofiSequence()
        {
            isBusy = true;

            if (playerHand == null) playerHand = FindAnyObjectByType<PrologueFirstPersonHand>();
            if (playerHand != null && sofiMirrorHeldProp != null && sofiRightHandSocket != null)
            {
                yield return playerHand.PlayHandOverRoutine(sofiMirrorHeldProp.transform, sofiRightHandSocket, () =>
                {
                    if (sofiAnimator != null) sofiAnimator.SetInspectingHeldItem(true);
                });
            }
            else
            {
                if (sofiMirrorHeldProp != null) sofiMirrorHeldProp.SetActive(true);
                if (sofiAnimator != null) sofiAnimator.SetInspectingHeldItem(true);
            }

            if (sfxSource != null && mirrorChimeClip != null)
            {
                sfxSource.PlayOneShot(mirrorChimeClip, 0.85f);
            }

            // Secuencia exacta del guion de entrega del espejo
            if (sofiAnimator != null) sofiAnimator.SetTalking(true);
            List<DialogueLine> mirrorLines = new List<DialogueLine>
            {
                new DialogueLine { speakerName = "GUSTAVO", text = "Ten, mira. Para que te veas.", typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "SOFI", text = "¿Me lo regalas?", typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "GUSTAVO", text = "Sí. Ya es tuyo.", typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "SOFI", text = "¡Gracias!", typewriterSpeed = 0.022f }
            };

            bool mirrorDialogueDone = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogueSequence(mirrorLines, () => mirrorDialogueDone = true);
                while (!mirrorDialogueDone) yield return null;
            }
            if (sofiAnimator != null)
            {
                sofiAnimator.SetTalking(false);
                sofiAnimator.SetInspectingHeldItem(false);
                sofiAnimator.SetTuckingToPocket(true);
            }

            yield return new WaitForSeconds(0.36f);
            ShowNotification("Sofi guardó el espejo en su bolsita");
            if (sofiMirrorHeldProp != null) sofiMirrorHeldProp.SetActive(false);
            if (sofiAnimator != null) sofiAnimator.SetTuckingToPocket(false);

            // Sofi corre hacia la puerta de salida
            if (sofiTransform != null && sofiExitDoorPoint != null)
            {
                yield return MoveCharacterRoutine(sofiTransform, sofiAnimator, sofiExitDoorPoint.position, 1.75f, true);
                if (frontExitDoor != null)
                {
                    yield return TurnCharacterRoutine(sofiTransform, frontExitDoor.transform.position, 0.35f);
                }
            }

            // Mamá llama a Gustavo para entregarle su videocámara antes de partir
            if (motherTransform != null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    yield return TurnCharacterRoutine(motherTransform, playerObj.transform.position, 0.4f);
                }
            }

            if (motherAnimator != null) motherAnimator.SetTalking(true);
            List<DialogueLine> motherCalls = new List<DialogueLine>
            {
                new DialogueLine { speakerName = "MAMÁ", text = "Oye, Gustavo, ven un momento antes de salir. Tengo algo para ti.", typewriterSpeed = 0.026f },
                new DialogueLine { speakerName = "GUSTAVO", text = "¿Qué pasa, mamá?", typewriterSpeed = 0.026f }
            };

            bool callDone = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogueSequence(motherCalls, () => callDone = true);
                while (!callDone) yield return null;
            }
            if (motherAnimator != null) motherAnimator.SetTalking(false);

            currentStep = HouseStep.NeedCameraFromMother;
            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.House_PrepareExcursion,
                "Habla con tu mamá para recibir la videocámara");

            isBusy = false;
        }

        private IEnumerator TakeCameraFromMotherRoutine()
        {
            isBusy = true;

            if (motherTransform != null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    yield return TurnCharacterRoutine(motherTransform, playerObj.transform.position, 0.35f);
                }
            }

            if (motherCamcorderHeldProp != null)
            {
                motherCamcorderHeldProp.SetActive(true);
            }

            if (motherAnimator != null)
            {
                motherAnimator.SetInspectingHeldItem(true);
                motherAnimator.SetTalking(true);
            }

            List<DialogueLine> cameraLines = new List<DialogueLine>
            {
                new DialogueLine { speakerName = "MAMÁ", text = "Toma mi videocámara para que grabes la excursión con tus amigos.", typewriterSpeed = 0.026f },
                new DialogueLine { speakerName = "GUSTAVO", text = "¿En serio me la prestas, mamá?", typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "MAMÁ", text = "Claro, pero cuídala mucho. Y cuida a tu hermanita.", typewriterSpeed = 0.026f },
                new DialogueLine { speakerName = "GUSTAVO", text = "Siempre, mamá. ¡Gracias!", typewriterSpeed = 0.025f }
            };

            bool dialogueDone = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogueSequence(cameraLines, () => dialogueDone = true);
                while (!dialogueDone) yield return null;
            }

            if (playerHand == null) playerHand = FindAnyObjectByType<PrologueFirstPersonHand>();
            if (playerHand != null && motherCamcorderHeldProp != null)
            {
                yield return playerHand.PlayPickupAndStowRoutine(motherCamcorderHeldProp.transform, true, 0.28f);
            }
            else if (motherCamcorderHeldProp != null)
            {
                motherCamcorderHeldProp.SetActive(false);
            }

            if (motherAnimator != null)
            {
                motherAnimator.SetInspectingHeldItem(false);
                motherAnimator.SetTalking(false);
            }

            if (sfxSource != null && mirrorChimeClip != null)
            {
                sfxSource.PlayOneShot(mirrorChimeClip, 0.85f);
            }

            // Desbloquea la videocámara y su indicador HUD para todo el resto del Prólogo
            PlayerPrefs.SetInt(VideoCameraRig.PrologueCameraUnlockedKey, 1);
            PlayerPrefs.Save();

            VideoCameraRig camRig = VideoCameraRig.Instance != null ? VideoCameraRig.Instance : FindAnyObjectByType<VideoCameraRig>();
            if (camRig != null)
            {
                camRig.LockToggle(true);
            }

            ShowNotification("Videocámara obtenida — Presiona [C] o [Click Der.] para usar el visor");

            currentStep = HouseStep.ReadyToLeaveHouse;
            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.House_ExitHome,
                "Sal de casa por la puerta principal");

            isBusy = false;
        }

        private void HandleExitDoorInteracted()
        {
            if (isBusy || currentStep == HouseStep.Transitioning) return;

            if (currentStep != HouseStep.ReadyToLeaveHouse)
            {
                ShowNotification(currentStep == HouseStep.NeedCameraFromMother
                    ? "Habla primero con tu mamá para recoger la videocámara."
                    : "Aún no te despides ni ayudas a Sofi.");
                return;
            }

            currentStep = HouseStep.Transitioning;
            StartCoroutine(OpenFrontDoorAndExitRoutine());
        }

        private IEnumerator OpenFrontDoorAndExitRoutine()
        {
            if (playerHand == null) playerHand = FindAnyObjectByType<PrologueFirstPersonHand>();
            if (playerHand != null)
            {
                StartCoroutine(playerHand.PlayPushDoorRoutine(0.45f));
            }

            if (sfxSource != null && doorOpenClip != null)
            {
                sfxSource.PlayOneShot(doorOpenClip, 0.8f);
            }

            if (frontDoorHingePivot != null)
            {
                Quaternion startRot = frontDoorHingePivot.localRotation;
                Quaternion endRot = startRot * Quaternion.Euler(0f, 84f, 0f);
                float t = 0f;
                while (t < 0.52f)
                {
                    t += Time.deltaTime;
                    float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.52f));
                    frontDoorHingePivot.localRotation = Quaternion.Slerp(startRot, endRot, u);
                    yield return null;
                }
                frontDoorHingePivot.localRotation = endRot;
            }

            PrologueObjectiveManager.Instance?.HideObjective();

            if (PrologueManager.Instance != null)
            {
                PrologueManager.Instance.TransitionToScene(nextBusSceneName, 0.9f);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextBusSceneName);
            }
        }

        private IEnumerator MoveCharacterRoutine(Transform charTr, PS2CharacterAnimator anim, Vector3 destination, float duration, bool run = false)
        {
            if (charTr == null) yield break;

            Vector3 start = charTr.position;
            destination.y = start.y;
            float elapsed = 0f;

            if (anim != null)
            {
                anim.SetState(run ? PS2CharacterAnimator.AnimationState.Run : PS2CharacterAnimator.AnimationState.Walk);
            }

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.Clamp01(elapsed / duration);
                float t = Mathf.SmoothStep(0f, 1f, u);
                charTr.position = Vector3.Lerp(start, destination, t);
                Vector3 dir = destination - start;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.001f)
                {
                    charTr.rotation = Quaternion.Slerp(charTr.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-10f * Time.deltaTime));
                }
                yield return null;
            }

            charTr.position = destination;
            if (anim != null) anim.SetState(PS2CharacterAnimator.AnimationState.Idle);
        }

        private IEnumerator TurnCharacterRoutine(Transform charTr, Vector3 targetWorldPos, float duration)
        {
            if (charTr == null) yield break;
            Vector3 dir = targetWorldPos - charTr.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) yield break;

            Quaternion startRot = charTr.rotation;
            Quaternion targetRot = Quaternion.LookRotation(dir);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                charTr.rotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
            charTr.rotation = targetRot;
        }

        private void ShowNotification(string msg)
        {
            PlayerHUD hud = FindAnyObjectByType<PlayerHUD>();
            if (hud != null)
            {
                hud.ShowDirectNotification(msg);
            }
        }
    }
}
