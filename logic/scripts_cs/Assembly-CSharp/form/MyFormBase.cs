using kairo.unity.form;
using kairo.unity.surface;
using kairo.unity.ui;
using main;
using surface;

namespace form;

public class MyFormBase : FormBase
{
	public class Button
	{
		public delegate void Active(ref bool active, ref bool light, object[] objs = null);

		public delegate int[] Area(object[] objs = null);

		public delegate void Render(Graphics g, float x, float y, object[] objs = null);

		public delegate void Action(object[] objs = null);

		private Active active_;

		private Area area_;

		private Render render_;

		private Action action_;

		private MyFormBase parent_;

		public object object_;

		public void SetActive(Active active)
		{
		}

		public void SetArea(Area area)
		{
		}

		public void SetRender(Render render)
		{
		}

		public void SetAction(Action action)
		{
		}

		public Button(MyFormBase form, object obj = null)
		{
		}

		public int[] Draw(Graphics g, float x, float y, int[] command, object[] objs = null)
		{
			return null;
		}

		public int[] DrawScrollList(Graphics g, float x, float y, int[] command, object[] objs)
		{
			return null;
		}

		public void PushAction()
		{
		}
	}

	internal IApplication app_;

	internal static AppData apdat_;

	internal Canvas canvas_;

	internal FormManager formMan_;

	internal GameView view_;

	internal GamePad pad_;

	internal int update_;

	internal int draw_;

	internal SubForm dialog_;

	internal int result_;

	internal int arwFrame_;

	private int[] drawWindow_tmp;

	internal static readonly int WNDFLAG_LEFT_ARW;

	internal static readonly int WNDFLAG_RIGHT_ARW;

	internal static readonly int WNDFLAG_BOX;

	internal static readonly int WNDRET_TOP;

	internal static readonly int WNDRET_RIGHT;

	internal static readonly int WNDRET_BOTTOM;

	internal static readonly int WNDRET_LEFT;

	internal static readonly int WNDRET_BOX_TOP;

	internal static readonly int WNDRET_BOX_RIGHT;

	internal static readonly int WNDRET_BOX_BOTTOM;

	internal static readonly int WNDRET_BOX_LEFT;

	internal static readonly int WNDRET_BOX_END;

	private static int fontSize_;

	public Button systemButton_;

	private int[] SetSystemButtonArea_;

	public const int SYSTEMBUTTON_BASE_BUTTON = 0;

	public const int SYSTEMBUTTON_BASE_BUTTON_MINI = 1;

	public const int SYSTEMBUTTON_BOUKENCOM_SEB_BUTTON = 2;

	public const int SYSTEMBUTTON_BOUKENCOM_SEB_BUTTON_MARGIN = 3;

	public const int SYSTEMBUTTON_BUILD_BUTTON = 4;

	public const int SYSTEMBUTTON_SUBFORM_ICONBUTTON = 5;

	public const int SYSTEMBUTTON_GAMEFORM_QUESTBUTTON = 6;

	public const int SYSTEMBUTTON_BASKETCOM_SEB_BUTTON = 7;

	public const int SYSTEMBUTTON_BASKETMATCH_SEB_BUTTON = 8;

	public const int SYSTEMBUTTON_BASEBALL_SEB_BUTTON = 9;

	public const int SYSTEMBUTTON_TITLE_SEB_BUTTON = 10;

	public const int SYSTEMBUTTON_BASKETMATCH_PLAYERINFO = 11;

	public const int SYSTEMBUTTON_EDIT_BUTTON = 12;

	public const int SYSTEMBUTTON_EDIT_BUTTON_STR = 13;

	public const int SYSTEMBUTTON_MATCH_CAMERA = 14;

	public const int SYSTEMBUTTON_PHOTO = 15;

	public static int DRAWBUTTON_BLENDMODE;

	public static int[] DRAWBUTTON_BLENDCOLOR;

	public static string[] BLENDMODE_NAME;

	public static bool DRAWBUTTON_RENDERMODE_USE;

	public static int DRAWBUTTON_RENDERMODE_OP;

	public static int DRAWBUTTON_RENDERMODE_SRC;

	public static int DRAWBUTTON_RENDERMODE_DST;

	public static string[] RENDERMODE_NAME;

	private static int[][] TOUCH_MARGIN;

	private static int[] touchArea_;

	private static int[] touchCommand;

	internal MyFormBase(int id)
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

	public override void Draw(Graphics g)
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

	public static string Yen(long value)
	{
		return null;
	}

	public static string Yen(long value, bool cs)
	{
		return null;
	}

	public static string Manyen(long value)
	{
		return null;
	}

	public static string Manyen(long value, bool omit)
	{
		return null;
	}

	public static string Manyen(long value, bool omit, bool cs)
	{
		return null;
	}

