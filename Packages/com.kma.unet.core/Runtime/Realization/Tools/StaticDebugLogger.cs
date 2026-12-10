using System;
using System.Collections.Generic;
using System.Linq;
using UNet.Core.Abstractions;

namespace UNet.Core.Realization
{
    public class StaticDebugLogger : ILogger
    {
        public void LogInfo(string message, params object[] args)
        {
            var text = args.Length == 0 ? message : string.Format(message, FormatObjects(args).ToArray());

            UnityEngine.Debug.Log(text);
        }

        public void LogWarning(Exception exception, string message, params object[] args)
        {
            var text = args.Length == 0 ? message : string.Format(message, FormatObjects(args).ToArray());

            UnityEngine.Debug.LogWarning(text);
        }

        public void LogError(Exception exception, string message, params object[] args)
        {
            var text = args.Length == 0 ? message : string.Format(message, FormatObjects(args).ToArray());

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
                var type = x.GetType();

                if (type.IsClass)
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