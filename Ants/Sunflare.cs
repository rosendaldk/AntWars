using System;
using System.Collections.Generic;

namespace Myrekrig.Ants
{
	internal class Sunflare : IAnt
	{
		public Sunflare(ushort xpos, ushort ypos, byte team)
		{
			XPos = xpos;
			YPos = ypos;
			Team = team;
			Age = 0;
			LastTurnMoved = 0;
			Memory = 1;
			rng = new Random();
		}
		Random rng;

		public bool HasFood { get; set; }
		public ushort XPos { get; set; }
		public ushort YPos { get; set; }
		public byte Team { get; set; }
		public ushort Age { get; set; }
		public ushort LastTurnMoved { get; set; }
		public int Memory { get; set; }

		public byte Think(SquareData[] data, List<IAnt> ants)
		{
			throw new NotImplementedException();
		}
	}
}
