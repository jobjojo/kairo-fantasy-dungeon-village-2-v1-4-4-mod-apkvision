using kairo.unity.ui;

namespace ext.util;

public class ThreadLoadResource
{
	public delegate ResourceManager GetResourceManager(int rsId);

	public delegate void SetResourceManager(int rsId, ResourceManager res);

	public delegate void LoadSound(ResourceManager res);

	public delegate void LoadImage(int rsId, ResourceManager res);

	private static int[][] loadList_;

	private static GetResourceManager getRes_;

	private static SetResourceManager setRes_;

	private static LoadSound loadSound_;

	private static int rsSndId_;

	private static LoadImage loadImg_;

	public static int[] LOAD_ATLAS_COLOR;

	private ThreadLoadResource()
	{
	}

	public static void Init(int[][] list, GetResourceManager get = null, SetResourceManager set = null)
	{
	}

	public static void RegistGetFunc(GetResourceManager get)
	{
	}

	public static void RegistSetFunc(SetResourceManager set)
	{
	}

	public static void RegistLoadSound(int rsId, LoadSound sound)
	{
	}

	public static void RegistLoadImage(LoadImage img)
	{
	}

	public static byte[] Load(byte[] atlasDat, ref int loadCnt, ref int loadMax, bool notUseAtlas)
	{
		return null;
	}

	public static void MakeLoadAtlas()
	{
	}

	private static void LoadWait(ref int count, int max)
	{
	}

	private static void SetImageAtlas(object state)
	{
	}

	private static void LoadResource(object state)
	{
	}

	private static int AdjustImgSize(int size)
	{
		return 0;
	}

	private static int pow(int x, int y)
	{
		return 0;
	}
}
