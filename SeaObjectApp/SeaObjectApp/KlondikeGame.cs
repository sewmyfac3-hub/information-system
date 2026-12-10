using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SeaObjectApp
{
    public class KlondikeGame
    {
        private Deck deck;
        private List<TablePile> table;
        private List<FoundPile> found;
        private WastePile waste;

        public KlondikeGame()
        {
            deck = new Deck();
            table = new List<TablePile>();
            found = new List<FoundPile>();
            waste = new WastePile();
            
            for (int i = 0; i < 7; i++)
            {
                table.Add(new TablePile());
            }
            for (int i = 0; i < 4; i++)
            {
                found.Add(new FoundPile());
            }
        }
        public void Deal()
        {
            deck.Shuffle();
            for (int i = 0; i < 7; i++)
            {
                for (int x = 0; x < i+1; x++)
                {
                    table[i].Add(deck.Draw());
                }
                table[i].Top().Flip();
            }
            if (deck.Count == 24)
            {
                Console.WriteLine($"В колоде {deck.Count} карт");

            }
        }
        public void DrawFromDeck()
        {
            waste.Add(deck.Draw());

        }
        public void MoveWasteToTable(int pileIndex)
        {
            Card card = waste.Top();
            waste.RemoveTop();
            table[pileIndex].Add(card);
             
        }
        public void MoveTableToTable(int fromIndex, int toIndex)
        {
            Card card = table[fromIndex].Top();
            table[fromIndex].RemoveTop();
            table[toIndex].Add(card);
        }
        public void MoveTableToFound(int pileIndex, int foundIndex)
        {
            Card card = table[pileIndex].Top();
            table[pileIndex].RemoveTop();
            found[foundIndex].Add(card);
        }
        public void MoveWasteToFound(int fromIndex)
        {
            Card card = waste.Top();
            waste.RemoveTop();
            found[fromIndex].Add(card);

        }
        public void RecycleWaste()
        {
            while (!waste.IsEmpty())
            {
                Card card = waste.Top();
                waste.RemoveTop();
                card.Flip();
                deck.Add(card);
            }
        }
        public bool IsWon()
        {
            foreach (FoundPile pile in found)
            {
                if (pile.Count != 13)
                    return false;
            }

            return true;
        }

    }

}
