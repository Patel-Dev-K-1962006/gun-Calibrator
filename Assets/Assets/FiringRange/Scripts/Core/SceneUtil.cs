namespace FiringRange
{
    public static class SceneUtil
    {
        /// <summary>Finds the first object of a type, using whichever API this Unity version has.</summary>
        public static T Find<T>() where T : UnityEngine.Object
        {
#if UNITY_2023_1_OR_NEWER
            return UnityEngine.Object.FindFirstObjectByType<T>();
#else
            return UnityEngine.Object.FindObjectOfType<T>();
#endif
        }
    }
}
