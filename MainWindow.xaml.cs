using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using Myrekrig.Ants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;

namespace Myrekrig
{
	public sealed partial class MainWindow : Window
	{
		const int WIDTH = 60;
		const int HEIGHT = 60;
		const int NUMANTS = 25;
		int CURRENTTURN = 0;

		WriteableBitmap bitmap;
		DispatcherTimer _timer;
		List<IAnt> allTheAnts;
		SquareData[] squareDatas;
		List<FoodData> foodLocations = new List<FoodData>();
		List<BaseData> baseLocations = new List<BaseData>();
		Random rng = new Random(1234);

		uint BASECOLOR = 0xFFFFFFFFu; // white
		uint FOODCOLOR = 0xFF00EE00u; // green

		public MainWindow()
		{
			this.InitializeComponent();

			squareDatas = new SquareData[WIDTH*HEIGHT];
			for (int i = 0 ; i < squareDatas.Length; i++)
			{
				squareDatas[i] = new SquareData(0, false, 0, 0);
			}
			baseLocations = CreateBases();
			allTheAnts = CreateAnts();
			InitFood();

			bitmap = new WriteableBitmap(WIDTH, HEIGHT);
			PixelSurface.Source = bitmap;

			DrawPixels();

			_timer = new DispatcherTimer();
			_timer.Interval = TimeSpan.FromMilliseconds(1);
			_timer.Tick += (s, e) => DrawPixels(); // Call DrawPixels every tick
			_timer.Start();
		}

		void InitFood()
		{
			for (int i = 0; i < 5; i++)
			{
				DropFoodSafely(WIDTH, HEIGHT, 50);
			}
		}

		List<BaseData> CreateBases()
		{
			var locations = new List<BaseData>();
			int manhattanDistance = 0;
			var first = new BaseData(1, 1, 1);
			var second = new BaseData(1, 1, 1);
			while (manhattanDistance < 40)
			{
				first = new BaseData(3, (ushort)rng.Next(WIDTH), (ushort)rng.Next(HEIGHT));
				second = new BaseData(1, (ushort)rng.Next(WIDTH), (ushort)rng.Next(HEIGHT));
				manhattanDistance = Math.Abs(first.XPos - second.XPos) + Math.Abs(first.YPos - second.YPos);
			}
			locations.Add(first);
			locations.Add(second);
			GetData(first.XPos, first.YPos).AnyBase = true;
			GetData(first.XPos, first.YPos).Team = first.Team;
			GetData(second.XPos, second.YPos).AnyBase = true;
			GetData(second.XPos, second.YPos).Team = first.Team;
			return locations;
		}

		List<IAnt> CreateAnts()
		{
			var ants = new List<IAnt>();

			foreach (var mybase in baseLocations)
			{
				for (int i = 0; i < NUMANTS; i++)
				{
					var ant = AntFactory.GetAnt(mybase.XPos, mybase.YPos, mybase.Team);
					ants.Add(ant);
				}
				squareDatas[mybase.YPos * WIDTH + mybase.XPos].NumAnts = NUMANTS;
				squareDatas[mybase.YPos * WIDTH + mybase.XPos].Team = mybase.Team;
			}

			return ants;
		}

		void DropFoodSafely(ushort width, ushort height, short numFood)
		{
			while (true)
			{
				var x = (ushort)rng.Next(WIDTH);
				var y = (ushort)rng.Next(HEIGHT);
				if (EmptySquare(x,y))
				{
					CreateFood(x, y, 50);
					return;
				}
			}
		}

		private bool EmptySquare(ushort x, ushort y)
		{
			if (allTheAnts.Any(a => a.XPos == x && a.YPos == y)) { return false; }
			if (foodLocations.Any(a => a.XPos == x && a.YPos == y)) { return false; }
			if (baseLocations.Any(a => a.XPos == x && a.YPos == y)) { return false; }

			return true;
		}

		void CreateFood(ushort xpos, ushort ypos, short numFood)
		{
			squareDatas[ypos * WIDTH + xpos].NumFood = numFood;
			var location = foodLocations.Where(f => f.XPos == xpos && f.YPos == ypos).SingleOrDefault();
			if (location != null)
			{
				location.NumFood = numFood;
			}
			else
			{
				foodLocations.Add(new FoodData(numFood, xpos, ypos));
			}
		}

		private void UpdateFood(ushort xpos, ushort ypos, short numFood)
		{
			squareDatas[ypos * WIDTH + xpos].NumFood += numFood;
			var myBase = baseLocations.Where(b => b.XPos == xpos && b.YPos == ypos).SingleOrDefault();
			if (myBase != null && numFood > 0)
			{
				squareDatas[ypos * WIDTH + xpos].NumAnts++;
				squareDatas[ypos * WIDTH + xpos].NumFood--;
				allTheAnts.Add(AntFactory.GetAnt(xpos, ypos, squareDatas[ypos * WIDTH + xpos].Team));
			}
			var location = foodLocations.Where(f => f.XPos == xpos && f.YPos == ypos).SingleOrDefault();
			if (location != null)
			{
				location.NumFood += numFood;
				if (location.NumFood == 0)
				{
					foodLocations.Remove(location);
				}
			}
			else
			{
				if (myBase == null && numFood > 0)
				{
					foodLocations.Add(new FoodData(numFood, xpos, ypos));
				}
			}
		}

