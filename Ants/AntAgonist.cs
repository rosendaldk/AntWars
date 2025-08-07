using System.Collections.Generic;
using System.Linq;

namespace Myrekrig.Ants
{
	public class AntAgonist :IAnt
	{
		private const int NewBaseFood = 30; // Assuming this value, as it wasn't defined in the original code
		private const int MaxSquareAnts = 100; // Assuming this value, as it wasn't defined in the original code

		public AntAgonist(ushort xpos, ushort ypos, byte team)
		{
			XPos = xpos;
			YPos = ypos;
			Team = team;
			Age = 0;
			LastTurnMoved = 0;
		}

		public bool HasFood { get; set; }
		public ushort XPos { get; set; }
		public ushort YPos { get; set; }
		public byte Team { get; set; }
		public ushort Age { get; set; }
		public ushort LastTurnMoved { get; set; }
		public byte mem { get; set; }



		public static int Go(int m) => (m + 1) % 5;
		public static int GoFood(int m) => (m + 9) % 5;
		public static bool IsFoodInformer(int m) => (m & 192) == 192;
		public static int MakeFoodInformer(int fooddir, int dir, int numfood) => 192 | (fooddir << 5) | (dir << 3) | numfood;
		public static int FoodInformerDir(int m) => (m & 24) >> 3;
		public static int FoodInformerNumFood(int m) => m & 7;
		public static int FoodInformerFoodDir(int m) => (m & 32) >> 5;
		public static bool IsInformer(int m) => (m & 240) == 32;
		public static int MakeInformer(int basedir, int rightsearch, int leftsearch) => 32 | (basedir << 2) | (rightsearch << 1) | leftsearch;
		public static bool InformerHasSearchers(int m) => (m & 3) == 3;
		public static bool InformerHasRightSearcher(int m) => (m & 2) == 2;
		public static bool InformerHasLeftSearcher(int m) => (m & 1) == 1;
		public static int InformerDir(int m) => (m & 12) >> 2;
		public static int InformerRightSearchDir(int dir) => (dir + 1) % 4;
		public static int InformerLeftSearchDir(int dir) => dir;
		public static bool IsGatherer(int m) => (m & 240) == 48;
		public static int MakeGatherer(int basedir, int count) => 48 | (basedir << 2) | count;
		public static int GatherDir(int m) => (m & 12) >> 2;
		public static int GatherCount(int m) => m & 3;
		public static bool IsGuard(int m) => m < 4;
		public static int MakeGuard(int count) => count;
		public static bool IsSearcher(int m) => (m & 224) == 128;
		public static int MakeSearcher(int dir, int outside, int sent, int count) => 128 | (dir << 3) | (outside << 2) | (sent << 1) | count;
		public static int SearchDir(int m) => (m & 24) >> 3;
		public static bool SearchOutside(int m) => (m & 4) == 4;
		public static bool SearchSent(int m) => (m & 2) == 2;
		public static int SearchCount(int m) => m & 1;
		public static int SearchNextMove(int m) => (SearchCount(m) == 0) ? SearchDir(m) : Left(SearchDir(m));
		public static int SearchAhead(int m) => (SearchCount(m) == 0) ? Left(SearchDir(m)) : SearchDir(m);
		public static int MakeNewLeftSearcher(int infdir, int sent) => MakeSearcher(InformerLeftSearchDir(infdir), 0, sent, 0);
		public static int MakeNewRightSearcher(int infdir, int sent) => MakeSearcher(InformerRightSearchDir(infdir), 0, sent, 1);
		public static bool IsFoodReturner(int m) => (m & 192) == 64;
		public static int MakeFoodReturner(int dir, int count, int food) => 64 | (dir << 4) | (count << 3) | food;
		public static int FoodReturnerDir(int m) => (m & 48) >> 4;
		public static int FoodReturnerCount(int m) => (m & 8) >> 3;
		public static int FoodReturnerFood(int m) => m & 7;
		public static int FoodReturnerNextMove(int m) => (FoodReturnerCount(m) == 0) ? ReverseDir(Left(FoodReturnerDir(m))) : ReverseDir(FoodReturnerDir(m));
		public static bool IsBaseBuilder(int m) => (m & 224) == 160;
		public static int MakeBaseBuilder(int ready, int dir, int count) => 160 | (ready << 4) | (dir << 2) | count;
		public static int BaseBuilderReady(int m) => (m & 16) >> 4;
		public static int BaseBuilderDir(int m) => (m & 12) >> 2;
		public static int BaseBuilderCount(int m) => m & 3;
		public static bool TimeForBase(int m) => (m & 255) == 255;
		public static int Left(int dir) => (dir + 3) % 4;
		public static int Right(int dir) => (dir + 1) % 4;
		public static int ReverseDir(int dir) => (dir + 2) % 4;