	public static string Unit(long value, bool cs)
	{
		return null;
	}

	internal static string Comma(long value)
	{
		return null;
	}

	internal string Format(string str, int len)
	{
		return null;
	}

	internal string Format(string str, int len, char padding)
	{
		return null;
	}

	internal string Format(int v, int len)
	{
		return null;
	}

	internal string Format(int v, int len, char padding)
	{
		return null;
	}

	internal string Format(long v, int len)
	{
		return null;
	}

	internal string Format(long v, int len, char padding)
	{
		return null;
	}

	public static string Replace(string text, string arg)
	{
		return null;
	}

	public string Replace(string text, string oldStr, string newStr)
	{
		return null;
	}

	internal bool Active()
	{
		return false;
	}

	internal bool Push(string text)
	{
		return false;
	}

	internal bool Push(string text, string cmds)
	{
		return false;
	}

	internal bool Push(string text, string cmds, int defaultSelect)
	{
		return false;
	}

	internal bool Pop(int result)
	{
		return false;
	}

	internal bool Check(int flag, int bit)
	{
		return false;
	}

	internal static bool Jp()
	{
		return false;
	}

	internal static bool En()
	{
		return false;
	}

	internal static bool Korea()
	{
		return false;
	}

	internal static bool Zh()
	{
		return false;
	}

	internal static bool Zh_CN()
	{
		return false;
	}

	internal static bool Th()
	{
		return false;
	}

	internal static bool De()
	{
		return false;
	}

	internal static bool Ru()
	{
		return false;
	}

	internal static bool Fr()
	{
		return false;
	}

	internal static bool Pt()
	{
		return false;
	}

	internal static bool It()
	{
		return false;
	}

	internal static bool Es()
	{
		return false;
	}

	internal static bool Tr()
	{
		return false;
	}

	internal static bool Hi()
	{
		return false;
	}

	internal static bool LanguageAddVersion()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public virtual bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public int Tv(int type, int value)
	{
		return 0;
	}

	internal int[] DrawWindow(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int barArwSpace, int flag)
	{
		return null;
	}

	internal int[] DrawWindow2(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int barArwSpace, int flag, int ay)
	{
		return null;
	}

	public static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public static int GetBoxFooterY(int boxBottom)
	{
		return 0;
	}

	public static string LT(string text)
	{
		return null;
	}

	public static string LT(string text, string arg)
	{
		return null;
	}

	public static string LT(string text, long arg)
	{
		return null;
	}

	public TextFormat LF(string format)
	{
		return null;
	}

	public static string YEN(string text, long value)
	{
		return null;
	}

	public static string YEN(string text, long value, bool comma)
	{
		return null;
	}

	public static string UNI(string text, long value)
	{
		return null;
	}

	public static string UNI(string text, long value, bool comma)
	{
		return null;
	}

	public static void PushFontSize(Graphics g, int size)
	{
	}

	public static void BackFontSize(Graphics g)
	{
	}

	public void Init_systemButton()
	{
	}

	public bool Is_topForm()
	{
		return false;
	}

	public static bool Is_existForm(int formId)
	{
		return false;
	}

	public int[] DrawButton(Graphics g, int[] command, float x, float y, Button.Render Draw, Button.Area buttonArea, Button.Active ActiveCheck, object[] objs, bool touchRegist = true)
	{
		return null;
	}

	public int[] AddTouch(Graphics g, int[] area, int[] command)
	{
		return null;
	}

	public int[] AddTouch(Graphics g, int x, int y, int w, int h, int[] command)
	{
		return null;
	}

	public static int[] GetTouchCommand_click(int keyID = 0, sbyte margin = 0, sbyte mark = 0, sbyte maxPriority = 0, sbyte through = 0, int extendValue = -1)
	{
		return null;
	}

	public static int[] GetTouchCommand_keyPress(int keyID = 0, sbyte margin = 0, sbyte mark = 0, sbyte maxPriority = 0, sbyte through = 0, int extendValue = -1)
	{
		return null;
	}

	public static int[] GetTouchCommand_select(int gameViewValue, sbyte touchFRect = 0, sbyte margin = 0, sbyte maxPriority = 0, sbyte touchThrough = 0, int extendValue = -1)
	{
		return null;
	}

	public static int[] GetTouchCommand_select_keyClick(int gameViewValue, sbyte touchFRect = 0, sbyte margin = 0, sbyte maxPriority = 0, sbyte touchThrough = 0, int extendValue = -1)
	{
		return null;
	}

	public static int[] GetTouchCommand_page(int gameViewValue, sbyte touchFRect = 0, sbyte margin = 0, sbyte maxPriority = 0, sbyte touchThrough = 0, int extendValue = -1)
	{
		return null;
	}
}
