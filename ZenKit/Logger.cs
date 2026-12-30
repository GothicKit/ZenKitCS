using System;
using ZenKit.Util;

namespace ZenKit
{
	public enum LogLevel
	{
		Error = 0,
		Warning = 1,
		Info = 2,
		Debug = 3,
		Trace = 4
	}

	public static class Logger
	{
		public delegate void Callback(LogLevel level, string name, string message);

		private static Callback? _callback;
		private static readonly Native.Callbacks.ZkLogger NativeHandler = _nativeCallbackHandler;

		public static void Set(LogLevel lvl, Callback callback)
		{
			_callback = callback;
			Native.ZkLogger_set(lvl, NativeHandler, IntPtr.Zero);
		}

		public static void SetDefault(LogLevel level)
		{
			Native.ZkLogger_setDefault(level);
		}

		public static void Log(LogLevel level, string name, string message)
		{
			Native.ZkLogger_log(level, name, message);
		}

		[MonoPInvokeCallback]
		private static void _nativeCallbackHandler(IntPtr ctx, LogLevel level, string name, string message)
		{
			_callback?.Invoke(level, name, message);
		}
	}
}