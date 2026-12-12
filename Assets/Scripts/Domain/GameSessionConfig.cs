using UnityEngine;

namespace KTC.Domain
{
    /// <summary>
    /// 開始時の初期スタイル種別
    /// </summary>
    public enum LoadoutType
    {
        Balance = 0,
        RapidFire = 1,
        HighRisk = 2
    }

    /// <summary>
    /// タイトル〜インゲーム間で共有するセッション設定とハイスコア管理
    /// </summary>
    public static class GameSessionConfig
    {
        private const string HIGH_SCORE_KEY = "KTC_HIGH_SCORE";

        // 選択中の初期スタイル（static可変フィールドはPascalCase）
        public static LoadoutType SelectedLoadout = LoadoutType.Balance;

        public static int GetHighScore()
        {
            return PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        }

        public static bool TrySaveHighScore(int score)
        {
            int currentBest = GetHighScore();
            if (score > currentBest)
            {
                PlayerPrefs.SetInt(HIGH_SCORE_KEY, score);
                PlayerPrefs.Save();
                return true;
            }
            return false;
        }
    }
}