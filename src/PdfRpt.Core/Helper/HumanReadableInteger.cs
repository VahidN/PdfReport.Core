namespace PdfRpt.Core.Helper;

/// <summary>
///     Convert a number into words
/// </summary>
public static class HumanReadableInteger
{
    private static readonly Dictionary<Language, string> _and = new()
    {
        {
            Language.English, " "
        },
        {
            Language.Persian, " و "
        }
    };

    private static readonly List<NumberWord> _numberWords = new()
    {
        new NumberWord
        {
            Group = DigitGroup.Ones,
            Language = Language.English,
            Names = new List<string>
            {
                string.Empty,
                "One",
                "Two",
                "Three",
                "Four",
                "Five",
                "Six",
                "Seven",
                "Eight",
                "Nine"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Ones,
            Language = Language.Persian,
            Names = new List<string>
            {
                string.Empty,
                "يك",
                "دو",
                "سه",
                "چهار",
                "پنج",
                "شش",
                "هفت",
                "هشت",
                "نه"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Teens,
            Language = Language.English,
            Names = new List<string>
            {
                "Ten",
                "Eleven",
                "Twelve",
                "Thirteen",
                "Fourteen",
                "Fifteen",
                "Sixteen",
                "Seventeen",
                "Eighteen",
                "Nineteen"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Teens,
            Language = Language.Persian,
            Names = new List<string>
            {
                "ده",
                "يازده",
                "دوازده",
                "سيزده",
                "چهارده",
                "پانزده",
                "شانزده",
                "هفده",
                "هجده",
                "نوزده"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Tens,
            Language = Language.English,
            Names = new List<string>
            {
                "Twenty",
                "Thirty",
                "Forty",
                "Fifty",
                "Sixty",
                "Seventy",
                "Eighty",
                "Ninety"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Tens,
            Language = Language.Persian,
            Names = new List<string>
            {
                "بيست",
                "سي",
                "چهل",
                "پنجاه",
                "شصت",
                "هفتاد",
                "هشتاد",
                "نود"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Hundreds,
            Language = Language.English,
            Names = new List<string>
            {
                string.Empty,
                "One Hundred",
                "Two Hundred",
                "Three Hundred",
                "Four Hundred",
                "Five Hundred",
                "Six Hundred",
                "Seven Hundred",
                "Eight Hundred",
                "Nine Hundred"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Hundreds,
            Language = Language.Persian,
            Names = new List<string>
            {
                string.Empty,
                "يكصد",
                "دويست",
                "سيصد",
                "چهارصد",
                "پانصد",
                "ششصد",
                "هفتصد",
                "هشتصد",
                "نهصد"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Thousands,
            Language = Language.English,
            Names = new List<string>
            {
                string.Empty,
                " Thousand",
                " Million",
                " Billion",
                " Trillion",
                " Quadrillion",
                " Quintillion",
                " Sextillian",
                " Septillion",
                " Octillion",
                " Nonillion",
                " Decillion",
                " Undecillion",
                " Duodecillion",
                " Tredecillion",
                " Quattuordecillion",
                " Quindecillion",
                " Sexdecillion",
                " Septendecillion",
                " Octodecillion",
                " Novemdecillion",
                " Vigintillion",
                " Unvigintillion",
                " Duovigintillion",
                " 10^72",
                " 10^75",
                " 10^78",
                " 10^81",
                " 10^84",
                " 10^87",
                " Vigintinonillion",
                " 10^93",
                " 10^96",
                " Duotrigintillion",
                " Trestrigintillion"
            }
        },
        new NumberWord
        {
            Group = DigitGroup.Thousands,
            Language = Language.Persian,
            Names = new List<string>
            {
                string.Empty,
                " هزار",
                " ميليون",
                " ميليارد",
                " تريليون",
                " Quadrillion",
                " Quintillion",
                " Sextillian",
                " Septillion",
                " Octillion",
                " Nonillion",
                " Decillion",
                " Undecillion",
                " Duodecillion",
                " Tredecillion",
                " Quattuordecillion",
                " Quindecillion",
                " Sexdecillion",
                " Septendecillion",
                " Octodecillion",
                " Novemdecillion",
                " Vigintillion",
                " Unvigintillion",
                " Duovigintillion",
                " 10^72",
                " 10^75",
                " 10^78",
                " 10^81",
                " 10^84",
                " 10^87",
                " Vigintinonillion",
                " 10^93",
                " 10^96",
                " Duotrigintillion",
                " Trestrigintillion"
            }
        }
    };

    private static readonly Dictionary<Language, string> Negative = new()
    {
        {
            Language.English, "Negative "
        },
        {
            Language.Persian, "منهاي "
        }
    };

    private static readonly Dictionary<Language, string> Zero = new()
    {
        {
            Language.English, "Zero"
        },
        {
            Language.Persian, "صفر"
        }
    };

    // Public Methods (5) 

    /// <summary>
    ///     display a numeric value using the equivalent text
    /// </summary>
    /// <param name="number">input number</param>
    /// <param name="language">local language</param>
    /// <returns>the equivalent text</returns>
    public static string NumberToText(this int number, Language language) => ((long)number).NumberToText(language);

    /// <summary>
    ///     display a numeric value using the equivalent text
    /// </summary>
    /// <param name="number">input number</param>
    /// <param name="language">local language</param>
    /// <returns>the equivalent text</returns>
    public static string NumberToText(this uint number, Language language) => ((long)number).NumberToText(language);

    /// <summary>
    ///     display a numeric value using the equivalent text
    /// </summary>
    /// <param name="number">input number</param>
    /// <param name="language">local language</param>
    /// <returns>the equivalent text</returns>
    public static string NumberToText(this byte number, Language language) => ((long)number).NumberToText(language);

    /// <summary>
    ///     display a numeric value using the equivalent text
    /// </summary>
    /// <param name="number">input number</param>
    /// <param name="language">local language</param>
    /// <returns>the equivalent text</returns>
    public static string NumberToText(this decimal number, Language language) => ((long)number).NumberToText(language);

    /// <summary>
    ///     display a numeric value using the equivalent text
    /// </summary>
    /// <param name="number">input number</param>
    /// <param name="language">local language</param>
    /// <returns>the equivalent text</returns>
    public static string NumberToText(this double number, Language language) => ((long)number).NumberToText(language);

    /// <summary>
    ///     display a numeric value using the equivalent text
    /// </summary>
    /// <param name="number">input number</param>
    /// <param name="language">local language</param>
    /// <returns>the equivalent text</returns>
    public static string NumberToText(this long number, Language language)
    {
        if (number == 0)
        {
            return Zero[language];
        }

        if (number < 0)
        {
            return Negative[language] + (-number).NumberToText(language);
        }

        return wordify(number, language, string.Empty,
            thousands: 0);
    }

    // Private Methods (2) 

    private static string getName(int idx, Language language, DigitGroup group)
        => _numberWords.First(x => x.Group == group && x.Language == language).Names[idx];

    private static string wordify(long number, Language language, string leftDigitsText,
        int thousands)
    {
        if (number == 0)
        {
            return leftDigitsText;
        }

        var wordValue = leftDigitsText;

        if (wordValue.Length > 0)
        {
            wordValue += _and[language];
        }

        if (number < 10)
        {
            wordValue += getName((int)number, language, DigitGroup.Ones);
        }
        else if (number < 20)
        {
            wordValue += getName((int)(number - 10), language, DigitGroup.Teens);
        }
        else if (number < 100)
        {
            wordValue += wordify(number % 10, language, getName((int)((number / 10) - 2), language, DigitGroup.Tens),
                thousands: 0);
        }
        else if (number < 1000)
        {
            wordValue += wordify(number % 100, language, getName((int)(number / 100), language, DigitGroup.Hundreds),
                thousands: 0);
        }
        else
        {
            wordValue += wordify(number % 1000, language, wordify(number / 1000, language, string.Empty,
                thousands + 1), thousands: 0);
        }

        if (number % 1000 == 0)
        {
            return wordValue;
        }

        return wordValue + getName(thousands, language, DigitGroup.Thousands);
    }
}
