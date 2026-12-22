# Number Wizard UI

> The Number Wizard guessing game rebuilt in Unity with UI buttons and four scenes, written in C#.

Unity UI 練習專案。2021 年 4 月提交到 GitHub,`.meta` 檔記錄的檔案建立時間是 2018 年 1 月。玩家想一個 1 到 1000 的數字,電腦來猜,操作從鍵盤改成畫面上的按鈕。

## 內容

- 四個場景,Start、Game、Lose、Win。按鈕透過 `LevelManager.cs` 的 `LoadLevel` 切換場景,Win 場景則由 `NumberWizard.cs` 直接載入。
- Game 場景的按鈕 "My Number Is Higher" 和 "My Number is Lower" 分別呼叫 `GuessHigher` 和 `GuessLower` (`NumberWizard.cs`)。
- 電腦用 `Random.Range` 在目前的上下界之間隨機猜。
- 猜測次數由 `maxGuessesAllowed` 限制,次數用完就載入 Win 場景,代表玩家贏了。

## 學到的東西

- Unity UI 的 Text 和 Button,以及按鈕的 OnClick 事件綁定。
- 多場景的流程,開始、遊戲、輸、贏。

## 技術

Unity 2020.3.3f1、C#、Unity UI。

## 執行方式

1. 用 Unity 2020.3.3f1 開啟專案資料夾。
2. 開啟 `Assets/Scenes/Start.unity`。
3. 按 Play。

只用 Console 的原始版本在 [number-wizard](https://github.com/evilryo0309/number-wizard)。
