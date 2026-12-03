namespace MUUKIA
{
    /// <summary>
    /// Contrato desacoplado de puerta operable por UneaseAnchor/UneaseManager sin referenciar Assembly-CSharp.
    /// </summary>
    public interface IUneaseDoor
    {
        bool IsOpen { get; }
        void SetDoorState(bool open, float? overrideAngle = null, bool playAudio = true);
    }
}
