using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.AbstractFactory
{
	public class USAFactory : IShoeFactory
	{
        public IBoots ManufactureBoots(string sizeType)
        {
            int size = sizeType.Equals("child") ? 9 : 12;
            return new USABoots(size);
        }

        public ISneakers ManufactureSneakers(string sizeType)
        {
            int size = sizeType.Equals("child") ? 10 : 13;
            return new USASneakers(size);
        }
    }
}
