using UnityEngine;
using ShadowSwap.Core;

namespace ShadowSwap.Interactables
{
    public class StairsMechanism : MonoBehaviour
    {
        [SerializeField] private GameObject stairsObject;
        private bool _deployed;

        public void Deploy()
        {
            if (_deployed) return;

            _deployed = true;

            if (stairsObject != null)
                stairsObject.SetActive(true);

            AudioManager.Instance?.PlayPhysicalMetal();
        }
    }
}
