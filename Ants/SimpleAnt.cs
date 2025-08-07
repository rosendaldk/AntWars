using System;
using System.Collections.Generic;

namespace Myrekrig
{
	public class SimpleAnt : IAnt
	{
		public SimpleAnt(ushort xpos, ushort ypos, byte team)
		{
			XPos = xpos;
			YPos = ypos;
			Team = team;
			Age = 0;
			LastTurnMoved = 0;
			Memory = 1;
			rng = new Random();
			Direction = (byte)(Team + 1);
			AntPosX = 0;
			AntPosY = 0;
		}
		Random rng;

		public bool HasFood { get; set; }
		public ushort XPos { get; set; }
		public ushort YPos { get; set; }
		public byte Team { get; set; }
		public ushort Age { get; set; }
		public ushort LastTurnMoved { get; set; }
		public int Memory { get; set; }

		bool GoHome { get; set; }
		bool GoFood { get; set; }
		public byte Direction { get; set; }
		short AntPosX { get; set; }
		short AntPosY { get; set; }
		short FoodPosX { get; set; }
		short FoodPosY { get; set; }

		// Tilføj SquareData[] squareDatas i parent constructor. Parent sørger for at låse felter
		public byte Think(SquareData[] data, List<IAnt> ants)
		{
			if (data == null || data.Length != 5) return 0;

			if(AntPosX == 0 && AntPosY == 0 && FoodPosX != 0 && FoodPosY != 0) {
				GoHome = false;
				GoFood = true;
			}

			if (data[0].NumFood > 0)
			{
				FoodPosX = AntPosX;
				FoodPosY = AntPosY;
				GoHome = true;
			}

			if (GoHome && AntPosX == 0 && AntPosY == 0)
			{
				GoHome = false;
				GoFood = true;
			}

			if (GoFood)
			{
				if (AntPosX > FoodPosX)
					Direction = (byte)3;
				if (AntPosX < FoodPosX)
					Direction = (byte)1;
				if (AntPosY > FoodPosY)
					Direction = (byte)4;
				if (AntPosY < FoodPosY)
					Direction = (byte)2;
				if (AntPosX == FoodPosX && AntPosY == FoodPosY)
				{
					GoFood = false;
					Memory = 1;
				}
			}

			if (GoHome)
			{
				if (AntPosX > 0)
					Direction = (byte)3;
				if (AntPosX < 0)
					Direction = (byte)1;
				if (AntPosY > 0)
					Direction = (byte)4;
				if (AntPosY < 0)
					Direction = (byte)2;
			}

			if (data[0].NumAnts > 1)
			{
				Memory = 1;
				foreach (IAnt ant in ants)
				{
					var myAnt = (SimpleAnt)ant;
					myAnt.Memory = Memory;
				}
			}
			if (Memory > 0)
			{
				Memory--;
				if (Memory == 0)
				{
					Memory = 10;
					Direction = (byte)(rng.Next(4) + 1);
				}
			}
			switch (Direction)
			{
				case 1: { AntPosX++; break; } /* right */
				case 2: { AntPosY++; break; } /* down */
				case 3: { AntPosX--; break; } /* left */
				case 4: { AntPosY--; break; } /* up */
			}
			return Direction;
		}
	}
}
