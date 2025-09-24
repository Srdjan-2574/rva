using System;
using System.Collections.Generic;
using System.Text;

namespace V3Patterni.AbstractFactory
{
	public interface IShoeFactory
	{
		IBoots ManufactureBoots(string sizeType);

		ISneakers ManufactureSneakers(string sizeType);
	}
}
