using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Animacion lenta y atmosferica para la camara del menu principal.
    /// Produce una suave respiracion/balanceo cinematografico estilo PS2 horror,
    /// sin movimientos bruscos ni mareos.
    /// Tambien anima sutilmente la fluctuacion de la luz del atardecer.
    /// </summary>
    [DisallowMultipleComponent]
    public class MainMenuCinematicCamera : MonoBehaviour
    {
        [Header("Balanceo de Camara")]
        [SerializeField] private float translationAmount = 0.04f;
        [SerializeField] private float translationSpeed = 0.4f;
        [SerializeField] private float rotationAmount = 0.6f;
        [SerializeField] private float rotationSpeed = 0.3f;

        [Header("Luz del Atardecer")]
        [SerializeField] private Light sunLight;
        [SerializeField] private float sunFlickerSpeed = 0.5f;
        [SerializeField] private float sunIntensityMin = 2.0f;
        [SerializeField] private float sunIntensityMax = 2.4f;

        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private float seed;

        private void Awake()
        {
            initialPosition = transform.position;
            initialRotation = transform.rotation;
            seed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            float time = Time.time + seed;

            // Movimiento suave sinusoidal / Perlin
            float offsetX = Mathf.Sin(time * translationSpeed) * translationAmount;
            float offsetY = Mathf.Cos(time * translationSpeed * 0.7f) * (translationAmount * 0.6f);
            float offsetZ = Mathf.Sin(time * translationSpeed * 0.5f) * (translationAmount * 0.4f);

            transform.position = initialPosition + new Vector3(offsetX, offsetY, offsetZ);

            // Rotacion sutil
            float rotPitch = Mathf.Sin(time * rotationSpeed * 0.8f) * rotationAmount;
            float rotYaw = Mathf.Cos(time * rotationSpeed) * rotationAmount;
            float rotRoll = Mathf.Sin(time * rotationSpeed * 0.5f) * (rotationAmount * 0.3f);

            transform.rotation = initialRotation * Quaternion.Euler(rotPitch, rotYaw, rotRoll);

            // Fluctuacion sutil de la intensidad del sol exterior
            if (sunLight != null)
            {
                float noise = Mathf.PerlinNoise(time * sunFlickerSpeed, seed);
                sunLight.intensity = Mathf.Lerp(sunIntensityMin, sunIntensityMax, noise);
            }
        }
    }
}
