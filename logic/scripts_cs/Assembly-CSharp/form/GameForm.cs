using data;
using game;
using java.util;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace form;

public class GameForm : MyFormBase
{
	private int errFunc_;

	private int errLine_;

	private UserData udat_;

	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_USER = 2;

	public const int STATE_BACK = 3;

	public const int STATE_DUNGEON_SELECT = 4;

	public const int STATE_DUNGEON_MOVE = 5;

	public const int STATE_CHASE_CHARA = 6;

	public const int STATE_CHASE_TENANT = 7;

	public const int STATE_CHASE_ADDRESS = 8;

	public const int STATE_CAPTURE = 9;

	public int state_;

	public int stateCnt_;

	public static readonly int[][] softLabels_;

	private new SubForm dialog_;

	private SubForm subForm_;

	private SubForm menu_;

	public int frame_;

	public Vector questList_;

	public int questIndex_;

	public int[] cameraMoveGoalSpos;

	public int manyAppearHumanCnt_;

	public int test_manyAppearHuman;

	public int page_;

	private int questPushCount_;

	public long proc_time;

	public long draw_time;

	public static int BOTTOM_INFO_BAR;

	public static int VIEW_X;

	public static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	public const int SCR_EVENT = 0;

	public const int SCR_WAIT = 1;

	public const int SCR_SCENE = 2;

	public const int SCR_SPECIAL = 3;

	public const int SCR_SUBFORM = 4;

	public Vector script_;

	public int offYear_;

	public int offMonth_;

	public int offHour_;

	public long offMoney_;

	public int offSeason_;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	public static Offscreen offscreen_;

	public bool buildTrackX_;

	public bool buildTrachY_;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	private const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	private int cursorHideWait_;

	public bool autoSave_;

	public static int DISP_COPAREA;

	public static int[] MENU_BACK;

	public static int FLG_PROCESSTIME;

	public static int SHOW_FPS;

	public static int SHOW_MEMORY;

	public static int SHOW_ROUTETIME;

	public static int SHOW_PROCTIME;

	public static int SHOW_PDTIME;

	public static int SHOW_DRAWNUM;

	public static int SHOW_CHUUSER;

	public static int SHOW_DEBUGDRAW;

	public static int SHOW_DEBUGDRAW2;

	public static int SHOW_DEBUGDRAW3;

	public int LEAGUE_SCHEDULE_UPDATECNT;

	public const int LEAGUE_SCHEDULE_UPDATETIME = 12;

	public Vector3D buildTenant_gpos;

	public int[] buildTenant_cpos;

	public int[] buildCursor_pos;

	public int[] buildCursor_address;

	public static long pri_calTIme;

	public static long calTime;

	public bool addQuestFalse;

	public Vector charaList;

	public const int DLGID_TESTLIMIT = 105;

	private int[] chaseAddress_;

	private int[] chasePos_;

	public static int GAME_VIEW_W;

	public static int GAME_VIEW_H;

	public JobMasterPopup jobMasterPopup_;

	public static int CHARA_PUTUP_BONUS_TEST;

	private long offscreenMoney_;

	private string offscreenMoneyString_;

	public string build_btmMessage;

	public int build_btmCnt;

	private static int[] chBuildAddress;

	private int[] getScaleRange_tmp;

	private static int[] touch_startDragPos;

	private static int[] touch_pos;

	private static int[] touch_posAddress;

	private static int[] touch_startDragSPosCenter;

	private long lastPinchTime_;

	public Vector3D touchCameraSpeed_;

	public Vector3D touchCameraDecimal_;

	public FastVector touchCameraPoint_;

	public bool touchDragCamera_;

	public bool touchBuildDrag_;

	private static int[] touch_posAddress_old;

	private int[] buildEffectAddress;

	private int blinkCnt_;

	private const int BLINK_NONE_TIME = 40;

	private static int TEST_KEY1_VALUE1;

	public bool isUpdateStaticRender;

	public int updateStaticRenderNum;

	private static int[][][][] CHECK_PORTADDRESS;

	private static Vector<Mapchip> work_portMapchipList1;

	private static Vector<Mapchip> work_portMapchipList2;

	private static int[] work_portJudge;

	private static Vector<Mapchip> pierMapchipList;

	private bool captured_;

	private int captureBackupQuality_;

	private static int old_viewH;

	public override string ToString()
	{
		return null;
	}

	public GameForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public void ClearScript()
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandScene(int on)
	{
	}

	public void AddCommandSpecial(int[] arg)
	{
	}

	public void AddCommandSubForm(int type)
	{
	}

	public void Script()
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

	public void ChangeState(int state)
	{
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	public void Draw_topBar(Graphics g)
	{
	}

	public void Set_allDraw(int updateNum = 2)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void Draw_main(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	public void SetBuildBtmMessage(string str, int cnt)
	{
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public void Start_chProcTime()
	{
	}

	public void End_chProcTime()
	{
	}

	public void Start_dungeonGather(int startIndex)
	{
	}

	public bool IsInDrawScreen(int left, int top, int w, int h)
	{
		return false;
	}

	public bool Ch_buildAll(int addressX, int addressY, int tenantBuildMode, TenantData tenantData, bool updateHelpMsg)
	{
		return false;
	}

	public bool Ch_build(int ax, int ay, int tenantBuildMode, bool updateHelpMsg)
	{
		return false;
	}

	public void ProcBuild(int[] address, int rotate)
	{
	}

	public void UpdateBuildableData()
	{
	}

	public void UpdateEnemyAppearData()
	{
	}

	public void Add_quest()
	{
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	private void SetScale(int scale)
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void Set_cameraPosition(int x, int y)
	{
	}

	public void Set_cursorPosition(int x, int y)
	{
	}

	public void Draw_dungeonInfo(Graphics g, Quest quest)
	{
	}

	private void Draw_buildObj(Graphics g)
	{
	}

	public void Draw_buildSelectEffect(Graphics g, int xi, int yi)
	{
	}

	public bool IsTopFormMain()
	{
		return false;
	}

	public void Draw_rightTopInfo(Graphics g, int x, int y, bool isSubWindow, int updateCnt)
	{
	}

	public void Draw_questSlideWindow(Graphics g, int ox, int oy, Quest quest, bool isSubWindow)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private void Test_method()
	{
	}

	public void Test_key1()
	{
	}

	public void update_staticRender(int updateNum = 2)
	{
	}

	public bool Check_buildAblePort(int addressX, int addressY, int buildDirect)
	{
		return false;
	}

	public void Set_portBuildAble(int addressX, int addressY, int buildDirect)
	{
	}

	public Vector<Mapchip> Get_pierMapchipList(int portAddressX, int portAddressY, int portDirect)
	{
		return null;
	}

	public void Build_pier(int portAddressX, int portAddressY, int portDirect, Tenant tenant)
	{
	}

	private void Update_year()
	{
	}

	private void Update_month()
	{
	}

	private void Update_week()
	{
	}

	private void Update_time()
	{
	}

	public void Distribute_monsterFarmMonster()
	{
	}

	private void Open_charaWindow(Character2 chara)
	{
	}

	private bool Update_capture()
	{
		return false;
	}

	private void Draw_capture(Graphics g)
	{
	}

	public bool Is_captured()
	{
		return false;
	}

	public void CaptureMode()
	{
	}

	private void Capture()
	{
	}

	private void FinishCapture()
	{
	}

	public void Push_menuForm()
	{
	}

	public static int Get_menuFormOffsetY()
	{
		return 0;
	}
}
