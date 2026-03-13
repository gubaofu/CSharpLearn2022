using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn
{
    /* 纸牌 类
     */


    // 纸牌花色
    enum CardSuit
    {
        Club, // 梅花，club 棍子 三叶草，象征幸福
        Diamond, // 方片，diamond 宝石，象征财富
        Heart, // 红桃，heart 心，象征爱情和智慧
        Spade // 黑桃，spade 铲子，象征死亡和和平
    }

    // 纸牌序号
    enum CardRank
    {
        Ace = 1, // A 至尊Ace
        Deuce, // 2点
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack, // J 宫内仆人杰克（Jack）
        Queen, // Q 王后
        King
    }
    
    class Card:ICloneable
    {
        public readonly CardSuit Suit;
        public readonly CardRank Rank;

        /// <summary>
        /// 使用主牌。主牌的高于其他花色的牌
        /// </summary>
        public static bool useTrumps = false;
        public static CardSuit Trump = CardSuit.Heart;

        /// <summary>
        /// A是否是大牌。true A大于K，false A小于2。
        /// </summary>
        public static bool isAceHigh = true;

        public Card(CardSuit suit, CardRank rank)
        {
            this.Suit = suit;
            this.Rank = rank;
        }

        public override string ToString()
        {
            return "The " + Rank + " of " + Suit + "s";
        }

        public object Clone()
        {
            return MemberwiseClone();
        }

        // 重载运算符，比较相等。==和!=要成对重载，Equal和GetHashCode要重写。
        public static bool operator ==(Card card1, Card card2)
        {
            return (card1.Suit == card2.Suit) && (card1.Rank == card2.Rank);
        }

        // != 和 == 运算符重载要成对出现
        public static bool operator !=(Card card1, Card card2)
        {
            return !(card1 == card2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Card)
            {
                return this == (Card)obj;
            }
            else
            {
                throw new ArgumentException("Cannot compare Card objects with objects of type"+obj.GetType().ToString());
            }
        }

        public override int GetHashCode()
        {
            return (int)Suit * 13 + (int)Rank;
        }
    }

    // 纸牌的集合
    class Cards : CollectionBase, ICloneable
    {
        public Cards()
        {

        }

        public Card this[int index]
        {
            get => (Card)List[index];
            set => List[index] = value;
        }

        public void Add(Card newCard)
        {
            List.Add(newCard);
        }

        public void Remove(Card newCard)
        {
            List.Remove(newCard);
        }

        public void CopyTo(Cards targetCards)
        {
            for (int i = 0; i < this.Count; i++)
            {// 浅拷贝，拷贝每一项元素的引用
                targetCards[i] = this[i];
            }
        }

        public bool Contains(Card card)
        {
            return InnerList.Contains(card);
        }
        
        public object Clone()
        {
            Cards newCards = new Cards();
            foreach (Card item in List)
            {
                newCards.Add(item.Clone() as Card);
            }
            return newCards;
        }
    }

    // 卡组，一套纸牌
    class CardDeck
    {
        private Card[] cards;
        public CardDeck()
        {
            cards = new Card[52];
            for (int iSuit = 0; iSuit < 4; iSuit++)
            {
                for (int iRank = 0; iRank < 13; iRank++)
                {
                    cards[iSuit * 13 + iRank] = new Card((CardSuit)iSuit, (CardRank)(iRank+1));
                }
            }
        }

        // 抽取一张纸牌
        public Card GetCard(int cardNum)
        {
            if (cardNum >= 0 && cardNum <=51)
            {
                return cards[cardNum];
            }
            else
            {
                throw (new System.ArgumentOutOfRangeException("cardNum", cardNum, 
                    "Value must be between 0 and 51."));
            }
        }

        // 洗牌
        public void Shuffle()
        {
            Card[] newCards = new Card[52];
            bool[] assigned = new bool[52]; // 标记纸牌是否已取出
            Random randomTool = new Random(System.DateTime.Now.Millisecond);
            int cardNum = 0;
            
            for (int i = 0; i < 52; i++)
            {
                cardNum = randomTool.Next(52 - i); // 剩余纸牌中取第几个
                if (assigned[cardNum])
                {// 如果已取出，则顺序向后选取
                    for (int iCard = cardNum+1; iCard < 52; iCard++)
                    {
                        if (!assigned[iCard])
                        {
                            cardNum = iCard;
                            break;
                        }
                    }
                }
                newCards[i] = cards[cardNum];
            }

            newCards.CopyTo(cards, 0);
        }
    }
    class CardDeck_Cards: ICloneable
    {
        private Cards cards;
        public CardDeck_Cards()
        {
            cards = new Cards();
            for (int iSuit = 0; iSuit < 4; iSuit++)
            {
                for (int iRank = 0; iRank < 13; iRank++)
                {
                    cards.Add(new Card((CardSuit)iSuit, (CardRank)(iRank + 1)));
                }
            }
        }

        public CardDeck_Cards(bool isAceHigh,  bool useTrumps, CardSuit trump):this()
        {
            Card.isAceHigh = isAceHigh;
            Card.useTrumps = useTrumps;
            Card.Trump = trump;
        }

        public CardDeck_Cards(Cards newCards)
        {
            cards = newCards;
        }

        // 抽取一张纸牌
        public Card GetCard(int cardNum)
        {
            if (cardNum >= 0 && cardNum <= 51)
            {
                return cards[cardNum];
            }
            else
            {
                throw (new System.ArgumentOutOfRangeException("cardNum", cardNum,
                    "Value must be between 0 and 51."));
            }
        }

        // 洗牌
        public void Shuffle()
        {
            Cards newCards = new Cards();
            bool[] assigned = new bool[52]; // 标记纸牌是否已取出
            Random randomTool = new Random(System.DateTime.Now.Millisecond);
            int cardNum = 0;

            for (int i = 0; i < 52; i++)
            {
                cardNum = randomTool.Next(52 - i); // 剩余纸牌中取第几个
                if (assigned[cardNum])
                {// 如果已取出，则顺序向后选取
                    for (int iCard = cardNum + 1; iCard < 52; iCard++)
                    {
                        if (!assigned[iCard])
                        {
                            cardNum = iCard;
                            break;
                        }
                    }
                }
                newCards.Add(cards[cardNum]);
            }

            newCards.CopyTo(cards);
        }

        public object Clone()
        {
            CardDeck_Cards newDeck = new CardDeck_Cards(cards.Clone() as Cards);
            return newDeck;
        }
    }
}
