using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.AbstractFactory
{
	public class USABoots : IBoots
	{
		private int size;

		public USABoots(int size)
		{
			this.size = size;
		}

		public void DisplayInfo()
		{
			Console.WriteLine($"USA boots, size: {size} [Made in USA]");
		}
	}
}
