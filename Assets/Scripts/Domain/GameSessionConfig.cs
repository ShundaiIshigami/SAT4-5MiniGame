using UnityEngine;
using KTC.Common;

namespace KTC.Domain
{
    /// <summary>
    /// 開始時の型（ボール構成）
    /// </summary>
    public enum LoadoutType
    {
        Balance = 0,
        RapidFire = 1,
        OneShot = 2
    }

    /// <summary>
    /// 開始時のモード（HP・スコア倍率）
    /// </summary>
    public enum GameModeType
    {
        Normal = 0,
        Risk = 1,
        HighRisk = 2
    }

    /// <summary>
    /// タイトル〜インゲーム間で共有するセッション設定とハイスコア管理
    /// </summary>
    public static class GameSessionConfig
    {
        private const string HIGH_SCORE_KEY = "KTC_HIGH_SCORE";

        public static LoadoutType SelectedLoadout = LoadoutType.Balance;
        public static GameModeType SelectedMode = GameModeType.Normal;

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

        public static int GetInitialBallCount()
        {
            if (SelectedLoadout == LoadoutType.RapidFire)
            {
                return Consts.BALL_COUNT_RAPID;
            }
            if (SelectedLoadout == LoadoutType.OneShot)
            {
                return Consts.BALL_COUNT_ONE_SHOT;
            }
            return Consts.BALL_COUNT_BALANCE;
        }

        public static int GetInitialHp()
        {
            if (SelectedMode == GameModeType.Risk)
            {
                return Consts.BASE_MAX_HP / 2;
            }
            if (SelectedMode == GameModeType.HighRisk)
            {
                return Consts.HP_HIGH_RISK;
            }
            return Consts.BASE_MAX_HP;
        }

        public static float GetScoreMultiplier()
        {
            if (SelectedMode == GameModeType.Risk)
            {
                return Consts.SCORE_RATE_RISK;
            }
            if (SelectedMode == GameModeType.HighRisk)
            {
                return Consts.SCORE_RATE_HIGH_RISK;
            }
            return Consts.SCORE_RATE_NORMAL;
        }
    }
}