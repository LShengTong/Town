using UnityEngine;

namespace Town.Placement
{
    [DisallowMultipleComponent]
    public sealed class Crop : MonoBehaviour
    {
        public GameObject seedling;
        public GameObject mature;

        public void SetMature(bool isMature)
        {
            seedling.SetActive(!isMature);
            mature.SetActive(isMature);
        }
    }
}