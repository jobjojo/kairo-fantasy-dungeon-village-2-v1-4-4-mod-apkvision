using java.lang;
using kairo.unity.ui;
using main;

namespace form;

public class PrintForm : MyFormBase
{
	private new AppData apdat_;

	private JRuntime runtime_;

	private int loop_;

	public PrintForm()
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

	public override void Draw(Graphics g)
	{
	}

	public void DrawNum(Graphics g, long value, int x, int y, int w)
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

	public override bool CheckMainWindow()
	{
		return false;
	}
}
