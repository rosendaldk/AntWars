using System;
using System.Collections.Generic;

namespace Myrekrig
{
	public class A5Brain
	{
		public uint rnd;
		public short xpos, ypos, xmad, ymad;
		public short antal, lastbar, type;
	}

	public class A5Ant : IAnt
	{
		public A5Ant(ushort xpos, ushort ypos, byte team)
		{
			XPos = xpos;
			YPos = ypos;
			Team = team;
			Age = 0;
			LastTurnMoved = 0;
			mem = new A5Brain();
			Random rng = new Random();
			mem.rnd = (uint)rng.Next(10000000);
		}

		public bool HasFood { get; set; }
		public ushort XPos { get; set; }
		public ushort YPos { get; set; }
		public byte Team { get; set; }
		public ushort Age { get; set; }
		public ushort LastTurnMoved { get; set; }
		public A5Brain mem { get; set; }

		public byte Think(SquareData[] fields, List<IAnt> allMems)
		{
			int bar = 0;
			int x = mem.xpos;
			int y = mem.ypos;
			int xm = mem.xmad;
			int ym = mem.ymad;

			if (mem.type != 1)
			{
				mem.rnd = mem.rnd * 25 + 123;

				if (mem.rnd % 5 == 1)
				{
					mem.rnd = mem.rnd * 25 + 123;
					bar = (int)(mem.rnd % 5 + 8);
				}
				else
				{
					bar = mem.lastbar;
				}

				if (((Math.Abs(x) + ((bar == 1 || bar == 3) ? 1 : 0)) % 2 != 0) &&
						((Math.Abs(y) + ((bar == 4 || bar == 2) ? 1 : 0)) % 2 != 0))
				{
					bar = mem.lastbar;
				}

				for (int i = 1; i <= 4; i++)
				{
					if (fields[i].NumFood > fields[i].NumAnts + 5)
					{
						bar = i;
						mem.antal = fields[i].NumFood;
						xm = x;
						ym = y;
					}
				}

				if (x == xm && y == ym && fields[0].NumFood == 0)
				{
					xm = 0;
					ym = 0;
					mem.antal = 0;
				}

				if (fields[0].NumFood == 0 && (xm != 0 || ym != 0))
				{
					bar = Foo(x, y, xm, ym);
				}

				if (fields[0].NumFood > 0)
				{
					bar = Foo(x, y, 0, 0) + 8;
				}

				for (int i = 1; i < fields[0].NumAnts; i++)
				{
					if (i >= allMems.Count) break; // avoid overflow
					var myAnt = (A5Ant)allMems[i];
					if (xm == 0 && ym == 0)
					{
						if (myAnt.mem.antal > 0)
						{
							xm = myAnt.mem.xmad;
							ym = myAnt.mem.ymad;
							myAnt.mem.antal--;
						}
					}
					else
					{
						if (myAnt.mem.xmad == 0 && myAnt.mem.ymad == 0 && mem.antal > 0)
						{
							myAnt.mem.xmad = (short)xm;
							myAnt.mem.ymad = (short)ym;
							mem.antal--;
						}
					}
				}

				if (fields[0].NumAnts > 15)
				{
					mem.antal = 0;
				}
			}

			for (int i = 1; i <= 4; i++)
			{
				if (fields[i].Team != Team)
				{
					bar = i;
					mem.type = 1;
				}
			}

			switch (bar % 8)
			{
				case 1: x++; break;
				case 2: y--; break;
				case 3: x--; break;
				case 4: y++; break;
			}

			mem.xpos = (short)x;
			mem.ypos = (short)y;
			mem.xmad = (short)xm;
			mem.ymad = (short)ym;
			mem.lastbar = (byte)bar;

			return (byte)bar;
		}

		private static int Foo(int x, int y, int a, int b)
		{
			return Math.Abs(x - a) > Math.Abs(y - b)
					? (x > a ? 3 : 1)
					: (y > b ? 2 : 4);
		}
	}
}
