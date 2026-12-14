using data;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Map
{
	public static AppData apdat_;

	private static UserData udat_;

	public const int STEP_W = 60;

	public const int STEP_H = 30;

	public static int MAPCHIP_WNUM;

	public static int MAPCHIP_HNUM;

	public static int MAPCHIP_WNUM2;

	public static int MAPCHIP_HNUM2;

	public int[][] appearPoint_;

	public int[][] gateAddress_;

	public static int[][][] MAPCHIP_SPOS;

	public static Vector doorPosList;

	public static int[][][] TOWN_ADDRESS;

	public static int[][][] MONSTERAPPEAR_ADDRESS;

	public static int[][][] PORT_ADDRESS;

	private int[] camera_pos;

	private int[] camera_pos_depth;

	public int[][] mapEva_;

	public int[][] mapEva_enemy;

	public byte[][] mapPlainSmallObj_;

	public static int DISP_ENEMYAREA;

	public static int DISP_EVA;

	public static int DISP_BUILDAREA;

	public const int SAVE_LINEINDEX_LAYER_TENANT = 1;

	public const int SAVE_LINEINDEX_LAYER_ROAD = 2;

	public const int SAVE_LINEINDEX_LAYER_GROUND = 3;

	public const int SAVE_LINEINDEX_APPEAR = 4;

	public const int SAVE_LINEINDEX_CONNER = 6;

	public const int SAVE_LINEINDEX_TOWN = 8;

	public const int SAVE_LINEINDEX_MONSTERAPPEAR = 10;

	public const int SAVE_LINEINDEX_PORT = 12;

	public const int DEPTH_GROUND = -200;

	public const int DEPTH_ROAD = -100;

	public const int DEPTH_NORMAL = 0;

	private static int[][] RIVER_EFF_DATA;

	private static readonly int[][] temp_off;

	private static readonly int[] CONVERT_MRC;

	public int[][] mapEvaMini;

	public const int DE1 = 100;

	public const int DE2 = 50;

	public const int DE3 = 30;

	public const float DH1 = 0.8f;

	public const float DH2 = 0.9f;

	public const float DH3 = 0.95f;

	public static readonly int[] DEF_ADD_ENEMY;

	public static readonly int[] DEF_ADD_ENEMY_PYRAMID;

	public static readonly float[] DEF_MULTI_HUMAN;

	public static readonly float[] DEF_MULTI_HUMAN_INVERSION;

	internal int DEF_INIT;

	private static int[] cstg_spos;

	private static Vector3D cstg_gpos;

	public int[][] BACHARA_OFF;

	public static int[] DISP_RECT;

	private static int[][] DISP_RECT_SPOS;

	private static int[][] DISP_RECT_ADDRESS;

	private static int[] MAPPLAINOBJ_DATA;

	private static int MAPPLAINOBJ_NONE;

	public const int GATEINDEX_TO_WORLD = 0;

	public const int GATEINDEX_TO_OUTAREA = 1;

	public const int GATEINDEX_TO_MAX = 2;

	private Vector<int[]> gateWorldAddressList;

	private Vector<int[]> gateOutAreaAddressList;

	private static int[][] PORT_OBJ_DATA;

	private static Vector3D[] PORT_OBJ_POS;

	private static int[][] PORT_OBJ_DATA2;

	private static Vector3D work_portObjPos_base;

	private static Vector3D work_portObjPos;

	private static int[] work_portObjCPos;

	private static int[] work_portObjAddress;

	private static int[] work_direct;

	public Vector<Vector<int[]>> guestRouteCacheList;

	public void Init()
	{
	}

	public static void CreateMap(WorldMapData worldMapData)
	{
	}

	public void LoadMap(byte[] source)
	{
	}

	public static void Load2()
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

	public void Draw_dynamicRender(Graphics g)
	{
	}

	public void Draw_staticRender(Graphics g)
	{
	}

	public bool InMap(int[] address)
	{
		return false;
	}

	public bool InMap(int xi, int yi)
	{
		return false;
	}

	public void Update_roadCompretion()
	{
	}

	public bool Check_equalTenantData(int e_x, int e_y, int tenantDataId, int dataLayerIndex)
	{
		return false;
	}

	public static Vector3D GetGlobalPosFromAddress(int[] address, Vector3D global_pos)
	{
		return null;
	}

	public static Vector3D GetGlobalPosFromAddress(int xi, int yi, Vector3D global_pos)
	{
		return null;
	}

	public static Vector3D GetGlobalPosFromAddress2(int xi, int yi, Vector3D global_pos)
	{
		return null;
	}

	public void Cal_evaCoatMulti(int[][] data, int cx, int cy, float[] muliti_param, int[][] array)
	{
	}

	public void Cal_evaCoatAdd(int[][] data, int cx, int cy, int[] add_param, int[][] array)
	{
	}

	public void Update_mapEva()
	{
	}

	public static bool Is_inTown(int xi, int yi)
	{
		return false;
	}

	public static bool Is_inTownFence(int xi, int yi)
	{
		return false;
	}

	public static bool Is_inTownFence_max(int xi, int yi, int length)
	{
		return false;
	}

	public static bool Is_inMap(int xi, int yi)
	{
		return false;
	}

	public Mapchip Get_mapchip(int xi, int yi)
	{
		return null;
	}

	public static Vector3D ChangeScreenToGlobal(int sx, int sy)
	{
		return null;
	}

	public int GetDirectToTown(int[] address)
	{
		return 0;
	}

	public void Spread_town()
	{
	}

	public void SetNextTownExtend()
	{
	}

	public void SetTownExtend(int townAddressIndex)
	{
	}

	public void DrawBuildAnimeChara(Graphics g, int dx, int dy, int depth, Tenant tenant, TenantData tenantData, int frame, int[] address)
	{
	}

	public void SetDispRectAddress()
	{
	}

	private void Set_mapPlainObj()
	{
	}

	public void Set_gate()
	{
	}

	public Vector<int[]> Get_gateWorldAddressList()
	{
		return null;
	}

	public Vector<int[]> Get_gateOutAreaAddressList()
	{
		return null;
	}

	public Vector<int[]> Get_gateAddressList(bool isOutArea, int gateDirect, ref Vector<int[]> addressList)
	{
		return null;
	}

	public bool Is_gateOutAreaAddress(int ax, int ay)
	{
		return false;
	}

	public void Proc_updateMapchip()
	{
	}

	private void Draw_portObj(Graphics g, Tenant tenant_port)
	{
	}

	private void Draw_portObj2(Graphics g, Tenant tenant_port)
	{
	}

	public int Get_criffSebF(Mapchip mapchip, int index)
	{
		return 0;
	}

	public void Init_guestRouteCache()
	{
	}

	public bool Is_guestRouteCache(int startAddressX, int startAddressY)
	{
		return false;
	}

	public void Reflect_guestRouteCache(ref Vector<Mapchip> mapchipList, int startAddressX, int startAddressY)
	{
	}

	public void Create_guestRouteCache(int startAddressX, int startAddressY)
	{
	}

	public void Proc_fixBridgeRoute()
	{
	}
}
