using kairo.unity.type;

namespace game;

public class GameCursor
{
	private static int lastUpdateFrame_;

	private static Point lastMousePoint_;

	private static object selectObject_;

	private static int selectKeepWait_;

	private const int KEEP_TIMES = 50;

	public static Point Point => default;

	public static bool IsMouseCursor()
	{
		return false;
	}

	public static bool Update()
	{
		return false;
	}

	public static void Down()
	{
	}

	public static void Click()
	{
	}

	public static void Reset()
	{
	}

	private static bool CheckValidateCharacter(Character2 c)
	{
		return false;
	}
}
