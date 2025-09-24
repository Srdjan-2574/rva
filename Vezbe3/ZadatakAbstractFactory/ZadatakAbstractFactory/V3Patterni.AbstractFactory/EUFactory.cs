using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.AbstractFactory
{
    public class EUFactory : IShoeFactory
    {
        public IBoots ManufactureBoots(string sizeType)
        {
            int size = sizeType.Equals("child") ? 30 : 42;
            return new EUBoots(size);
        }

        public ISneakers ManufactureSneakers(string sizeType)
        {
            int size = sizeType.Equals("child") ? 32 : 44;
            return new EUSneakers(size);
        }
    }
}
