using System.Collections.Generic;

namespace Myrekrig
{
	public interface IAnt
	{
		/// <summary>
		/// Decides the next move direction based on square data.
		/// </summary>
		/// <param name="data"></param>
		/// <returns>
		///		1 Go right.
		///		2 Go down
		///		3 Go left
		///		4 Go up
		/// </returns>
		byte Think(SquareData[] data, List<IAnt> ants);

		bool HasFood { get; set; }
		ushort XPos { get; set; }
		ushort YPos { get; set; }
		byte Team { get; set; }
		ushort Age { get; set; }
		ushort LastTurnMoved { get; set; }
	}

	public class SquareData
	{
		public byte NumAnts { get; set; }
		public bool AnyBase { get; set; }
		public byte Team { get; set; }
		public short NumFood { get; set; }

		public SquareData(byte numAnts, bool anyBase, byte team, short numFood)
		{
			NumAnts = numAnts;
			AnyBase = anyBase;
			Team = team;
			NumFood = numFood;
		}
	}

	public class FoodData
	{
		public short NumFood { get; set; }
		public ushort XPos { get; set; }
		public ushort YPos { get; set; }

		public FoodData(short numFood, ushort xpos, ushort ypos)
		{
			NumFood = numFood;
			XPos = xpos;
			YPos = ypos;
		}
	}

	public class BaseData
	{
		public ushort XPos { get; set; }
		public ushort YPos { get; set; }
		public byte Team { get; set; }

		public BaseData(byte team, ushort xpos, ushort ypos)
		{
			XPos = xpos;
			YPos = ypos;
			Team = team;
		}
	}
}