using UnityEngine;
using System.Collections.Generic;
///<summary>Collection of General Utilities used in this project.</summary>

namespace Utils
{
    public static class MathOps
    {
        #region Math Signs
        public static float GetRandomSign(float inputNumber)
        {
            return inputNumber * (Random.Range(0, 2) * 2 - 1);
        }
        public static float SetEqualSign(float originalNumber, float toEqualize)
        {
            toEqualize = UnityEngine.Mathf.Abs(toEqualize);
            if (originalNumber < 0)
            {
                toEqualize *= -1;
            }

            return toEqualize;
        }
        #endregion
    }

    public static class Directions
    {
        public static Vector3 GetDirectionVector(Vector3 from, Vector3 to)
        {
            return (from - to).normalized;
        }

        public static Quaternion GetDirectionQuaternion(Vector3 from, Vector3 to)
        {
            return Quaternion.Euler(GetDirectionVector(from, to));
        }

        public static Transform GetClosestTarget(Vector3 startPoint, List<Transform> targets)
        {
            float closestDistance = float.MaxValue;
            Transform closestTransform = null;
            foreach (Transform endpoint in targets)
            {
                float distance = Vector3.Distance(startPoint, endpoint.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestTransform = endpoint;
                }
            }
            return closestTransform;
        }
    }

    public static class ChangeString
    {
        ///<summary>Provides Color for the messages in Editor</summary>
        public static string ColorizeString(this string str, string color)
        {
#if UNITY_EDITOR
            return $"<color={color}>{str}</color>";
#else
        return str;
#endif
        }
    }
}
