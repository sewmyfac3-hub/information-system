using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaObjectApp
{
    public class Deck
    {
        public int Count => cards.Count;
        private List<Card> cards = new List<Card>();
        public Deck()
        {
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    cards.Add(new Card(suit, rank, false));

                }
            }
        }
        public void Shuffle()
        {
            Random random = new Random();            
            for (int i = 0; i < cards.Count; i++)
            {
                int randomIndex = random.Next(cards.Count);
                Console.WriteLine($"Current: {cards[i]} Random: {randomIndex}");
                Card temp = cards[i];
                cards[i] = cards[randomIndex];
                cards[randomIndex] = temp;
            }
        }

        public Card Draw()
        {
            Card card = cards[cards.Count - 1];
            cards.RemoveAt(cards.Count -1);
                return card;
        }
        public bool IsEmpty()
        {
          return Count == 0;  
        }
        public void Add(Card card)
        {
            cards.Add(card);
        }
    }
}
