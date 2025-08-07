using System;

namespace Myrekrig.Ants
{
	class AntFactory
	{
		#region colors
		// Team 1: Blue
		static uint TEAMCOLOR1 = 0xDD0000AAu; // dark blue
		static uint TEAMFOODCOLOR1 = 0xFF0000FFu; // bright blue

		// Team 2: Red
		static uint TEAMCOLOR2 = 0xDD880000u; // dark red
		static uint TEAMFOODCOLOR2 = 0xFFFF0000u; // bright red

		// Team 3: Teal
		static uint TEAMCOLOR3 = 0xDD006666u; // dark teal
		static uint TEAMFOODCOLOR3 = 0xFF00CCCCu; // bright teal

		// Team 4: Purple
		static uint TEAMCOLOR4 = 0xDD880088u; // dark purple
		static uint TEAMFOODCOLOR4 = 0xFFFF00FFu; // bright magenta

		// Team 5: Orange
		static uint TEAMCOLOR5 = 0xDDAA4400u; // dark orange
		static uint TEAMFOODCOLOR5 = 0xFFFF9900u; // bright orange

		// Team 6: Olive
		static uint TEAMCOLOR6 = 0xDD666600u; // dark olive
		static uint TEAMFOODCOLOR6 = 0xFFCCCC00u; // bright yellow-green

		// Team 7: Cyan
		static uint TEAMCOLOR7 = 0xDD008888u; // dark cyan
		static uint TEAMFOODCOLOR7 = 0xFF00FFFFu; // bright cyan

		// Team 8: Gray
		static uint TEAMCOLOR8 = 0xFF444444u; // dark gray
		static uint TEAMFOODCOLOR8 = 0xFFAAAAAAu; // light gray

		// Team 9: Pink
		static uint TEAMCOLOR9 = 0xFF880088u; // dark pink
		static uint TEAMFOODCOLOR9 = 0xFFFF88FFu; // bright pink

		#endregion

		public static (uint, uint) GetAntColor(byte team)
		{
			switch (team)
			{
				case 1:
					return (TEAMCOLOR1, TEAMFOODCOLOR1);
				case 2:
					return (TEAMCOLOR2, TEAMFOODCOLOR2);
				case 3:
					return (TEAMCOLOR3, TEAMFOODCOLOR3);
				case 4:
					return (TEAMCOLOR4, TEAMFOODCOLOR4);
				case 5:
					return (TEAMCOLOR5, TEAMFOODCOLOR5);
				case 6:
					return (TEAMCOLOR6, TEAMFOODCOLOR6);
				case 7:
					return (TEAMCOLOR7, TEAMFOODCOLOR7);
				case 8:
					return (TEAMCOLOR8, TEAMFOODCOLOR8);
				case 9:
					return (TEAMCOLOR9, TEAMFOODCOLOR9);
			}
			return (TEAMCOLOR1, TEAMFOODCOLOR1);
		}

		public static IAnt GetAnt(ushort xpos, ushort ypos, byte team)
		{
			if (team == 1)
				return new SimpleAnt(xpos, ypos, team);
			else if (team == 2)
				return new A5Ant(xpos, ypos, team);
			else if (team == 3)
				return new AntAgonist(xpos, ypos, team);
			else if (team == 4)
				return new BorgAnt(xpos, ypos, team);
			else
				throw new NotImplementedException();
		}
	}
}
