using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WizardUtils.Extensions
{
    public static class PhysicsHelper
    {
        // this is to avoid allocating a lambda every time CompareRaycastHitDistance is lambda'd
        private static Comparison<RaycastHit> RaycastHitSquareDistanceComparison = CompareRaycastHitDistance;
        private static int CompareRaycastHitDistance(RaycastHit a, RaycastHit b)
        {
            return a.distance.CompareTo(b.distance);
        }

        public static int MaskForLayer(int layer, int maxValidLayer = 31)
        {
            int currentMask = 0;

            for (int otherLayer = 0; otherLayer <= maxValidLayer; otherLayer++)
            {
                currentMask += Physics.GetIgnoreLayerCollision(layer, otherLayer) ? 0 : (1 << otherLayer);
            }

            return currentMask;
        }

        public static void SortRaycastHitBufferBySqrDistance(RaycastHit[] buffer, int count)
        {
            Span<RaycastHit> span = new Span<RaycastHit>(buffer, 0, count);
            SpanHelper.InsertionSort(span, RaycastHitSquareDistanceComparison);
        }
    }
}
