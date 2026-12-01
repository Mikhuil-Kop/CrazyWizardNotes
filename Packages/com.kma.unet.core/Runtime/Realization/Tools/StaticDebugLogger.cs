using System;
using System.Collections.Generic;
using UNet.Core.Abstractions;

namespace UNet.Core.Realization
{
    public class StaticDebugLogger : ILogger
    {
        public void LogInfo(string message, params object[] args)
        {
            var text = string.Format(message, FormatObjects(args));

            UnityEngine.Debug.Log(text);
        }

        public void LogWarning(Exception exception, string message, params object[] args)
        {
            var text = string.Format(message, FormatObjects(args));

            UnityEngine.Debug.LogWarning(text);
        }

        public void LogError(Exception exception, string message, params object[] args)
        {
            var text = string.Format(message, FormatObjects(args));

            if (exception != null)
            {
                text += Environment.NewLine + exception.ToString();
            }

            UnityEngine.Debug.LogError(text);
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