		public static int GetInformer(SquareData[] felt, byte[] mem)
		{
			for (int j = 1; j < felt[0].NumAnts; j++)
			{
				if (IsInformer(mem[j]) || IsFoodInformer(mem[j]))
					return j;
			}
			return 0;
		}

		public static int GetNumberOfFoodReturners(SquareData[] felt, byte[] mem)
		{
			int number = 0;
			for (int j = 1; j < felt[0].NumAnts; j++)
				if (IsFoodReturner(mem[j]))
					++number;
			return number;
		}

		public static int GetHighestFoodInformer(SquareData[] felt, byte[] mem)
		{
			int number = 0;
			for (int j = 1; j < felt[0].NumAnts; j++)
				if (IsFoodInformer(mem[j]))
					number = j;
			return number;
		}

		public static int GetBuilderCount(SquareData[] felt, byte[] mem)
		{
			int builders = 0;
			for (int j = 0; j < felt[0].NumAnts; j++)
				if (IsBaseBuilder(mem[j]))
					++builders;
			return builders;
		}

		public static int GetRandomBuilder(SquareData[] felt, byte[] mem)
		{
			for (int j = 0; j < felt[0].NumAnts; j++)
			{
				if (IsBaseBuilder(mem[j]))
					return j;
			}
			return 0;
		}

		public static int GetRandomValue(SquareData[] felt, byte[] mem)
		{
			int random = 0;
			for (int j = 0; j < felt[0].NumAnts; j++)
				random += mem[j];
			for (int j = 0; j <= 4; j++)
				random += felt[j].NumAnts + felt[j].NumFood;
			return random;
		}

		public static int GetZeroAnts(SquareData[] felt, byte[] mem)
		{
			int number = 0;
			for (int j = 1; j < felt[0].NumAnts; j++)
				if (mem[j] == 0)
					++number;
			return number;
		}

		byte[] GetAllMemsInclOwn(List<IAnt> allMems)
		{
			var memArray = new List<byte>();
			memArray.Add(mem);
			memArray.AddRange(allMems.Cast<AntAgonist>().Select(a => a.mem).ToList());
			return memArray.ToArray();
		}

