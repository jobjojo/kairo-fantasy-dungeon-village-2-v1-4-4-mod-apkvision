using data;
using game;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;

namespace form;

public class DebugForm : MyFormBase
{
	private UserData udat_;

	private const int MODE_PARAM = 0;

	private const int MODE_GAMEPARAM = 1;

	private const int MODE_WINDOW = 2;

	public int mode;

	public int state_;

	public int select_;

	public int frame_;

	public int ch_bgmIndex;

	public int ch_seIndex;

	public int ch_bgmVolumeIndex;

	public int ch_seVolumeIndex;

	public int[] ch_kickSound;

	public int[] ch_shootSound;

	public int human_job;

	public int human_weaponIndex;

	public int human_direct;

	public int human_seb;

	public int human_animeIndex;

	public int weapon_inside;

	public int weapon_anime;

	public int monster_dataId;

	public int monster_direct;

	public int monster_seb;

	public int monster_animeIndex;

	public int monster_anime;

	public int monster_ride_ok;

	public int monster_ride_dataId;

	public bool monster_checkFukidashi;

	public static int fenceSebIndex;

	public static int doorFrameIndex;

	public static int flg_objReset;

	public static int humanDataIndex;

	public static int monsterDataIndex;

	public int magicId;

	public int ef_index;

	public int maIndex;

	public static int resource_tenant;

	public static int appear_dungeon;

	public static int appear_manyMonster;

	public static int appear_humanMany;

	public static int resource_charaData;

	public static int resource_equip;

	public static int resource_item;

	public static int resource_asEvent;

	public static int resource_mPotRecipe;

	public static int resource_job;

	public static int resource_monster;

	public static int all_chara_niconicoMax;

	public static int all_chara_putUpMax;

	public static int all_tenantLvMax;

	public static int all_mpotParamMax;

	public static int all_item10;

	public static int menu_open;

	public static int all_myhome;

	public static int w_charaMyHomeBonus;

	public static int w_monsterAppear;

	public static int w_asevent;

	public static int w_monster;

	public static int w_townPopularBonus;

	public static int w_questContinue;

	public static int w_tenantStrenBonus;

	public static int chW_itemGet;

	public static int testCharaEva;

	public static int testCharaJobAllMax;

	public static int testCharaAll9999;

	public static int testMonsterEva;

	public int TEST_P1_TEAM;

	public int TEST_P1_POTENTIAL;

	public int TEST_P1_FORMATION;

	public int TEST_P2_TEAM;

	public int TEST_P2_POTENTIAL;

	public int TEST_P2_FORMATION;

	public int TEST_STADIUM;

	public int TEST_GROUND;

	public static int TEST_STATE;

	public static int max_fan;

	public static int max_assist;

	public static int max_nameValue;

	private int flg_loadCheck;

	private int flg_menuOpen;

	public static int flg_LVMAX_svisor;

	public static int flg_LVMAX_fanAct;

	public static int flg_LVMAX_sponsor;

	public static int flg_LVMAX_tenant;

	public static int tpp_index;

	public int tpp_scrollValue_;

	public const int TPP_DISPMAX = 13;

	public static int chFanBonusIndex;

	public static int ch_news;

	public static int ch_talks;

	public static int ch_eventMsgs;

	public static int ch_elements;

	public static int ch_popUp;

	public static int ch_questData;

	private int fukiIndex_;

	private int fukiFrame_;

	public static int ch_charge;

	private int charaEdit_dataId_;

	private int charaEdit_seb_;

	private int charaEdit_direct_;

	private int charaEdit_anime_;

	private int charaEdit_animeIndex_;

	private int charaEdit_animeCnt_;

	private int charaEdit_imgId_body_;

	private int charaEdit_imgId_hand_;

	private int charaEdit_imgId_hat_;

	private int charaEdit_imgId_head_;

	private int charaEdit_dataIdWeapon_index_;

	private Vector<int>[] imgListAry_;

