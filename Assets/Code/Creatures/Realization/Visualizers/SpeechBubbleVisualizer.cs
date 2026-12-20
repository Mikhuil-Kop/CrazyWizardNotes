using System;
using TMPro;
using UnityEngine;

namespace CrazyWizardNotes.Creatures.Realization
{
    // ИИ
    public class SpeechBubbleVisualizer : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private float defaultDuration = 2f;

        private Action onRelease;

        public void Show(string message, Vector3 worldPosition, float duration, Action release)
        {
            transform.position = worldPosition;
            text.text = message;
            onRelease = release;
            gameObject.SetActive(true);

            CancelInvoke(nameof(Release));
            Invoke(nameof(Release), duration > 0 ? duration : defaultDuration);
        }

        private void Release()
        {
            onRelease?.Invoke();
            onRelease = null;
        }
    }
}
