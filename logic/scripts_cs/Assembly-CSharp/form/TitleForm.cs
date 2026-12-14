using game;
using kairo.unity.surface;
using kairo.unity.ui;
using main;

namespace form;

public class TitleForm : MyFormBase
{
	public new static AppData apdat_;

	public static UserData udat_;

	public ResourceManager resTitle_;

	private const int STATE_MENU = 0;

	private const int STATE_SAVESLOT = 1;

	private int state_;

	private static readonly int[][] softLabels_;

	private const int MENU_START = 0;

	private const int MENU_RANKING = 1;

	private const int MENU_RELEASE = 1;

	private const int MENU_END = 2;

	private int selMenu_;

	private const int MENU_SITE = -1;

	private new SubForm dialog_;

	private int titleFrame_;

	private int POUND_PRESS_CNT;

	private bool STAR;

	public int selectSave_;

	private int selectSaveType_;

	public string newGameParam_townName_;

	public int newGameParam_userGender_;

	public int newGameParam_charaGender_;

	public string newGameParam_charaName_;

	public static readonly int[][] IMG_SL;

	private static readonly int[] title_anime;

	private const int RESTITLE_IMG_LOGO = 2;

	private const int RESTITLE_IMG_TITLE_BACK = 10;

	private const int RESTITLE_IMG_TITLE_FRONT01 = 11;

	private const int RESTITLE_IMG_TITLE_FRONT02 = 12;

	private const int RESTITLE_IMG_TITLE_START01 = 13;

	private const int RESTITLE_IMG_TITLE_START02 = 14;

	private const int RESTITLE_IMG_TITLE_START04 = 15;

	private const int RESTITLE_SEB_TITLE_START04 = 15;

	public SubForm newGame_form;

	private const int HOBJ_MAX = 20;

	private const int HOBJP_EXIST = 0;

	private const int HOBJP_PDATAID = 1;

	private const int HOBJP_PX = 2;

	private const int HOBJP_PY = 3;

	private const int HOBJP_DIRECT = 4;

	private const int HOBJP_FRAME = 5;

	private const int HOBJP_END = 6;

	private int[][] ta_data;

	private static readonly int[] TITLE_GUEST;

	private const int TITLE_INIT_PY_MIN = 210;

	private const int TITLE_INIT_PY_MAX = 217;

	private const int TITLE_MOVE_V = 1;

	private int APPEAR_TIME;

	private int apeear_cnt;

	internal int frame_;

	public const string CAPTION1 = "街の名前(全角７文字)";

	public const string CAPTION2 = "冒険者の名前(全角６文字)";

	private const int SIDE_LEFT = -18;

	private const int SIDE_RIGHT = 254;

	private const int SIDE_FADEFRAME = 4;

	private int[][] zsort_mhobj;

	private static string kairoAdUrl_jp;

	private static string kairoAdUrl_en;

	private static string kairoAdAmazonUrl_jp;

	private static string kairoAdAmazonUrl_en;

	private static int[] titleMenuStrs_sebF;

	public override string ToString()
	{
		return null;
	}

	public TitleForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private void ContinueGame()
	{
	}

	public void SmartBeginPaint(Graphics g)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private void NewGame()
	{
	}

	public void DrawTrophyEffect(Graphics g, int trophy_id, int subform_frame, int px, int py)
	{
	}

	public void Update_titleAnime()
	{
	}

	private void SetAppearCnt()
	{
	}

	public void ResetHobjExist(int index)
	{
	}

	public void Draw_titleAnime(Graphics g)
	{
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public void Init_newGameParam()
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public void Draw_saveSlot(Graphics g)
	{
	}

	private int[] Get_titleMenuStrs_sebF()
	{
		return null;
	}
}
