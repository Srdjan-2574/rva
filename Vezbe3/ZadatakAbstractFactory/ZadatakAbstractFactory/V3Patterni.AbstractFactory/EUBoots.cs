using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.AbstractFactory
{
	public class EUBoots : IBoots
	{
		private int size;

		public EUBoots(int size)
		{
			this.size = size;
		}

        public void DisplayInfo()
        {
			Console.WriteLine($"EU boots, size: {size} [Made in EU]");
        }
    }
}
