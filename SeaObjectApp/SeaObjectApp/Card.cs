using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace SeaObjectApp
{
    public enum Suit { Spades, Diamonds, Clubs, Hearts }
    public enum Rank { Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }

    public class Card
    {
        public Suit Suit { get; set; }
        public Rank Rank { get; set; }
        public bool IsFaceUp { get; set; }

        public Card(Suit suit, Rank rank, bool isFaceUp)
        {
            Suit = suit;
            Rank = rank;
            IsFaceUp = isFaceUp;
        }
        public void Flip()
        {
            IsFaceUp = !IsFaceUp;
        }
        public bool IsRed()
        {
            if (Suit == Suit.Diamonds || Suit == Suit.Hearts)
            {
                return true;

            }
            else
            {
                return false;
            }
        }
        public bool IsBlack()
        {
            if (Suit == Suit.Spades || Suit == Suit.Clubs)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CanPlaceOn(TablePile pile)
        {
            if (pile.IsEmpty())
            {
                return Rank == Rank.King;
            }
            else
            {
                Card topCard = pile.Top();

                return IsRed() != topCard.IsRed()
                    && (int)Rank == (int)topCard.Rank - 1;
            }
        }
    }
}
