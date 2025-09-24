using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V3Patterni.Flyweight;

namespace ZadatakFlyweight
{
    class Program
    {
        static void Main(string[] args)
        {
            CharacterFactory factory = new CharacterFactory();

            string text = "hello world";

            int[] fontSize = new int[] { 10, 12, 16, 18, 22 };

            for(int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                int pointSize = fontSize[i % fontSize.Length];

                ICharacter character = factory.GetCharacter(c);
                character.Display(pointSize);
            }

            Console.ReadKey();
        }
    }
}
