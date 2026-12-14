using data;
using java.io;
using kairo.unity.ui;
using main;

namespace game;

public class Mapchip
{
	public AppData apdat_;

	private UserData udat_;

	private Tenant tenant_;

	public int[] tenantDataId_;

	public int state_;

	public int routeState_;

	public int[] mapchipDataId_;

	public int[] mapchipFrame_;

	public int mapchipInversion_;

	public int mapchipRoadCompretion_;

	public int mapchipFence_;

	public int[] address_;

	public bool[] routeSp_;

	public int flag_;

	public bool is4Ground_;

	public int[] mapchipDataId_backup_;

	public int[] mapchipFrame_backup_;

	public const int FLG_BUILDABLE = 1;

	public const int FLG_ENEMYAREA = 2;

	public const int STATE_NONE = 0;

	public const int STATE_TENANT = 1;

	public const int STATE_MAPCHIPOBJ = 2;

	public const int STATE_ROAD = 3;

	public const int STATE_PLAIN = 4;

	public const int STATE_FENCE = 5;

	public const int STATE_ENTRANCE1 = 6;

	public const int STATE_ENTRANCE2 = 7;

	public const int STATE_DUNGEON = 8;

	public const int STATE_SEA = 11;

	public const int STATE_BACKGROUND_OBJ = 12;

	public const int STATE_RIVER = 13;

	public bool done;

	public int cost;

	public Mapchip from;

	public static int[][] FENCE_OFF;

	public static int[] FENCE_FRAME;

	public static int[][] DOOR_OFF;

	public const int DATALAYER_TOP = 0;

	public const int DATALAYER_ROAD = 1;

	public const int DATALAYER_GROUND = 2;

	public const int DATALAYER_MAX = 3;

	public int deserializeFinal_tenantObjId_;

	public const int FENCE_UP = 0;

	public const int FENCE_DOWN = 1;

	public const int FENCE_RIGHT = 2;

	public const int FENCE_LEFT = 3;

	public const int FENCE_LEFTUP = 4;

	public const int FENCE_RIGHTUP = 5;

	public const int ROUTESTATE_NOTPASS = 0;

	public const int ROUTESTATE_ROAD = 1;

	public const int ROUTESTATE_PLAIN = 2;

	public const int ROUTESTATE_NOTIN = 3;

	public const int ROUTESTATE_PASS = 4;

	public static readonly bool[][] CH_ROUTE;

	public Mapchip(int xi, int yi)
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

	public void Deserialize_final()
	{
	}

	public void Draw(Graphics g, bool offscreen)
	{
	}

	public void Build_tenant(Tenant tenant, int tenantDataId, int mapchipDataId, int mapchipFrame)
	{
	}

	public void Build_road(int tenantDataId)
	{
	}

	public void Build_backObj(int tenantDataId, int rotate)
	{
	}

	public void Destruct_tenant(bool effect)
	{
	}

	public void Destruct_road()
	{
	}

	public void Destruct_backObj(bool effect)
	{
	}

	public void SetTenant(Tenant tenant)
	{
	}

	public Tenant Get_tenant()
	{
		return null;
	}

	public void Set_fecnceData(int fenceId)
	{
	}

	public void Set_mapchipDataId(int mapchipDataId, int mapchipDataIndex, int mapchipFrame)
	{
	}

	public int Get_mapchipDataId(int mapchipDataIndex)
	{
		return 0;
	}

	public int Get_mapchipFrame(int mapchipDataIndex)
	{
		return 0;
	}

	public int Get_mapchipFrame()
	{
		return 0;
	}

	public void Set_mapchipFrame(int mapchipDataIndex, int mapchipFrame)
	{
	}

	public MapchipData Get_mapchipData(int layerIndex = -1)
	{
		return null;
	}

	public void Set_tenantDataId(int tenantDataId, int dataLayerIndex = 0)
	{
	}

	public TenantData Get_tenantData(int dataLayerIndex = -1)
	{
		return null;
	}

	public void Change_state(int nextState)
	{
	}

	public bool Is_state(int state)
	{
		return false;
	}

	public int Get_groundState()
	{
		return 0;
	}

	public void Change_routeState(int routeState)
	{
	}

	public bool Is_routeState(int routeState)
	{
		return false;
	}

	public void Set_routeSp(int rotate)
	{
	}

	public void Reset_routeSp()
	{
	}

	public bool Is_portMapchip()
	{
		return false;
	}

	public void LogOut_info()
	{
	}

	public static void BackUp_mapchipDataId()
	{
	}

	public static void Check_mapchipDataId()
	{
	}
}
