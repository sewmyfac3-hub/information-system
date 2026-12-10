using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaObjectApp
{
    public class TablePile
    {
        public int Count => cards.Count;
        private List<Card> cards = new List<Card>();
        
        public void Add(Card card)
        {
            cards.Add(card);
        }
        
        public Card Top()
        {
            return cards[cards.Count-1];    
        }
        public void RemoveTop()
        {
            cards.RemoveAt(cards.Count - 1);
        }
        public bool IsEmpty()
        {
            return Count == 0;
        }
    }
}
