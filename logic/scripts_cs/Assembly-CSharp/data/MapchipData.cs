using game;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class MapchipData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int spProcType_;

	public int img_;

	public int seb_;

	public int depth_;

	public int tenantDataId_;

	public int dataState_;

	public int groundAy_;

	public int mapchipGroundImgId_;

	public int mapchipOverWriteImgId_;

	public int criffImgId_;

	public const int FLAG_GROUND = 1;

	public const int FLAG_SKY = 2;

	public const int FLAG_DEPTH_ROAD = 4;

	public static MapchipData skyMapchipData;

	public static MapchipData data_plainData;

	public static MapchipData data_plainSmallObjData;

	public static MapchipData data_gateData;

	public static MapchipData data_riverData;

	public static Vector<MapchipData> data_seaDataList;

	public static MapchipData data_pierData;

	public static Vector<MapchipData> data_worldMapPlainDataList;

	public const int SPPROCTYPE_PLAIN_SMALLOBJ = 1;

	public const int SPPROCTYPE_BRIDGE = 2;

	public const int SPPROCTYPE_RIVER_EFF = 4;

	public const int SPPROCTYPE_SEA = 8;

	public const int SPPROCTYPE_PIER = 16;

	public const int SPPROCTYPE_WORLDMAP_PLAIN = 32;

	public const int SPPROCTYPE_STANDPLAIN = 64;

	public const int SPPROCTYPE_USE_ATTRIBUTE = 128;

	public const int MAPCHIPDRAW_TYPE_MYHOME = 0;

	public const int MAPCHIPDRAW_TYPE_STANDPLAIN = 1;

	public MapchipData()
	{
	}

	public MapchipData(string src)
	{
	}

	public static void Setting()
	{
	}

	public void Load(string src)
	{
	}

	public static void Draw_mapchip(Graphics g, int dx, int dy, int tenantDataId, int rotate)
	{
	}

	public static void DrawMapchip2(Graphics g, int cx, int cy, int tenantDataId, int rotate)
	{
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public TenantData Get_tenantData()
	{
		return null;
	}

	public static void Draw_mapchip_type(Graphics g, int ox, int oy, int mapchipDrawType, int direct)
	{
	}
}
