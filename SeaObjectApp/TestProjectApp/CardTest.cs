using System.ComponentModel.DataAnnotations;
using System.Net.Security;
using Xunit;

namespace TestProjectApp
{
    public class CardTest
    {
        [Fact]
        public void Card_Created_HasCorrectValues()
        {
            var card = new Card(Suit.Hearts, Rank.Ace);

            Assert.Equal(Suit.Hearts, card.Suit);
            Assert.Equal(Rank.Ace, card.Rank);
        }

        [Fact]
        public void Flip_ChangesVisibility()
        {
            var card = new Card(Suit.Hearts, Rank.Ace);

            card.Flip();

            Assert.False(card.IsFaceUp);
        }
    }
}