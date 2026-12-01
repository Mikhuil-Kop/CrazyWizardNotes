using System;
using System.Collections.Generic;
using UNet.Core.Abstractions;

namespace UNet.Core.Realization
{
    public class GameObjectDebugLogger : ILogger
    {
        private UnityEngine.GameObject Context { get; }

        public GameObjectDebugLogger(UnityEngine.GameObject gameObject)
        {
            Context = gameObject;
        }

        public void LogInfo(string message, params object[] args)
        {
            var text = string.Format(message, FormatObjects(args));

            UnityEngine.Debug.Log(text, Context);
        }

        public void LogWarning(Exception exception, string message, params object[] args)
        {
            var text = string.Format(message, FormatObjects(args));

            UnityEngine.Debug.LogWarning(text, Context);
        }

        public void LogError(Exception exception, string message, params object[] args)
        {
            var text = string.Format(message, FormatObjects(args));

            if (exception != null)
            {
                text += Environment.NewLine + exception.ToString();
            }

            UnityEngine.Debug.LogError(text, Context);
        }

        private IEnumerable<object> FormatObjects(IEnumerable<object> args)
        {
            foreach (var x in args)
            {
                if (x.GetType().IsClass)
                {
                    yield return UnityEngine.JsonUtility.ToJson(x);
                }
                else
                {
                    yield return x;
                }
            }
        }
    }
}