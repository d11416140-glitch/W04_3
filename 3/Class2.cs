using System;

public class Test
{
	private int mid;
    private int final;

	public Test (int mid, int final)
	{
		this.mid = mid;
        this.final = final;
    }	
	public void setmid(int mid)
	{
        this.mid = mid;
    }
	public void setfinal(int final)
	{
        this.final = final;
	}
	public int getmid()
	{
		return mid;
    }
	public int getfinal()
	{
		return final;
	}
	public double getavg()
	{
		return (mid + final) / 2.0;
    }
}
