using System;

namespace Myrekrig.Ants
{
	public class ChatGPT1AntBrain
	{
		public int X;
		public int Y;
		public int HomeX;
		public int HomeY;

		public int? FoodTargetX;
		public int? FoodTargetY;

		public bool HasFood;
	}


	internal class ChatGPT1
	{
		public static int SeekAndReturn(SquareData[] fields, ChatGPT1AntBrain mem)
		{
			// Pick up food if on it
			if (!mem.HasFood && fields[0].NumFood > 0)
			{
				mem.HasFood = true;
				mem.FoodTargetX = null;
				mem.FoodTargetY = null;
			}

			// Drop food at base
			if (mem.HasFood && fields[0].AnyBase)
			{
				mem.HasFood = false;
			}

			// If we have food → go home
			if (mem.HasFood)
			{
				return MoveToward(mem.X, mem.Y, mem.HomeX, mem.HomeY);
			}

			// If we have a known food target → go there
			if (mem.FoodTargetX.HasValue && mem.FoodTargetY.HasValue)
			{
				return MoveToward(mem.X, mem.Y, mem.FoodTargetX.Value, mem.FoodTargetY.Value);
			}

			// Scan surroundings for food
			for (int i = 1; i <= 4; i++)
			{
				if (fields[i].NumFood > 0)
				{
					// Remember food location
					int tx = mem.X, ty = mem.Y;
					switch (i)
					{
						case 1: tx += 1; break;
						case 2: ty -= 1; break;
						case 3: tx -= 1; break;
						case 4: ty += 1; break;
					}

					mem.FoodTargetX = tx;
					mem.FoodTargetY = ty;
					return i; // move directly toward it
				}
			}

			// Otherwise, explore randomly
			return 1 + (mem.X + mem.Y) % 4;
		}

		private static int MoveToward(int fromX, int fromY, int toX, int toY)
		{
			if (Math.Abs(fromX - toX) > Math.Abs(fromY - toY))
			{
				return fromX > toX ? 3 : 1; // Left or Right
			}
			else
			{
				return fromY > toY ? 2 : 4; // Up or Down
			}
		}
	}
}