		public byte Think(SquareData[] felt, List<IAnt> allMems)
		{
			for (byte i = 1; i <= 4; i++)
			{
				if (felt[i].Team != Team)
				{
					mem = (byte)MakeGuard(0);
					return i;
				}
			}

			if (felt[0].AnyBase)
			{
				int dir = GatherDir(mem);
				int count = 0;
				if (mem == 0)
					return 0;
				if (TimeForBase(mem))
				{
					int zeroants = GetZeroAnts(felt, GetAllMemsInclOwn(allMems));
					if (zeroants < 4)
					{
						mem = 0;
					}
					else
					{
						int random = GetRandomValue(felt, GetAllMemsInclOwn(allMems)) % 4;
						for (int i = 1; i < felt[0].NumAnts; i++)
							if (GetAllMemsInclOwn(allMems)[i] == 0)
								GetAllMemsInclOwn(allMems)[i] = 160;
						if (random == 3 || random == 1)
							mem = (byte)MakeBaseBuilder(0, random, 1);
						else
							mem = (byte)MakeBaseBuilder(0, random, 0);
						return (byte)Go(random);
					}
				}
				if (dir == 3 || dir == 1)
					count = 3;
				else
					count = 0;
				mem = (byte)MakeGatherer(dir, count);
				return (byte)Go(dir);
			}

			if (IsGatherer(mem))
			{
				int myDir = GatherDir(mem);
				int myCount = GatherCount(mem);
				if (felt[0].NumFood > 0)
				{
					int newCount = (myCount + 3) % 4;
					int builders = GetBuilderCount(felt, GetAllMemsInclOwn(allMems));
					if (builders > 0)
					{
						int rndBuilder = GetRandomBuilder(felt, GetAllMemsInclOwn(allMems));
						if (rndBuilder > 0)
						{
							int ready = BaseBuilderReady(GetAllMemsInclOwn(allMems)[rndBuilder]);
							if (ready == 0)
							{
								if (builders < (NewBaseFood + 3) && felt[0].NumFood >= (NewBaseFood + 3) && (BaseBuilderCount(GetAllMemsInclOwn(allMems)[rndBuilder]) == 0))
								{
									mem = (byte)MakeBaseBuilder(0, BaseBuilderDir(GetAllMemsInclOwn(allMems)[rndBuilder]), BaseBuilderCount(GetAllMemsInclOwn(allMems)[rndBuilder]));
									return 0;
								}
								else
								{
									mem = (byte)MakeGatherer(myDir, ((myCount + 1) % 4));
									return (byte)Go(myDir);
								}
							}
							else
							{
								mem = (byte)MakeGatherer(myDir, ((myCount + 1) % 4));
								return (byte)Go(myDir);
							}
						}
						else
							return 0;
					}
					else
					{
						if (felt[ReverseDir(myDir) + 1].NumAnts < MaxSquareAnts)
						{
							mem = (byte)MakeGatherer(myDir, newCount);
							return (byte)GoFood(ReverseDir(myDir));
						}
						else
						{
							mem = (byte)MakeGatherer(myDir, ((myCount + 1) % 4));
							return (byte)Go(myDir);
						}
					}
				}
				else
				{
					int informer = GetInformer(felt, GetAllMemsInclOwn(allMems));
					if (myCount == 3)
					{
						if (informer > 0)
						{
							if (IsInformer(GetAllMemsInclOwn(allMems)[informer]))
							{
								int informerDir = InformerDir(GetAllMemsInclOwn(allMems)[informer]);
								if (InformerHasSearchers(GetAllMemsInclOwn(allMems)[informer]))
								{
									mem = (byte)MakeGatherer(myDir, 0);
									return (byte)Go(myDir);
								}
								else
								{
									if (InformerHasRightSearcher(GetAllMemsInclOwn(allMems)[informer]))
									{
										GetAllMemsInclOwn(allMems)[informer] = (byte)MakeInformer(informerDir, 1, 1);
										mem = (byte)MakeNewLeftSearcher(informerDir, 0);
										return (byte)Go(Left(informerDir));
									}
									else
									{
										GetAllMemsInclOwn(allMems)[informer] = (byte)MakeInformer(informerDir, 1, InformerHasLeftSearcher(GetAllMemsInclOwn(allMems)[informer]) ? 1 : 0);
										mem = (byte)MakeNewRightSearcher(informerDir, 0);
										return (byte)Go(Right(informerDir));
									}
								}
							}
							else
							{
								int numFood = FoodInformerNumFood(GetAllMemsInclOwn(allMems)[informer]);
								int foodDir = FoodInformerFoodDir(GetAllMemsInclOwn(allMems)[informer]);
								int infDir = FoodInformerDir(GetAllMemsInclOwn(allMems)[informer]);
								if (numFood > 0)
								{
									if (foodDir == 0)
									{
										GetAllMemsInclOwn(allMems)[informer] = (byte)MakeFoodInformer(foodDir, infDir, numFood - 1);
										mem = (byte)MakeNewRightSearcher(myDir, 1);
										return (byte)Go(Right(myDir));
									}
									else
									{
										GetAllMemsInclOwn(allMems)[informer] = (byte)MakeFoodInformer(foodDir, infDir, numFood - 1);
										mem = (byte)MakeNewLeftSearcher(myDir, 1);
										return (byte)Go(Left(myDir));
									}
								}
								else
								{
									int highest = GetHighestFoodInformer(felt, GetAllMemsInclOwn(allMems));
									if (informer < highest)
									{
										GetAllMemsInclOwn(allMems)[informer] = (byte)MakeGatherer(myDir, 3);
										return 0;
									}
									else
									{
										GetAllMemsInclOwn(allMems)[informer] = (byte)MakeInformer(myDir, 0, 0);
										return 0;
									}
								}
							}
						}
						else
						{
							mem = (byte)MakeInformer(myDir, 0, 0);
							return 0;
						}
					}
					else
					{
						if (informer > 0)
						{
							mem = (byte)MakeGatherer(myDir, 0);
							return (byte)Go(myDir);
						}
						else
						{
							int newCount = myCount + 1;
							if (felt[myDir + 1].NumAnts < MaxSquareAnts)
							{
								mem = (byte)MakeGatherer(myDir, newCount);
								return (byte)Go(myDir);
							}
							else
							{
								mem = (byte)MakeGatherer(myDir, ((myCount + 3) % 4));
								return (byte)Go(ReverseDir(myDir));
							}
						}
					}
				}
			}

			if (IsSearcher(mem))
			{
				int myDir = SearchDir(mem);
				int myCount = SearchCount(mem);
				bool mySent = SearchSent(mem);
				bool myOutside = SearchOutside(mem);
				int myMove = SearchNextMove(mem);
				int ahead = SearchAhead(mem);

				if (myOutside)
				{
					if (felt[0].NumFood > 0)
					{
						int foodCount = 0;
						if (mySent == false)
						{
							int foodExcess = felt[0].NumFood - felt[0].NumAnts;
							if (foodExcess < 1 && foodExcess > 0)
								foodCount = 1;
							else
								foodCount = foodExcess / 1;
							if (foodCount > 7)
								foodCount = 7;
							if (foodCount < 0)
								foodCount = 0;
						}
						mem = (byte)MakeFoodReturner(myDir, myCount, foodCount);
					}
					else
					{
						mem = (byte)MakeSearcher(myDir, 0, mySent ? 1 : 0, myCount);
					}
					return (byte)GoFood(ReverseDir(ahead));
				}

				if (felt[0].NumFood > 0)
				{
					int foodret = GetNumberOfFoodReturners(felt, GetAllMemsInclOwn(allMems));
					if (felt[0].NumFood <= foodret)
					{
						// Do nothing
					}
					else
					{
						int foodCount = 0;
						int foodReturnerMove;
						if (mySent == false)
						{
							int foodExcess = felt[0].NumFood - foodret - 1;
							if (foodExcess < 1 && foodExcess > 0)
								foodCount = 1;
							else
								foodCount = foodExcess / 1;
							if (foodCount > 7)
								foodCount = 7;
							if (foodCount < 0)
								foodCount = 0;
						}
						mem = (byte)MakeFoodReturner(myDir, myCount, foodCount);
						foodReturnerMove = FoodReturnerNextMove(mem);
						mem = (byte)MakeFoodReturner(myDir, ((myCount + 1) % 2), foodCount);
						return (byte)GoFood(foodReturnerMove);
					}
				}

				if (felt[ahead + 1].NumFood > 0)
				{
					mem = (byte)MakeSearcher(myDir, 1, mySent ? 1 : 0, myCount);
					return (byte)Go(ahead);
				}
				else
				{
					mem = (byte)MakeSearcher(myDir, 0, mySent ? 1 : 0, ((myCount + 1) % 2));
					return (byte)Go(myMove);
				}
			}

			if (IsFoodReturner(mem))
			{
				int myDir = FoodReturnerDir(mem);
				int myCount = FoodReturnerCount(mem);
				int myFood = FoodReturnerFood(mem);
				int informer = GetInformer(felt, GetAllMemsInclOwn(allMems));
				int myMove = FoodReturnerNextMove(mem);

				if (informer == 0)
				{
					mem = (byte)MakeFoodReturner(myDir, ((myCount + 1) % 2), myFood);
					return (byte)GoFood(myMove);
				}
				else
				{
					int baseDir = 0;
					if (IsInformer(GetAllMemsInclOwn(allMems)[informer]))
						baseDir = InformerDir(GetAllMemsInclOwn(allMems)[informer]);
					else
						baseDir = FoodInformerDir(GetAllMemsInclOwn(allMems)[informer]);

					if (myFood > 0)
					{
						int foodCount = myFood * 1;
						if (foodCount > 7)
							foodCount = 7;
						if (IsInformer(GetAllMemsInclOwn(allMems)[informer]))
						{
							GetAllMemsInclOwn(allMems)[informer] = (byte)MakeFoodInformer(myCount, baseDir, foodCount);
						}
						else
						{
							mem = (byte)MakeFoodInformer(myCount, baseDir, foodCount);
						}
					}
					mem = (byte)MakeGatherer(baseDir, (3 - 1));
					return (byte)GoFood(ReverseDir(baseDir));
				}
			}

			if (IsFoodInformer(mem)) return 0;
			if (IsInformer(mem)) return 0;

			if (IsGuard(mem))
			{
				if (mem == 3)
				{
					for (int i = 1; i < felt[0].NumAnts; i++)
					{
						mem = GetAllMemsInclOwn(allMems)[i];
						return 0;
					}
					for (int i = 1; i <= 4; i++)
					{
						if (felt[i].NumAnts > 0)
							return (byte)i;
					}
				}
				else
				{
					for (int i = 0; i <= 4; i++)
					{
						if (felt[i].NumAnts > 0)
							mem++;
					}
				}
				return 0;
			}

			if (IsBaseBuilder(mem))
			{
				int myDir = BaseBuilderDir(mem);
				int myReady = BaseBuilderReady(mem);
				int myCount = BaseBuilderCount(mem);

				if (myReady == 1)
				{
					if (myCount == 3)
					{
						int informer = GetInformer(felt, GetAllMemsInclOwn(allMems));
						if (informer > 0)
						{
							mem = (byte)MakeBaseBuilder(1, myDir, 0);
							return (byte)GoFood(myDir);
						}
						return 16;
					}
					else
					{
						mem = (byte)MakeBaseBuilder(1, myDir, (myCount + 1));
						return (byte)GoFood(myDir);
					}
				}
				else
				{
					if (myCount == 1)
					{
						mem = (byte)MakeBaseBuilder(0, myDir, 0);
						return (byte)Go(myDir);
					}
					if (felt[0].NumFood >= (NewBaseFood + 3))
					{
						int builders = GetBuilderCount(felt, GetAllMemsInclOwn(allMems));
						if (builders < NewBaseFood + 3)
							return 0;
						mem = (byte)MakeBaseBuilder(1, myDir, myCount);
						for (int i = 1; i < felt[0].NumAnts; i++)
							GetAllMemsInclOwn(allMems)[i] = (byte)MakeBaseBuilder(1, myDir, myCount);
						return 0;
					}
					else
					{
						return 0;
					}
				}
			}

			return 4;
		}
	}
}
