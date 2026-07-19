using UnityEngine;

namespace ShadowSwap.Player
{
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private float smoothTime = 0.2f;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0.5f, -10f);

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (CharacterSwapController.Instance == null)
                return;

            Vector3 targetPos = CharacterSwapController.Instance.ActiveTransform.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothTime);
        }
    }
}
