using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ui;
using main;

namespace game;

public class JobMasterPopup
{
	public AppData apdat_;

	public List<int> jobMasterCharaIds_;

	public List<bool> isJobMasterPopups_;

	public int frame_;

	public int popFrame_;

	public int count_;

	public int state_;

	public int STATE_CLOSE;

	public int STATE_OPEN;

	public const int MAX_FRAME = 100;

	public const int MOVE_SPEED = 8;

	public void Update()
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void AddMasterChara(CharacterData charaData, bool isJobPopup = false)
	{
	}

	public void ChangeChara(int charaId = -1)
	{
	}

	public int GetCharacterId()
	{
		return 0;
	}

	private bool GetIsPopup()
	{
		return false;
	}

	public static void DrawPopupWindow(Graphics g, int x, int y, int w, int h)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
