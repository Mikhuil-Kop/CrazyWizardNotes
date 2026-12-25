using System;

namespace UNet.Core.Abstractions
{
    public interface ILogger
    {
        public void LogInfo(string message, params object[] args);
        public void LogWarning(Exception exception, string message, params object[] args);
        public void LogError(Exception exception, string message, params object[] args);
    }

    public static class LoggerExtensions
    {
        public static void LogInfo(this ILogger logger, string message) => logger.LogInfo(message, Array.Empty<object>());
        public static void LogWarning(this ILogger logger, string message) => logger.LogWarning(null, message, Array.Empty<object>());
        public static void LogError(this ILogger logger, string message) => logger.LogError(null, message, Array.Empty<object>());

        public static void LogWarning(this ILogger logger, string message, params object[] args) => logger.LogWarning(null, message, args);
        public static void LogError(this ILogger logger, string message, params object[] args) => logger.LogError(null, message, args);

        public static void LogWarning(this ILogger logger, Exception exception) => logger.LogWarning(exception, null, Array.Empty<object>());
        public static void LogError(this ILogger logger, Exception exception) => logger.LogError(exception, null, Array.Empty<object>());
    }
}