using UnityEngine;

namespace Framework.Extensions
{
    public static class TransformExtentions
    {
        public static void SetObjectAsChild(this Transform transform, Transform targetChild, bool shouldRotate = false)
        {
            targetChild.SetParent(transform);
            targetChild.localPosition = Vector3.zero;
            
            targetChild.localEulerAngles = shouldRotate 
                ? transform.localEulerAngles 
                : Vector3.zero;
        }
    }
}