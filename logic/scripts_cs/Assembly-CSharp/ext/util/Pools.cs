namespace ext.util;

public static class Pools
{
	private static readonly ArrayPool<int> intArrayPool_;

	public static int rentalsCount { get; private set; }

	public static int returnsCount { get; private set; }

	public static int rentalIntArraysCount { get; private set; }

	public static ArrayPool<int> intArrayPool => null;

	static Pools()
	{
	}
}
