using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Ioul.IoulCode.UI;

  
  
public class IoulKeywords
{
    [CustomEnum("Overheat")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Overheat;
    [CustomEnum("Gamble")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Gamble;
}