		void DrawPixels()
		{
			MoveAnts();

			using (var buffer = bitmap.PixelBuffer.AsStream())
			{
				byte[] pixels = new byte[WIDTH * HEIGHT * 4]; // BGRA format

				foreach (var foodLocation in foodLocations)
				{
					unsafe
					{
						fixed (byte* ptr = &pixels[0])
						{
							uint* pixels32 = (uint*)ptr;
							int index = foodLocation.YPos * WIDTH + foodLocation.XPos;

							pixels32[index] = FOODCOLOR;
						}
					}
				}

				foreach (var ant in allTheAnts)
				{
					int i = (ant.YPos * WIDTH + ant.XPos) * 4;

					unsafe
					{
						fixed (byte* ptr = &pixels[0])
						{
							uint* pixels32 = (uint*)ptr;
							int index = ant.YPos * WIDTH + ant.XPos;

							var color = AntFactory.GetAntColor(ant.Team).Item1;
							if (ant.HasFood)
							{
								color = AntFactory.GetAntColor(ant.Team).Item2;
							}

							pixels32[index] = color;
						}
					}
				}

				foreach (var baseLocation in baseLocations)
				{
					unsafe
					{
						fixed (byte* ptr = &pixels[0])
						{
							uint* pixels32 = (uint*)ptr;
							int index = baseLocation.YPos * WIDTH + baseLocation.XPos;

							pixels32[index] = BASECOLOR;
						}
					}
				}

				//TODO: Write direct to buffer
				buffer.Write(pixels, 0, pixels.Length);
			}

			bitmap.Invalidate();
		}

//wb.Lock();
//unsafe
//{
//    IntPtr pBackBuffer = wb.BackBuffer;
//    int stride = wb.BackBufferStride;

//    byte* p = (byte*)pBackBuffer + y * stride + x * 4; // Assuming PixelFormats.Bgra32
//    p[0] = b;
//    p[1] = g;
//    p[2] = r;
//    p[3] = a;
//}
//wb.AddDirtyRect(new Int32Rect(x, y, 1, 1));
//wb.Unlock();




		SquareData GetData(int x, int y)
		{
			// Wrap X and Y within bounds using modulo
			if (x < 0) x += WIDTH;
			if (x >= WIDTH) x -= WIDTH;

			if (y < 0) y += HEIGHT;
			if (y >= HEIGHT) y -= HEIGHT;

			return squareDatas[y * WIDTH + x];
		}

		private void MoveAnts()
		{
			CURRENTTURN++;
			if (CURRENTTURN % 200 == 0)
			{
				CreateFood((ushort)rng.Next(WIDTH), (ushort)rng.Next(HEIGHT), 50);
			}


			var shuffledAnts = allTheAnts.OrderBy(_ => rng.Next()).ToList();
			foreach (var ant in shuffledAnts)
			{
				var origX = ant.XPos;
				var origY = ant.YPos;
				if (ant.XPos == 0 || ant.YPos == 0)
					origY = ant.YPos;

				var spot = GetData(ant.XPos, ant.YPos);
				var right = GetData(ant.XPos + 1, ant.YPos);
				var down = GetData(ant.XPos, ant.YPos + 1);
				var left = GetData(ant.XPos - 1, ant.YPos);
				var up = GetData(ant.XPos, ant.YPos - 1);

				var squares = new SquareData[]
				{
					spot, right, down, left, up
				};

				var antsOnSquare = allTheAnts.Where(a => a.XPos == origX && a.YPos == origY && a != ant).ToList();
				var result = ant.Think(squares, antsOnSquare);

				switch (result)
				{
					case 1: { ant.XPos = (ushort)(ant.XPos == WIDTH - 1 ? 0 : ant.XPos + 1); break; } /* right */
					case 2: { ant.YPos = (ushort)(ant.YPos == HEIGHT - 1 ? 0 : ant.YPos + 1); break; } /* down */
					case 3: { ant.XPos = (ushort)(ant.XPos == 0 ? WIDTH - 1 : ant.XPos - 1); break; } /* left */
					case 4: { ant.YPos = (ushort)(ant.YPos == 0 ? HEIGHT - 1 : ant.YPos - 1); break; } /* up */
				}
				squareDatas[origY * WIDTH + origX].NumAnts--;
				if (squareDatas[origY * WIDTH + origX].NumAnts == 0)
					squareDatas[origY * WIDTH + origX].Team = 0;
				var currentSquare = GetData(ant.XPos, ant.YPos);
				// Check fighting
				if (currentSquare.Team != 0 && currentSquare.Team != ant.Team)
				{
					allTheAnts.RemoveAll(a => a.XPos == ant.XPos && a.YPos == ant.YPos);
					currentSquare.NumAnts = 0;
				}
				currentSquare.NumAnts++;
				currentSquare.Team = ant.Team;

				if (currentSquare.NumFood > 0)
				{
					ant.HasFood = true;
					currentSquare.NumFood--;
				}

				if (ant.HasFood && currentSquare.AnyBase)
				{
					currentSquare.NumAnts++;
					ant.HasFood = false;
					allTheAnts.Add(AntFactory.GetAnt(ant.XPos, ant.YPos, currentSquare.Team));
				}
			}
		}
	}
}
