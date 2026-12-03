using UnityEngine;

namespace MUUKIA
{
    public sealed class PlaceholderLocationMarker : MonoBehaviour
    {
        [SerializeField] private bool isReplaceable = true;
        public bool IsReplaceable => isReplaceable;
    }
}
