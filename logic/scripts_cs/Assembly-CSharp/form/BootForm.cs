using System;
using java.lang;
using java.util;
using kairo.unity.ui;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private const int WAIT = 4;

	private int frame_;

	private int loop_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private int frame_wait;

	private int frame_main;

	private byte[] regist_;

	private new SubForm dialog_;

	private string error_;

	private JThread th_;

	private Exception e_;

	private const int RESLOAD_IMG_KAIROSOFT = 10;

	private const int RESLOAD_IMG_LOADBACK01 = 11;

	private const int RESLOAD_IMG_LOADBACK02 = 12;

	private const int RESLOAD_IMG_LOADBACK03 = 13;

	private const int RESLOAD_IMG_LOAD_BAR = 14;

	private const int RESLOAD_IMG_CHARA = 15;

	private const int RESLOAD_SEB_CHARA = 15;

	private ResourceManager resLoad_;

	private const int STATE_BOOT = 0;

	private const int STATE_LOAD = 1;

	private const int STATE_REGIST = 2;

	private const int STATE_ERROR = 3;

	private const int STATE_FINISH = 4;

	private const int STATE_VERSIONUP = 5;

	private int state_;

	private static readonly int[][] softLabels_;

	private bool initialized_;

	private int anime_mode;

	private int anime_ballY;

	private int anime_cnt;

	private const int ANIME_LEFT_X = 66;

	private const int ANIME_RIGHT_X = 174;

	private const int ANIME_ONEWAY_TIME = 20;

	private const int ANIME_KICK_TIME = 5;

	private Vector<int> loadBox_charaList_;

	private int loadNumber_;

	private static Vector<Image> work_imageList;

	private static Vector<Image>[] work_imageListAll;

	private const int IMAGEATLAS_NUM = 3;

	public const int IMAGEATLAS_SIZE = 2048;

	public static bool IS_CREATE_IMAGEATLAS;

	public override string ToString()
	{
		return null;
	}

	public BootForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void Init2()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void SmartBeginPaint(Graphics g)
	{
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

	public void LoadBox(Graphics g, string str, int cnt, int num)
	{
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	public void Run()
	{
	}

	public void Load()
	{
	}

	public void UpdateScoreFromNetwork()
	{
	}

	public byte[][] DivServerData(string url)
	{
		return null;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private void Setting()
	{
	}

	public void Set_pic()
	{
	}

	private void Init_loadBox_charaList()
	{
	}

	private void Draw_loadBox_charaList(Graphics g, int ox, int oy, int index)
	{
	}

	private void Init_loadNumber()
	{
	}

	private void Update_loadNumber()
	{
	}

	private string Get_loadNumberStr()
	{
		return null;
	}

	private void Create_imageAtlas()
	{
	}

	public static Vector<Image>[] Get_imageAtlas_imageListAll()
	{
		return null;
	}

	public static Vector<Image> Get_imageAtlas_imageList(int imageAtlasIndex)
	{
		return null;
	}

	public void Load_resource_ios()
	{
	}
}
