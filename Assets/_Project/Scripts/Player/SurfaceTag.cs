using UnityEngine;

namespace MUUKIA
{
    public enum SurfaceType
    {
        Tile = 0,
        Wood = 1,
        Dirt = 2,
        Asphalt = 3,
        Concrete = 4,
        Gravel = 5
    }

    /// <summary>
    /// Etiqueta el tipo de superficie física para pasos 3D dependientes del material.
    /// </summary>
    public sealed class SurfaceTag : MonoBehaviour
    {
        [SerializeField] private SurfaceType surfaceType = SurfaceType.Tile;

        public SurfaceType SurfaceType => surfaceType;

        public void Configure(SurfaceType type)
        {
            surfaceType = type;
        }
    }
}
