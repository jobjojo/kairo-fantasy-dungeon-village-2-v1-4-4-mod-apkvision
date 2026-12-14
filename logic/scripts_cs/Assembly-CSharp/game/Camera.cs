using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Camera
{
	public AppData apdat_;

	public Canvas canvas_;

	public UserData udat_;

	private static Camera instance;

	public static Vector3D pos;

	public static Vector3D old_pos;

	public static Vector3D cursor_pos;

	public int state_;

	public static int[] camera_spos;

	public static int[] camera_cpos;

	public static Vector3D camera_gpos;

	public static int[] camera_address;

	public static int[] camera_gopos;

	public Vector3D v;

	public Character2 cursorChara_;

	public Tenant cursorTenant_;

	public Quest cursorQuest_;

	public Character2 old_cursorPlayer_;

	public Tenant old_cursorTenant_;

	public Quest old_cursorQuest_;

	public const float MAP_STEP_GW = 100f;

	public const float MAP_STEP_GH = 100f;

	public const int MAP_STEP_SW = 60;

	public const int MAP_STEP_SH = 30;

	public int cursorCnt_;

	public int subCursorCnt_;

	public const int CURSOR_MAX = 80;

	public const int SUBCURSOR_MAX = 100;

	public bool subTenant_touchOk_;

	internal long lastKeyTime_;

	internal long diffKeyTime_;

	public float cursorAccel_;

	public static int DRAW_CENTER_X;

	public static int DRAW_CENTER_Y;

	public static int DRAW_VIEW_X;

	public static int DRAW_VIEW_Y;

	public static int DRAW_VIEW_W;

	public static int DRAW_VIEW_H;

	public const int STATE_NORMAL = 0;

	public const int STATE_CHASE = 1;

	public const int STATE_MOVE = 2;

	public int[] temp_spos;

	public bool flg_disp;

	public static bool touchCursorRevision_;

	public static bool CAMERA_LIMIT;

	private static int[] temp_cstg;

	private static Vector3D temp_csta;

	private static int[] cgtc_spos;

	private static int[] temp_s;

	private static int[] KEY_MOVE_TW;

	private static int[] KEY_MOVE_NW;

	public int cursorPressCnt_;

	internal int[][] CAMERA_RECT;

	public static readonly int[] CURSOR_LIMIT_OFF;

	private static int[] temp_cursorSPos;

	private static int[] temp_cpos;

	private static Vector hitList;

	private static int[] work_cameraPos;

	private static int[] work_cameraAddress;

	private static Vector3D work_pos1;

	private static Vector3D work_pos2;

	private static Vector3D work_ret;

	private static int[] work_spos1;

	private static int[] work_spos2;

	public static Vector3D staticRender_cameraPos_;

	public static Camera GetInstance()
	{
		return null;
	}

	private Camera()
	{
	}

	public void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Update_pos()
	{
	}

	public void Draw_cameraPos(Graphics g)
	{
	}

	public static void ConvertScreenToCamera(Vector3D screen_pos, Vector3D camera_pos)
	{
	}

	public static void ConvertScreenToCamera(Vector3D screen_pos, int[] camera_pos)
	{
	}

	public static void ConvertScreenToCamera(int sx, int sy, int[] camera_pos)
	{
	}

	public static void ConvertScreenToCamera(int[] screen_pos, int[] camera_pos)
	{
	}

	public static void ConvertGlobalToScreen(Vector3D global_pos, Vector3D screen_pos)
	{
	}

	public static void ConvertGlobalToScreen(Vector3D global_pos, int[] screen_pos)
	{
	}

	public static void ConvertScreenToGlobal(int[] screen_pos, Vector3D global_pos)
	{
	}

	public static void ConvertScreenToGlobal(Vector3D screen_pos, Vector3D global_pos)
	{
	}

	public static void ConvertAddressToScreen(int[] address, int[] screen_pos)
	{
	}

	public static void ConvertAddressToGlobal(int[] address, Vector3D global_pos)
	{
	}

	public static void ConvertAddress2ToGlobal(int[] address, Vector3D global_pos)
	{
	}

	public static void ConvertAddress2ToGlobal(int xi, int yi, Vector3D global_pos)
	{
	}

	public static void ConvertScreenToAddress(int[] screen_pos, int[] address)
	{
	}

	public static void ConvertScreenToAddress(Vector3D screen_pos, int[] address)
	{
	}

	public static void ConvertGlobalToAddress(Vector3D global_pos, int[] address)
	{
	}

	public static void ConvertGlobalToAddressParcent(Vector3D global_pos, int[] parcent)
	{
	}

	public static void ConvertGlobalToAddress2(Vector3D global_pos, int[] address)
	{
	}

	public static void ConvertGlobalToCamera(Vector3D global_pos, int[] camera_pos)
	{
	}

	public void Update_normal()
	{
	}

	public void SetDungeonPos(Tenant dungeon)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void SetCameraRect()
	{
	}

	public int[][] GetCameraRect()
	{
		return null;
	}

	public static void SetDrawCenter(int viewX, int viewY, int viewW, int viewH)
	{
	}

	public void Draw_cursor(Graphics g)
	{
	}

	public void Collision(int cursor_sx, int cursor_sy)
	{
	}

	public void Set_cursorChara(Character2 chara)
	{
	}

	public Character2 Get_cursorChara()
	{
		return null;
	}

	public void Set_subTenant_(Tenant tenant)
	{
	}

	public Tenant Get_subTenant()
	{
		return null;
	}

	public static Vector3D Get_globalVecToScreenVec(float globalVx, float globalVz)
	{
		return null;
	}

	public static void ConvertScreenToCamera_dynamicRender(int[] screen_pos, int[] out_camera_pos)
	{
	}

	public static void ConvertGlobalToCamera_dynamicRender(Vector3D global_pos, int[] var_out)
	{
	}

	public void Set_initPos()
	{
	}

	public static bool Is_inScreen(int sx, int sy)
	{
		return false;
	}

	private bool Proc_updateTouchChara(float cursor_sx, float cursor_sy, int addW, int addH)
	{
		return false;
	}

	public bool Proc_updateTouchGetBonusItemTenant(float cursor_sx, float cursor_sy)
	{
		return false;
	}
}
