using System.Collections.Generic;

namespace NumberWizardUI
{
    /// <summary>Every text on screen. After a change here, run tools/fonts.py so the fonts hold the new characters.</summary>
    public sealed class Words
    {
        public string Subtitle, Pick, Start;
        public string Question, Left, Lower, Higher, Yes, Keys;
        public string Lost, LostLine, TryAgain, Won, WonLine, Back;

        /// <summary>True when the words are Chinese and need the Chinese title font.</summary>
        public bool Chinese;

        public static readonly IReadOnlyList<string> Name = new[] { "NUMBER", "WIZARD" };

        public static readonly Words Zh = new Words
        {
            Chinese = true,
            Subtitle = "2018 年的練習作，2026 年重做",
            Pick = "敢的話，從 {0} 到 {1} 選一個數字",
            Start = "開始",
            Question = "這是你的數字嗎？",
            Left = "電腦還能猜 {0} 次",
            Lower = "比它小",
            Higher = "比它大",
            Yes = "沒錯",
            Keys = "↓ 比它小　↑ 比它大　Enter 沒錯",
            Lost = "我猜到了",
            LostLine = "你贏不了我的矽腦袋",
            TryAgain = "再試一次",
            Won = "恭喜",
            WonLine = "你打敗了我，但我會捲土重來",
            Back = "回到開頭",
        };

        public static readonly Words En = new Words
        {
            Subtitle = "A 2018 exercise, remade in 2026",
            Pick = "Choose a number from {0} to {1}, if you dare!",
            Start = "START",
            Question = "IS THIS YOUR NUMBER?",
            Left = "Guesses left after this one: {0}",
            Lower = "LOWER",
            Higher = "HIGHER",
            Yes = "YES!",
            Keys = "↓ lower, ↑ higher, Enter yes",
            Lost = "GOT IT!",
            LostLine = "You were no match for my silicon brain!",
            TryAgain = "TRY AGAIN",
            Won = "CONGRATULATIONS!",
            WonLine = "You have defeated me, but I will rise again.",
            Back = "BACK TO START",
        };
    }
}
