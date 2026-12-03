using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Utilidad estática de chequeo de visibilidad para mutaciones ambientales fuera de vista.
    /// Usa un buffer Plane[6] cacheado sin allocations y Linecast con LayerMask y QueryTriggerInteraction.Ignore.
    /// </summary>
    public static class OffscreenVisibilityUtility
    {
        private static readonly Plane[] CachedFrustumPlanes = new Plane[6];
        private static int lastUpdatedFrame = -1;

        public static Plane[] GetCachedFrustumPlanes(Camera cam, bool forceRefresh = false)
        {
            if (cam != null && (forceRefresh || lastUpdatedFrame != Time.frameCount))
            {
                GeometryUtility.CalculateFrustumPlanes(cam, CachedFrustumPlanes);
                lastUpdatedFrame = Time.frameCount;
            }
            return CachedFrustumPlanes;
        }

        public static void UpdateFrustumPlanes(Camera cam)
        {
            if (cam == null) return;
            GeometryUtility.CalculateFrustumPlanes(cam, CachedFrustumPlanes);
            lastUpdatedFrame = Time.frameCount;
        }

        /// <summary>
        /// Devuelve true si el jugador está viendo el Bounds indicado sin oclusión.
        /// </summary>
        public static bool IsBoundsVisibleToCamera(
            Camera cam,
            Bounds worldBounds,
            LayerMask occlusionMask,
            float maxCheckDistance = 35f,
            bool useCachedPlanes = true,
            Transform ignoredSelfRoot = null)
        {
            if (cam == null) return false;

            Vector3 camPos = cam.transform.position;
            Vector3 center = worldBounds.center;
            float sqrDist = (center - camPos).sqrMagnitude;

            if (sqrDist > maxCheckDistance * maxCheckDistance)
            {
                return false;
            }

            Bounds paddedBounds = worldBounds;
            paddedBounds.Expand(0.35f);

            Plane[] planes = useCachedPlanes
                ? CachedFrustumPlanes
                : GetCachedFrustumPlanes(cam, forceRefresh: true);

            if (!GeometryUtility.TestPlanesAABB(planes, paddedBounds))
            {
                return false;
            }

            if (!IsLineOccluded(camPos, center, worldBounds, occlusionMask, ignoredSelfRoot))
            {
                return true;
            }

            Vector3 ext = worldBounds.extents;
            Vector3 pTop = center + new Vector3(0f, ext.y * 0.85f, 0f);
            Vector3 pLeft = center + cam.transform.right * (ext.x * 0.85f);
            Vector3 pRight = center - cam.transform.right * (ext.x * 0.85f);

            return !IsLineOccluded(camPos, pTop, worldBounds, occlusionMask, ignoredSelfRoot)
                || !IsLineOccluded(camPos, pLeft, worldBounds, occlusionMask, ignoredSelfRoot)
                || !IsLineOccluded(camPos, pRight, worldBounds, occlusionMask, ignoredSelfRoot);
        }

        private static bool IsLineOccluded(
            Vector3 origin,
            Vector3 target,
            Bounds ignoredSelfBounds,
            LayerMask occlusionMask,
            Transform ignoredSelfRoot)
        {
            if (Physics.Linecast(origin, target, out RaycastHit hit, occlusionMask, QueryTriggerInteraction.Ignore))
            {
                if (ignoredSelfRoot != null && hit.collider != null)
                {
                    Transform hitTransform = hit.collider.transform;
                    if (hitTransform == ignoredSelfRoot || hitTransform.IsChildOf(ignoredSelfRoot))
                    {
                        return false;
                    }
                }

                Bounds expandedSelf = ignoredSelfBounds;
                expandedSelf.Expand(0.05f);
                if (expandedSelf.Contains(hit.point))
                {
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}
