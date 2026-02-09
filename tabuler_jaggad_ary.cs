 using System;
class tabuler_jaggad
{
	static void Main()
	{
		
		Console.WriteLine("enter your array row size:-");
		int length=Convert.ToInt32(Console.ReadLine());
		int[][]jarr=new int[length][];
		
		
		Console.WriteLine("enter your array column size:-");
		int col;
		for(int i=0; i<jarr.Length; i++)
		{
			col=Convert.ToInt32(Console.ReadLine());
			jarr[i]=new int [col];
		}
		
		Console.WriteLine("this is total length of array="+jarr.Length);
		
		
		for(int i=0; i<jarr.Length; i++)
		{
			for(int j=0; j<jarr[i].Length; j++)
			{
				Console.Write("enter your element:-");
				jarr[i][j]=Convert.ToInt32(Console.ReadLine());
			}
		}
		
		for(int i=0; i<jarr.Length; i++)
		{
			for(int j=0; j<jarr[i].Length; j++)
			{
				Console.Write(jarr[i][j]+" ");
			} 
			Console.WriteLine();
		}
		Console.ReadLine();
	}
}