	private bool monsterEdit_init_;

	private Vector<MonsterData> monsterEdit_dataList_;

	private int mapchip_dataId_;

	private int mapchip_frame_;

	private int mapchip_direct_;

	private int mapchip_river_sebF_;

	private int mapchip_river_ox_;

	private int mapchip_river_oy_;

	private int statusEffect_ch_;

	private int statusEffect_name_;

	private int statusEffect_frame_;

	private int statusEffect_anime_;

	private int quest_index_;

	private int quest_bossIndex_;

	private int monsterDataId_;

	private int rankUpTerm_;

	private string[][] TEXT_P0;

	private int scrollValue_;

	private int SCROLL_DISP_NUM;

	private int MAX_STATE;

	internal string[] on_off;

	internal string[] str_direct;

	internal string[] waku;

	internal string[] str_inside;

	internal string[] gender_name;

	internal string[] str_charge;

	private Vector3D[] chM_pos_x;

	private int[][] chM_moveData_x;

	private Vector3D[] chM_pos_z;

	private int[][] chM_moveData_z;

	public string[] tppStr;

	private int pageTop_worldMapDataId_;

	private int pageTop_areaCharaDataId_;

	private int pageTop_bossQuestDataId_;

	private int chFukidashi_guest1_;

	private int chFukidashi_guest2_;

	private bool pageChara_checkImg;

	private int battleTest_charaParam_;

	private int battleTest_monsterLv_;

	private int battleTest_monsterAppearEva_;

	private int battleTest_worldMapDataId_;

	private static int[] WORK_PAGE_GUEST_SEBARY;

	private static string[] WORK_PAGE_GUEST_SEBNAME;

	private static int[] WORK_PAGE_GUEST_ANIMEINDEXNUM;

	private Vector<int[]> work_xlsTownBonusList;

	private const int XLSTOWNBONUS_MAPID = 0;

	private const int XLSTOWNBONUS_INDEX = 1;

	private const int XLSTOWNBONUS_EVA = 2;

	private const int XLSTOWNBONUS_SETFLAG = 3;

	private const int XLSTOWNBONUS_TYPE = 4;

	private const int XLSTOWNBONUS_DATA1 = 5;

	private const int XLSTOWNBONUS_DATA2 = 6;

	private const int XLSTOWNBONUS_MAX = 7;

	private static Vector<int[]> work_xlsTownBonus_charaDataList;

	private static Vector<int[]> work_xlsTownBonus_asEventDataList;

	public const int XLSCHECKDATA_TYPE_INIT = 0;

	public const int XLSCHECKDATA_TYPE_EVENT = 1;

	public const int XLSCHECKDATA_TYPE_TOWNBONUS = 2;

	public const int XLSCHECKDATA_TYPE_AREACHARA = 3;

	public const int XLSCHECKDATA_TYPE_QUEST = 4;

	public const int XLSCHECKDATA_TYPE_MYHOMEBONUS = 5;

	public const int XLSCHECKDATA_TYPE_SHOP_TENANT = 6;

	public const int XLSCHECKDATA_TYPE_SHOP_ITEM = 7;

	public const int XLSCHECKDATA_TYPE_RANKUPBONUS = 8;

	public const int XLSCHECKDATA_TYPE_ASEVENT_BUILD_TENANT = 9;

	public const int XLSCHECKDATA_TYPE_ASEVENT_TOWNRANK = 10;

	public const int XLSCHECKDATA_TYPE_MAGICPOT = 11;

	private Vector<int[]> work_xlsMyHomeBonusList;

	private const int XLSMYHOMEBONUS_DATAID = 0;

	private const int XLSMYHOMEBONUS_EVA = 1;

	private const int XLSMYHOMEBONUS_SETFLAG = 2;

	private const int XLSMYHOMEBONUS_TYPE = 3;

	private const int XLSMYHOMEBONUS_DATA1 = 4;

	private const int XLSMYHOMEBONUS_DATA2 = 5;

