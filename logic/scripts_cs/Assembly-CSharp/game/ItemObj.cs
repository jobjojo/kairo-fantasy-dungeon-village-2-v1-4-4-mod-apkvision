using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class ItemObj
{
	private static AppData apdat_;

	private static UserData udat_;

	public Vector3D pos_;

	public Vector3D fallPos_;

	public Vector3D v_;

	public Vector3D a_;

	public int parabolaTime_;

	public int[] address_;

	public int state_;

	public int stateCnt_;

	public int treasureType_;

	public int treasureDataId_;

	public int wait_;

	public int[] paramI_;

	public const int STATE_PARABOLA = 2;

	public const int STATE_TRESUREBOX = 3;

	public const int STATE_DISCOVER = 5;

	public const int STATE_TRESUREBOX_PRIDISP = 6;

	public const int PARAMI_MAX = 0;

	private static readonly int[] DISCOVER_ANIME;

	public float temp_dis;

	public const int TREASUREBOS_PRIDISP_TIME = 20;

	public const int TREASURE_DROPRATE = 6;

	public const int TREASURE_DROPRARERATE = 15;

	private static int[] camera_pos;

	private static Vector3D shadow_pos;

	private static int[] shadow_cpos;

	private static int[] shadow_cpos_dynamicRender;

	private static int[] temp_spos;

	private static Vector appearAreaList;

	private static Vector dropItemList;

	private static Vector dropWeaponList;

	private static Vector dropArmourList;

	private static Vector dropAccessoryList;

	public static void Setting()
	{
	}

	public void Init()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public bool Update()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public static ItemObj RegistDropItem2_parabola(int[] appear_address, int treasureType, int treasureDataId)
	{
		return null;
	}

	public static ItemObj RegistDropItem3_here(Vector3D appear_pos, Character2 human, Character2 monster)
	{
		return null;
	}

	public void Proc_getTreasure()
	{
	}

	public static void Proc_getTreasure2(int treasureType, int treasureDataId)
	{
	}

	public void Draw_treasureIcon_insert(Graphics g, int ox, int oy, bool insert = false, int depth = 0)
	{
	}
}
