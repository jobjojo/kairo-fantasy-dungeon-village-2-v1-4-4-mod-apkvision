using kairo.unity.surface;
using kairo.unity.ui;

namespace kairo.unity.form;

public class LanguageSelectForm : LibraryFormBase
{
	private const int FRAME_MAX = 24;

	private int frame_;

	private string[] langs_;

	private int index_;

	private string location_;

	private bool draw2rows_;

	private string[] results_;

	private LanguageSelectForm()
		: base(0)
	{
	}

	public LanguageSelectForm(string[] languages, int index, string customPackLocation)
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private void DrawLanguageTitle(Graphics g, string title, float dx, float dy, int width, int height, int color)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public string[] GetResults()
	{
		return null;
	}

	private void CreateLangPack()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
