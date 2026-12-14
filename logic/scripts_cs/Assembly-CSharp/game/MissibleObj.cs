using java.io;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class MissibleObj
{
	public AppData apdat_;

	private UserData udat_;

	public int objType_;

	public Vector3D pos_;

	public Character2 sourceChara_;

	public Character2 targetChara_;

	public Vector3D v_;

	public Vector3D a_;

	public int[] address_;

	public int direct_;

	public int endTime_;

	public int state_;

	public int stateCnt_;

	public int weaponDataId_;

	public int moveDegree_;

	public int[] paramI_;

	public int loadData_sourceChara_;

	public int loadData_targetChara_;

	public const int STATE_NONE = 0;

	public const int STATE_TENANT = 1;

	public const int STATE_ROAD = 2;

	public const int TYPE_ARROW = 0;

	public const int TYPE_GUN = 1;

	public const int TYPE_MAGIC00 = 2;

	public const int TYPE_MAGICDAMAGE = 3;

	public const int TYPE_MAGIC00_RECOVER = 4;

	public const float ARROW_OFF = 50f;

	public const float ARROW_SPEED = 17f;

	public const float GUN_SPEED = 25.5f;

	public static readonly int[] ARROW_OY;

	public const float MAGIC_SPEED = 10f;

	public static readonly int[] COLLIID_TYPE_TO_DATA;

	public static readonly int[] EXIST_TIME;

	public const int PARAMI_MAGICID = 0;

	public const int PARAMI_DAMAGE = 1;

	public const int PARAMI_TARGET_OBJID = 2;

	public const int PARAMI_MAX = 3;

	public int[] deserializeFinal_sourceCharaParam_;

	public int[] deserializeFinal_targetCharaParam_;

	private static int[] screen_pos;

	private static int[] camera_pos;

	private static int[] camera_pos2;

	private static int[] camera_pos_shadow_depth;

	private static Vector3D arrowBack_gpos;

	private static Vector3D shadow_pos;

	private static Matrix matrix_draw;

	public void Init()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Deserialize_final()
	{
	}

	public bool Update()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw_arrow(Graphics g)
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public static MissibleObj Regist_missibleObj(int type, Character2 sourceChara, Character2 targetChara, int endTime = 0)
	{
		return null;
	}

	public bool Proc_collision()
	{
		return false;
	}
}