	private const int XLSMYHOMEBONUS_MAX = 6;

	private static Vector<int[]> work_xlsMyHomeBonus_weaponDataList;

	private static Vector<int[]> work_xlsMyHomeBonus_armourDataList;

	private static Vector<int[]> work_xlsMyHomeBonus_accessoryDataList;

	private static Vector<int[]> work_xlsMyHomeBonus_itemDataList;

	private static Vector<int[]> work_xlsMyHomeBonus_tenantDataList;

	public DebugForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public bool Update_param()
	{
		return false;
	}

	public bool Update_gameParam()
	{
		return false;
	}

	public bool Update_window()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public void Draw_param(Graphics g)
	{
	}

	public void Draw_gameParam(Graphics g)
	{
	}

	public void Draw_window(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public void Draw_fenceAndPlain(Graphics g)
	{
	}

	public void Proc_effect(int efIndex)
	{
	}

	public void Draw_evaMap(Graphics g, int mode)
	{
	}

	public void SetChMoveData(Graphics g, float speed)
	{
	}

	public string[] GetTPPStr()
	{
		return null;
	}

	private void Draw_element(Graphics g)
	{
	}

	private void Draw_chara(Graphics g, int ox, int oy)
	{
	}

	private void Draw_chara_fromData(Graphics g, int ox, int oy, int dataId)
	{
	}

	private void Draw_monster(Graphics g, int ox, int oy, int monsterDataId)
	{
	}

	public void LogOut_charaSebData()
	{
	}

	public void LogOut_monsterRideData()
	{
	}

	private void Test_method()
	{
	}

	public void LogOut_xlsEdit()
	{
	}

	private bool Update_page_top()
	{
		return false;
	}

	private bool Update_page_chara()
	{
		return false;
	}

	private bool Update_page_friendMonster()
	{
		return false;
	}

	private bool Update_page_battleTest()
	{
		return false;
	}

	private bool Update_page_guest()
	{
		return false;
	}

	private bool Update_page_temp()
	{
		return false;
	}

	private bool Update_page_tenant()
	{
		return false;
	}

	private bool Update_page_blend()
	{
		return false;
	}

	private bool Update_page_magic()
	{
		return false;
	}

	private void LogOut_xls_top()
	{
	}

	private void LogOut_xls_attribute()
	{
	}

	private void LogOut_xls_else()
	{
	}

	private void Set_xls_townBonus_main()
	{
	}

	private void Set_xls_townBonus_list()
	{
	}

	public void Set_xls_townBonus_dataList()
	{
	}

	private void Set_xls_townBonus_fixData()
	{
	}

	private void Set_xls_townBonus_setData()
	{
	}

	private void Set_xls_checkData_main()
	{
	}

	private void Set_xls_checkData_setData()
	{
	}

	private void Set_xls_myHomeBonus_main()
	{
	}

	private void Set_xls_myHomeBonus_list()
	{
	}

	public void Set_xls_myHomeBonus_dataList()
	{
	}

	private void Set_xls_myHomeBonus_fixData()
	{
	}

	private void Set_xls_myHomeBonus_setData()
	{
	}

	private void Set_xls_tenantTop()
	{
	}

	private void Set_xls_tenantShopRank()
	{
	}

	private void Set_xls_myHomeBonus_main2()
	{
	}

	private void Set_xls_magicPotData()
	{
	}

	private void Set_xls_job()
	{
	}

	private void Set_xls_charaData()
	{
	}

	private void Set_xls_monsterData()
	{
	}

	private void Set_xls_equipData()
	{
	}

	private void Set_xls_itemData()
	{
	}

	private void Set_xls_RankUpTermData()
	{
	}

	private void Set_xls_asEventData()
	{
	}

	public void Proc_xlsEditLogOut_else()
	{
	}

	public static void SetChChargeNum(ref bool chargeMiss, ref int chargeLoopMax)
	{
	}
}
