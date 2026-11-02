using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Abg.Bindings
{
    public static class BindingDiagnostic
    {
        private static readonly HashSet<IDisposable> subscriptions = new HashSet<IDisposable>();
        
        public static event Action<LogEvent> LogHandler;
        public static IEnumerable<IDisposable> Subscriptions => subscriptions;
        public static event Action<IDisposable> SubscriptionRemoved;
        public static event Action<IDisposable> SubscriptionAdded;

        [Conditional("DEBUG")]
        [Conditional("BINDING_DIAGNOSTIC_ENABLED")]
        internal static void Log(in LogEvent e)
        {
            LogHandler?.Invoke(e);
        }
        
        [Conditional("DEBUG")]
        [Conditional("BINDING_DIAGNOSTIC_ENABLED")]
        internal static void Info(string message)
        {
            LogHandler?.Invoke(new LogEvent(LogLevel.Info, message));
        }
        
        [Conditional("DEBUG")]
        [Conditional("BINDING_DIAGNOSTIC_ENABLED")]
        internal static void Warning(string message)
        {
            LogHandler?.Invoke(new LogEvent(LogLevel.Warning, message));
        }
        
        [Conditional("DEBUG")]
        [Conditional("BINDING_DIAGNOSTIC_ENABLED")]
        internal static void Error(string message, object context = null)
        {
            LogHandler?.Invoke(new LogEvent(LogLevel.Error, message, context: context));
        }
        
        [Conditional("DEBUG")]
        [Conditional("BINDING_DIAGNOSTIC_ENABLED")]
        internal static void Exception(Exception e, string message = null, object context = null)
        {
            LogHandler?.Invoke(new LogEvent(LogLevel.Error, message ?? e.Message, e, context));
        }

        [Conditional("DEBUG")]
        [Conditional("BINDING_DIAGNOSTIC_ENABLED")]
        public static void RegisterSubscription(IDisposable subscription)
        {
            if (subscriptions.Add(subscription))
            {
                SubscriptionAdded?.Invoke(subscription);
            }
        }

        [Conditional("DEBUG")]
        [Conditional("BINDING_DIAGNOSTIC_ENABLED")]
        public static void UnregisterSubscription(IDisposable subscription)
        {
            if (subscriptions.Remove(subscription))
            {
                SubscriptionRemoved?.Invoke(subscription);
            }
        }
    }

    public readonly struct LogEvent
    {
        public readonly LogLevel Level;
        public readonly string Message;
        public readonly Exception Exception;
        public readonly object Context;

        public LogEvent(LogLevel level, string message, Exception e = null, object context = null)
        {
            Level = level;
            Message = message;
            Exception = e;
            Context = context;
        }
    }

    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }
}