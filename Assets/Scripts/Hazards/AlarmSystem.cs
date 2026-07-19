using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using ShadowSwap.Core;

namespace ShadowSwap.Hazards
{
    public class AlarmSystem : MonoBehaviour
    {
        [SerializeField] private Light2D alarmLight;
        [SerializeField] private float flashInterval = 0.25f;
        [SerializeField] private float duration = 2f;
        [SerializeField] private SpriteRenderer alarmIndicator;
        [SerializeField] private Color alarmColor = Color.red;
        [SerializeField] private Color idleColor = Color.gray;

        private Coroutine _routine;

        private void Awake()
        {
            if (alarmIndicator != null)
                alarmIndicator.color = idleColor;
        }

        public void TriggerAlarm()
        {
            AudioManager.Instance?.PlayAlarmTrigger();

            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            float elapsed = 0f;
            bool state = false;

            while (elapsed < duration)
            {
                state = !state;

                if (alarmIndicator != null)
                    alarmIndicator.color = state ? alarmColor : idleColor;

                elapsed += flashInterval;
                yield return new WaitForSeconds(flashInterval);
            }

            if (alarmIndicator != null)
                alarmIndicator.color = idleColor;
        }
    }
}
