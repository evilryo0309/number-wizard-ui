# Number Wizard UI

> A 2018 Unity practice game, remade in 2026 as a small browser game: beat a computer that has four guesses to find your number.

**[在瀏覽器裡玩](https://evilryo0309.github.io/demos/number-wizard-ui/)** · [Play in English](https://evilryo0309.github.io/demos/number-wizard-ui/?lang=en) · [作品頁 Work page](https://evilryo0309.github.io/work/first-steps-in-unity/) · [自己跑 Run it yourself](#自己跑)

2018 年上 Unity 課時做的第二個練習，2026 年重做成瀏覽器小遊戲。玩法一樣：你在心裡想一個 1 到 1000 的數字，電腦從剩下的範圍裡隨便挑一個來猜，猜四次還沒猜中，就是你贏。

![電腦猜四次，沒猜中就是玩家贏](docs/play.gif)

## 玩法

- 手機：按畫面上的「比它小」、「比它大」和「沒錯」。直拿、橫拿都能玩。
- 電腦：方向鍵 ↓ 是比它小，↑ 是比它大，Enter 是猜中。滑鼠也可以。M 鍵關掉聲音。
- 琥珀色是剩下的數字，白色指針是現在這一猜，紫色圓點是電腦還剩幾次。
- 系統設定「減少動態」時，沒有碎片和轉場。

## 和 2018 年的版本差在哪

左邊是原作在手機大小的畫面，右邊是重做的版本。

![原作和重做的畫面](docs/before-after.png)

| | 2018 | 2026 |
| --- | --- | --- |
| Unity | 2020.3.3f1 | 6000.7.1f1 (Unity 6.7 LTS) |
| 在哪裡玩 | Unity 編輯器 | 瀏覽器，手機和電腦 |
| 手機大小的畫面 | 字和按鈕被切掉 | 直的、橫的都放得下 |
| 贏的時候 | 恭喜拼成 Congrudulation | 拼對了 |
| 已經說不是的數字 | 可能再問一次 | 不會再問 |
| 規則的測試 | 沒有 | 有，不用打開 Unity 編輯器的視窗 |

原作留在這個 repo 的歷史裡，最後一個 commit 是 [`9dd4e6a`](https://github.com/evilryo0309/number-wizard-ui/tree/9dd4e6a817320f5c6a95eba21db77743ad41cdf6)。

## 程式怎麼分

| 資料夾 | 內容 | 用到 Unity 嗎 |
| --- | --- | --- |
| `Assets/Kit/Core` | 可以重用的規則：曲線、圖形、按鈕、聲音合成 | 沒有 |
| `Assets/Kit/Unity`、`Assets/Kit/Web` | 可以重用的外層：畫圖、觸控、播放、網頁建置 | 有 |
| `Assets/NumberWizardUI/Rules` | 這個遊戲的規則：怎麼猜、每個畫面有哪些按鈕、文字 | 沒有 |
| `Assets/NumberWizardUI/View` | 把規則畫到螢幕上 | 有 |
| `tools` | 測試、建置、自動試玩 | |

沒有用到 Unity 的資料夾在 `.asmdef` 設了 `noEngineReferences`，不小心用到就編譯不過。

## 自己跑

需要 Unity 6000.7.1f1 加 Web Build Support、Unity CLI (`winget install Unity.CLI`)、Node.js 22 以上和 Chrome。全部在背景執行，不會跳出視窗。

```sh
node tools/unity-web.mjs check .            # 需要的東西都裝好了嗎
node tools/unity-web.mjs test .             # 規則和畫面的測試
node --test "tools/test/*.test.mjs"         # 工具和素材清單的測試
node tools/unity-web.mjs build . ../web     # 做出網頁版
node tools/play.mjs ../web                  # 用觸控輸一場，再贏一場
node tools/play.mjs ../web --keys           # 換成鍵盤再玩一次
```

`../web` 是靜態檔案，放到任何網站的任何子路徑都能玩。網址加 `?lang=en` 會換成英文。

用二分搜尋、一定猜得到的版本在 [number-wizard](https://github.com/evilryo0309/number-wizard)。

## In English

The second practice game from a Unity course, made in 2018 and remade in 2026. The game is the same: think of a number from 1 to 1000 and answer higher or lower. The computer picks at random from what is left, and you win when four guesses miss. The original's text and buttons were cut off on a phone. This one runs in a browser on a phone held either way or on a computer. The rules live in assemblies that cannot reference Unity. Add `?lang=en` to the address to play in English.

## 致謝 Credits

原作是跟著 GameDev.tv 的 [The Complete Unity Developer](http://gdev.tv/cudgithub) 課程做的。課程的授權聲明在 [CREDITS.md](CREDITS.md)，每個素材的來源和授權在 [ASSETS.md](ASSETS.md)。

The original was made while taking [The Complete Unity Developer](http://gdev.tv/cudgithub) by GameDev.tv. The course's licence notice is in [CREDITS.md](CREDITS.md), and the source and licence of every asset is in [ASSETS.md](ASSETS.md).
