using game;
using java.io;
using kairo.unity.ui;
using main;

namespace data;

public class TutorialData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string explain_;

	public int[][] termsScript_discover_;

	public int[][] termsScript_finish_;

	public int delayTime_;

	public int saveDataVer_;

	public int[] paramI_;

	public const int PARAMI_STATE = 0;

	public const int PARAMI_STATECNT = 1;

	public const int PARAMI_PX = 2;

	public const int PARAMI_PY = 3;

	public const int PARAMI_MAX = 4;

	public const int STATE_NONE = 0;

	public const int STATE_DISP = 1;

	public const int STATE_DISAPPEAR = 2;

	public const int STATE_FINISH = 3;

	public const int FLAG_NOTUSE = 1;

	public const int TUTORIAL_POPUP_WIDTH = 240;

	public const int TUTORIAL_POPUP_HEIGHT = 24;

	public const int TUTORIAL_POPUP_MOVETIME = 10;

	public static int[] TUTORIAL_POPUP_DISAPPEAR_ANIME;

	public TutorialData()
	{
	}

	public TutorialData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static void Setting()
	{
	}

	public void NewGame()
	{
	}

	public void Init()
	{
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public static void Update_tutorial()
	{
	}

	public static void Update_tutorial_posInfo()
	{
	}

	private void ChangeState(int state)
	{
	}

	public static bool IsExist_tutorial()
	{
		return false;
	}

	public static void Draw_tutorialAll(Graphics g)
	{
	}

	private void Draw_tutorial(Graphics g)
	{
	}

	public static int Get_tutorialHeight()
	{
		return 0;
	}

	public string Get_explain()
	{
		return null;
	}
}
