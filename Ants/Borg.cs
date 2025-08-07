using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Myrekrig.Ants
{
public class BorgAnt : IAnt
	{
		public bool HasFood { get; set; }
		public ushort XPos { get; set; }
		public ushort YPos { get; set; }
		public byte Team { get; set; }
		public ushort Age { get; set; }
		public ushort LastTurnMoved { get; set; }
		public BorgPrivData Memory { get; set; }

		private const int FOODSIZE = 20;
		private const int NANNYSIZE = 5;
		private const int QDANGER = 100;
		private const int QDANGERMAX = 500;
		private const int SLAVEMIN = 40;
		private const int SERVICETIME1 = 180;
		private const int SERVICETIME2 = 350;

		private const int QIDLE = 122;
		private const int QGETFOOD = 123;
		private const int QNOFOODFOUND = 124;
		private const int QGOINGHOME = 125;
		private const int QSEEKING = 126;
		private const int QFOUNDFOOD = 127;
		private const int QHAVEFOOD = 128;

		private const int QUEEN = 1;
		private const int NANNY = 2;
		private const int SLAVE = 3;
		private const int SQUAD = 4;
		private const int GUARD = 5;
		private const int SCOUT = 6;

		public BorgAnt(ushort xpos, ushort ypos, byte team)
		{
			XPos = xpos;
			YPos = ypos;
			Team = team;
			Age = 0;
			LastTurnMoved = 0;
			Memory = new BorgPrivData();
		}

		public class BorgPrivData
		{
			public uint random;
			public byte klasse;
			public int active;
			public BrainData brain;

			public BorgPrivData()
			{
				brain = new BrainData();
			}
		}

		public class BrainData
		{
			public QueenData queen = new QueenData();
			public WorkerData worker = new WorkerData();
		}

		public class QueenData
		{
			public short[] foodx = new short[FOODSIZE];
			public short[] foody = new short[FOODSIZE];
			public short[] foodnumber = new short[FOODSIZE];
			public short datas;
			public uint turn;
		}

		public class WorkerData
		{
			public short xpos, ypos, xdest, ydest, foodx, foody, foodnumber;
			public short danger, status, workturns, retning, turnchance;
		}

		private static int Random(int tal, ref uint randval)
		{
			uint a = (randval ^ 77) * 16811;
			randval = (a = (a << 16) + (a >> 16));
			return (tal != 0) ? (int)(a % (uint)tal) : 0;
		}

		private static int QMax(int a, int b) => a < b ? b : a;
		private static int QMin(int a, int b) => a > b ? b : a;
		private static int Borg_abs(int tal) => tal < 0 ? -tal : tal;

		private static int Borg_Random(int tal, ref uint randval)
		{
			uint a = (randval ^ 77) * 16811;
			randval = (a = (a << 16) + (a >> 16));
			return (tal != 0) ? (int)(a % (uint)tal) : 0;
		}

		private static int Borg_goto(BorgPrivData mem, int x, int y)
		{
			int[] dir = new int[2];
			dir[0] = (mem.brain.worker.xpos < x) ? 1 : 3;
			dir[1] = (mem.brain.worker.ypos < y) ? 2 : 4;

			if (mem.brain.worker.xpos == x)
				return dir[1];
			else if (mem.brain.worker.ypos == y)
				return dir[0];
			else if (Borg_abs(mem.brain.worker.xpos - x) > Borg_abs(mem.brain.worker.ypos - y))
				return dir[0];
			else
				return dir[1];
		}

		private static int Borg_gotodiag(BorgPrivData mem, int x, int y)
		{
			int[] dir = new int[2];
			dir[0] = (mem.brain.worker.xpos < x) ? 1 : 3;
			dir[1] = (mem.brain.worker.ypos < y) ? 2 : 4;

			if (mem.brain.worker.xpos == x)
				return dir[1];
			else if (mem.brain.worker.ypos == y)
				return dir[0];
			else if ((Borg_abs(mem.brain.worker.xpos - x) & 1) != ((Borg_abs(mem.brain.worker.ypos - y) & 1)))
				return dir[0];
			else
				return dir[1];
		}

		private static int Borg_gotorand(BorgPrivData mem, int x, int y)
		{
			int[] dir = new int[2];
			dir[0] = (mem.brain.worker.xpos < x) ? 1 : 3;
			dir[1] = (mem.brain.worker.ypos < y) ? 2 : 4;

			if (mem.brain.worker.xpos == x)
				return dir[1];
			else if (mem.brain.worker.ypos == y)
				return dir[0];
			else if (Random(2, ref mem.random) == 0)
				return dir[0];
			else
				return dir[1];
		}

		private static void B_insertfood(BorgPrivData qmemory, BorgPrivData smemory)
		{
			int i, k;
			int datas = qmemory.brain.queen.datas;

			i = 0;
			while (i < datas)
			{
				if (qmemory.brain.queen.foodx[i] == smemory.brain.worker.foodx &&
						qmemory.brain.queen.foody[i] == smemory.brain.worker.foody)
				{
					qmemory.brain.queen.foodnumber[i] = (short)QMin(qmemory.brain.queen.foodnumber[i], smemory.brain.worker.foodnumber);
					i = -1;
					break;
				}
				i++;
			}

			if (datas < FOODSIZE && i != -1)
			{
				qmemory.brain.queen.foodx[datas] = smemory.brain.worker.foodx;
				qmemory.brain.queen.foody[datas] = smemory.brain.worker.foody;
				qmemory.brain.queen.foodnumber[datas] = smemory.brain.worker.foodnumber;

				i = datas;
				while (i > 0 && (Borg_abs(qmemory.brain.queen.foodx[i]) + Borg_abs(qmemory.brain.queen.foody[i])) <
												 (Borg_abs(qmemory.brain.queen.foodx[i - 1]) + Borg_abs(qmemory.brain.queen.foody[i - 1])))
				{
					k = qmemory.brain.queen.foodx[i];
					qmemory.brain.queen.foodx[i] = qmemory.brain.queen.foodx[i - 1];
					qmemory.brain.queen.foodx[i - 1] = (short)k;

					k = qmemory.brain.queen.foody[i];
					qmemory.brain.queen.foody[i] = qmemory.brain.queen.foody[i - 1];
					qmemory.brain.queen.foody[i - 1] = (short)k;

					k = qmemory.brain.queen.foodnumber[i];
					qmemory.brain.queen.foodnumber[i] = qmemory.brain.queen.foodnumber[i - 1];
					qmemory.brain.queen.foodnumber[i - 1] = (short)k;
					i--;
				}
				qmemory.brain.queen.datas++;
			}
		}

		//BorgAnt GetAntMemory(List<IAnt> ants)
		//{

		//}
		BorgPrivData[] MyAnts(List<IAnt> ants)
		{
			var result = new List<BorgPrivData>();
			result.Add(Memory);
			result.AddRange(ants.Cast<BorgAnt>().Select(a => a.Memory).ToList());
			return result.ToArray();
		}

		public byte Think(SquareData[] felter, List<IAnt> ants)
		{
			int retval = 0;
			int num, t;

			if (Memory.klasse == GUARD && Memory.active == 424242)
			{
				num = 0;
				for (t = 1; t <= 4; t++)
				{
					if (felter[t].Team != felter[0].Team && felter[t].NumAnts > num)
					{
						retval = t;
						num = felter[t].NumAnts;
					}
				}
				return (byte)(retval + 8);
			}

			if (Memory.klasse == QUEEN && Memory.active == 424242)
				return (byte)QUEENFunc(felter, MyAnts(ants));

			if (Memory.klasse < 1 || Memory.klasse > 6 || Memory.active != 424242)
			{
				int result = 0;
				Memory.active = 424242;

				for (t = 1; t < felter[0].NumAnts; t++)
					if (MyAnts(ants)[t].klasse == QUEEN)
					{
						result = 1;
						break;
					}

				if (result == 0)
				{
					for (t = 1; t < felter[0].NumAnts; t++)
					{
						MyAnts(ants)[t].klasse = (byte)SCOUT;
						MyAnts(ants)[t].active = 424242;
						MyAnts(ants)[t].brain.worker.status = (short)QSEEKING;
						MyAnts(ants)[t].brain.worker.workturns = 90;
						MyAnts(ants)[t].brain.worker.turnchance = 7;
						MyAnts(ants)[t].brain.worker.xdest = (short)((15 + Random(10, ref MyAnts(ants)[t].random)) * (Random(2, ref MyAnts(ants)[t].random) != 0 ? -1 : 1));
						MyAnts(ants)[t].brain.worker.ydest = (short)((15 + Random(10, ref MyAnts(ants)[t].random)) * (Random(2, ref MyAnts(ants)[t].random) != 0 ? -1 : 1));
					}
					Memory.klasse = (byte)QUEEN;
					for (t = 0; t < FOODSIZE; t++)
					{
						Memory.brain.queen.foodx[t] = 0;
						Memory.brain.queen.foody[t] = 0;
						Memory.brain.queen.foodnumber[t] = 0;
					}
					Memory.brain.queen.datas = 0;
					return 0;
				}
				else
				{
					Memory.klasse = (byte)SLAVE;
					Memory.brain.worker.status = (short)QIDLE;
				}
				Memory.brain.worker.danger = 0;
			}

			num = 0;
			for (t = 1; t <= 4; t++)
			{
				if (felter[t].Team != Team && felter[t].NumAnts > num)
				{
					retval = t;
					num = felter[t].NumAnts;
				}
			}

			if (num != 0)
			{
				Memory.brain.worker.danger += (short)QDANGER;
				Memory.brain.worker.danger = (short)QMax(Memory.brain.worker.danger, QDANGERMAX / 2);
				if (Memory.brain.worker.danger > QDANGERMAX)
					Memory.brain.worker.danger = (short)QDANGERMAX;
				Memory.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
				Memory.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
				return (byte)(retval + 8);
			}

			if (Memory.klasse == NANNY)
			{
				if (Memory.brain.worker.xpos != 0 || Memory.brain.worker.ypos != 0)
				{
					retval = Borg_goto(Memory, 0, 0);
					Memory.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
					Memory.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
					return (byte)retval;
				}
				return 0;
			}

			if (Memory.brain.worker.danger != 0)
			{
				if (Borg_abs(Memory.brain.worker.xpos) + Borg_abs(Memory.brain.worker.ypos) > 60)
					Memory.brain.worker.danger--;
				else
					Memory.brain.worker.danger -= 5;
				if (felter[0].NumAnts == 1 && felter[0].NumFood != 0)
					Memory.brain.worker.danger = 0;
				return 0;
			}

			switch (Memory.klasse)
			{
				case SLAVE:
					return (byte)SLAVEFunc(felter, Memory);
				case SQUAD:
					return (byte)SQUADFunc(felter, Memory);
				case SCOUT:
					return (byte)SCOUTFunc(felter, Memory);
				default:
					Memory.active = 424242;
					Memory.klasse = (byte)SLAVE;
					Memory.brain.worker.status = (short)QGOINGHOME;
					return (byte)SLAVEFunc(felter, Memory);
			}
		}

		private static int QUEENFunc(SquareData[] felter, BorgPrivData[] mem)
		{
			int t, i, j, k, x, y;
			int firstfood = 0;

			mem[0].brain.queen.turn++;
			if (mem[0].brain.queen.turn == 100)
				for (t = 1; t < NANNYSIZE; t++)
					mem[t].klasse = (byte)NANNY;

			for (t = 1; t < felter[0].NumAnts; t++)
			{
				if (mem[t].klasse != NANNY)
				{
					if (mem[t].klasse == SCOUT && mem[t].brain.worker.status == QFOUNDFOOD && mem[t].brain.worker.foodnumber != 0)
						B_insertfood(mem[0], mem[t]);

					if (mem[0].brain.queen.foodnumber[0] != 0)
					{
						firstfood = 1;
						mem[t].klasse = (byte)SLAVE;
						mem[t].brain.worker.status = (short)QGETFOOD;
						mem[t].brain.worker.xdest = mem[0].brain.queen.foodx[0];
						mem[t].brain.worker.ydest = mem[0].brain.queen.foody[0];
						mem[0].brain.queen.foodnumber[0]--;
						if (mem[0].brain.queen.foodnumber[0] == 0)
						{
							for (i = 0; i < mem[0].brain.queen.datas - 1; i++)
							{
								mem[0].brain.queen.foodx[i] = mem[0].brain.queen.foodx[i + 1];
								mem[0].brain.queen.foody[i] = mem[0].brain.queen.foody[i + 1];
								mem[0].brain.queen.foodnumber[i] = mem[0].brain.queen.foodnumber[i + 1];
							}
							mem[0].brain.queen.datas--;
						}
					}
					else if (t < felter[0].NumAnts - (7 * (firstfood != 0 ? 0 : 1)))
					{
						mem[t].klasse = (byte)SCOUT;
						mem[t].brain.worker.status = (short)QSEEKING;
						if (mem[0].brain.queen.turn < 500)
						{
							mem[t].brain.worker.workturns = 70;
							mem[t].brain.worker.turnchance = 5;
							do
							{
								x = Random(35, ref mem[t].random);
								y = Random(35, ref mem[t].random);
							} while (Borg_abs(x) + Borg_abs(y) < 35);
						}
						else if (mem[0].brain.queen.turn < 1000)
						{
							mem[t].brain.worker.workturns = 100;
							mem[t].brain.worker.turnchance = 7;
							do
							{
								x = Random(45, ref mem[t].random);
								y = Random(45, ref mem[t].random);
							} while (Borg_abs(x) + Borg_abs(y) < 42);
						}
						else if (mem[0].brain.queen.turn < 1800)
						{
							mem[t].brain.worker.workturns = 70;
							mem[t].brain.worker.turnchance = 9;
							do
							{
								x = Random(45, ref mem[t].random);
								y = Random(45, ref mem[t].random);
							} while (Borg_abs(x) + Borg_abs(y) < 42);
						}
						else
						{
							mem[t].brain.worker.workturns = SERVICETIME2;
							mem[t].brain.worker.turnchance = 15;
							do
							{
								x = Random(60, ref mem[t].random);
								y = Random(60, ref mem[t].random);
							} while (Borg_abs(x) + Borg_abs(y) < 42);
						}
						mem[t].brain.worker.xdest = (short)(x * (Random(2, ref mem[t].random) != 0 ? -1 : 1));
						mem[t].brain.worker.ydest = (short)(y * (Random(2, ref mem[t].random) != 0 ? -1 : 1));
					}
				}
			}
			return 0;
		}

		private static int SLAVEFunc(SquareData[] felter, BorgPrivData mem)
		{
			int retval = 0, num, t;

			switch (mem.brain.worker.status)
			{
				case QIDLE:
					return 0;
				case QGETFOOD:
					if (mem.brain.worker.xdest == mem.brain.worker.xpos && mem.brain.worker.ydest == mem.brain.worker.ypos)
					{
						if (felter[0].NumFood != 0)
							mem.brain.worker.status = (short)QGOINGHOME;
						else
						{
							mem.klasse = (byte)SCOUT;
							mem.brain.worker.turnchance = 7;
							mem.brain.worker.workturns = SERVICETIME2 / 2;
							mem.brain.worker.status = (short)QSEEKING;
							return SCOUTFunc(felter, mem);
						}
						mem.brain.worker.xdest = mem.brain.worker.ydest = 0;
					}
					retval = Borg_gotodiag(mem, mem.brain.worker.xdest, mem.brain.worker.ydest);
					mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
					mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
					return retval + 8 * (mem.brain.worker.status == QGOINGHOME ? 1 : 0);
				case QGOINGHOME:
				case QNOFOODFOUND:
					if (mem.brain.worker.xpos == 0 && mem.brain.worker.ypos == 0 && felter[0].AnyBase)
					{
						return 16;
					}
					retval = Borg_goto(mem, mem.brain.worker.xdest, mem.brain.worker.ydest);
					mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
					mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
					return retval + 8 * (mem.brain.worker.status == QGOINGHOME ? 1 : 0);
				default:
					mem.brain.worker.status = (short)QNOFOODFOUND;
					retval = Borg_goto(mem, 0, 0);
					mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
					mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
					return retval;
			}
		}

		private static int SQUADFunc(SquareData[] felter, BorgPrivData mem)
		{
			int retval = (mem.brain.worker.xpos & 1) ^ (mem.brain.worker.ypos & 1) + 1;
			retval = mem.brain.worker.retning;
			mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
			mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
			if (mem.brain.worker.xpos == 0 && mem.brain.worker.ypos == 0)
			{
				mem.active = 424242;
				mem.klasse = (byte)SLAVE;
				mem.brain.worker.status = (short)QIDLE;
			}
			return retval;
		}

		private static int SCOUTFunc(SquareData[] felter, BorgPrivData mem)
		{
			int retval, t, c;

			if (mem.brain.worker.workturns == 0)
			{
				if (mem.brain.worker.status != QFOUNDFOOD)
					mem.brain.worker.status = (short)QGOINGHOME;
				mem.brain.worker.workturns = 1;
			}

			if (mem.brain.worker.status != QFOUNDFOOD && mem.brain.worker.status != QHAVEFOOD)
			{
				retval = 0;
				for (t = 1; t <= 4; t++)
					if (felter[t].NumFood > felter[t].NumAnts)
						retval = t;
				if (retval != 0)
				{
					mem.brain.worker.status = (short)QFOUNDFOOD;
					mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
					mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
					mem.brain.worker.foodx = mem.brain.worker.xpos;
					mem.brain.worker.foody = mem.brain.worker.ypos;
					mem.brain.worker.foodnumber = (short)(felter[retval].NumFood - 1 - felter[retval].NumAnts + 5);
					mem.brain.worker.xdest = mem.brain.worker.ydest = 0;
					return retval;
				}
			}

			if (mem.brain.worker.foodnumber < 2 && mem.brain.worker.status == QFOUNDFOOD)
			{
				mem.brain.worker.foodx = mem.brain.worker.foody = mem.brain.worker.foodnumber = 0;
				mem.brain.worker.status = (short)QHAVEFOOD;
			}

			if (mem.brain.worker.status == QGOINGHOME || mem.brain.worker.status == QFOUNDFOOD || mem.brain.worker.status == QHAVEFOOD)
			{
				if (mem.brain.worker.xpos != 0 || mem.brain.worker.ypos != 0)
				{
					retval = Borg_goto(mem, mem.brain.worker.xdest, mem.brain.worker.ydest);
					mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
					mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
					return retval + 8 * (mem.brain.worker.status == QFOUNDFOOD ? 1 : 0);
				}
				else if (mem.brain.worker.status == QFOUNDFOOD)
				{
					for (c = 1; c < felter[0].NumAnts; c++)
						if (mem.klasse == QUEEN)
						{
							B_insertfood(mem, mem);
							break;
						}
					mem.klasse = (byte)SLAVE;
					mem.brain.worker.status = (short)QIDLE;
					return 0;
				}
				mem.active = 424242;
				mem.klasse = (byte)SLAVE;
				mem.brain.worker.status = (short)QIDLE;
				return 0;
			}

			if (mem.brain.worker.status != QSEEKING)
			{
				mem.brain.worker.status = (short)QGOINGHOME;
				return 1;
			}

			if (mem.brain.worker.xdest != 0 || mem.brain.worker.ydest != 0)
			{
				if (mem.brain.worker.xdest != mem.brain.worker.xpos && mem.brain.worker.ydest != mem.brain.worker.ypos)
				{
					retval = Borg_goto(mem, mem.brain.worker.xdest, mem.brain.worker.ydest);
					mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
					mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
					return retval;
				}
				else
					mem.brain.worker.xdest = mem.brain.worker.ydest = 0;
			}

			mem.brain.worker.workturns--;
			if (mem.brain.worker.retning == 0)
				mem.brain.worker.retning = (short)(Random(4, ref mem.random) + 1);
			if (Random(mem.brain.worker.turnchance, ref mem.random) == 0)
				mem.brain.worker.retning = (short)(((mem.brain.worker.retning + Random(3, ref mem.random) - 2) % 4) + 1);

			retval = mem.brain.worker.retning;
			mem.brain.worker.xpos += (short)((retval == 1 ? 1 : 0) - (retval == 3 ? 1 : 0));
			mem.brain.worker.ypos += (short)((retval == 2 ? 1 : 0) - (retval == 4 ? 1 : 0));
			return retval;
		}

	}
}
