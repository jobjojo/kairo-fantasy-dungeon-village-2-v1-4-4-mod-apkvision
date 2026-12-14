using System;
using System.Collections.Generic;
using System.Threading;

namespace ext.util;

public static class ThreadPool
{
	private static int threadMax_;

	private static List<object> list_;

	private static List<Exception> exception_;

	private static object queueLock_;

	private static object removeLock_;

	static ThreadPool()
	{
	}

	public static void SetThreadMax()
	{
	}

	public static void SetThreadMin()
	{
	}

	private static void SetThreadCount(int count)
	{
	}

	public static int GetWorkCount()
	{
		return 0;
	}

	public static bool IsWork()
	{
		return false;
	}

	public static bool QueueThread(WaitCallback callback, object state = null)
	{
		return false;
	}

	private static void CallBack(object state)
	{
	}
}
