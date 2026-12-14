using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class MAAGroup
{
	public AppData apdat_;

	private UserData udat_;

	public Vector<Character2> charaAndFriendMonsterList_;

	public Vector<Character2> enemyMonsterList_;

	public int state_;

	public int stateCnt_;

	public int tern_;

	public int escapeTernCnt_;

	public int oneTernTime_;

	public const int STATE_NONE = 0;

	public const int STATE_NORMAL = 1;

	public const int ONETERN_TIME = 80;

	public const int TERN_HUMAN = 0;

	public const int TERN_MONSTER = 1;

	public const int CHARGETIME_START = 10;

	public const int CHARGETIME_END = 32;

	public const int ESCAPETERN_CYCLE = 3;

	public float temp_dis;

	public Vector<int[]> deserializeFinal_charaAndFriendMonsterIdList_;

	public Vector<int[]> deserializeFinal_enemyMonsterIdList_;

	public const int CHARGE_WAIT = 3;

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

	public void Update_target()
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public void Release()
	{
	}

	public void SetChargeTimeHuman()
	{
	}

	public void SetChargeTimeMonster()
	{
	}
}
