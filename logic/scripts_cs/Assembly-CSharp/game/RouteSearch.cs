using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class RouteSearch
{
	public AppData apdat_;

	public UserData udat_;

	public Canvas canvas_;

	public static RouteSearch instance;

	public static long proc_time1;

	public static long proc_time2;

	public static long cal_procTime;

	public const bool DEBUG_ROUTESEARCH_LOG = false;

	public Vector nodeList;

	public Vector node_chacheList;

	public const int ROUTECOST_ROAD = 5;

	public const int ROUTECOST_PLAIN = 50;

	private Vector<Mapchip> vec_moveMapchip;

	public static int error_line;

	public static int loop_cnt;

	public static RouteSearch GetInstance()
	{
		return null;
	}

	public void ClearNodeData(int goType)
	{
	}

	public Vector Get_nodelCacheList()
	{
		return null;
	}

	public void Set_nodeCacheList(Vector nodeList)
	{
	}

	public void Proc_clearCache()
	{
	}

	public void Search_main(int limitCost)
	{
	}

	public void Search_main_sea()
	{
	}

	public void Search_main_air()
	{
	}

	public Mapchip GetMinNode()
	{
		return null;
	}

	public Vector<Mapchip> RouteSearchMain(Character2 human, Mapchip start_mapchip, int goType, int limitCost)
	{
		return null;
	}

	public Vector<Mapchip> RouteSearchMain_air(Character2 human, Mapchip start_mapchip, int goType)
	{
		return null;
	}

	public Vector<Mapchip> RouteSearchMain_sea(Character2 human, Mapchip start_mapchip)
	{
		return null;
	}

	public void Set_tenantRoute()
	{
	}

	public bool Set_routeData(Character2 human, Mapchip start_mapchip, Mapchip goal_mapchip)
	{
		return false;
	}

	public void Debug_dispOut_movingData()
	{
	}

	private bool Is_routeSpOk(Mapchip mapchip1, Mapchip mapchip2)
	{
		return false;
	}
}
