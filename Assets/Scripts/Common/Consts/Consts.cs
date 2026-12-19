namespace KTC.Common
{
    public static class Consts
    {
        // シーン名
        public const string SCENE_TITLE = "TitleScene";
        public const string SCENE_GAME = "GameScene";

        // タイトル画面表示テキスト
        public const string FORMAT_HIGH_SCORE = "BEST SCORE : {0:N0}";

        // 型（ロードアウト）の説明文
        public const string DESC_LOADOUT_BALANCE = "バランス型：ボール3個でスタート";
        public const string DESC_LOADOUT_RAPID = "手数型：ボール5個でスタート";
        public const string DESC_LOADOUT_ONE_SHOT = "一撃型：ボール1個でスタート";

        // モード（難易度）の説明文
        public const string DESC_MODE_NORMAL = "ノーマル：HP MAX / スコア 1.0倍";
        public const string DESC_MODE_RISK = "リスク：HP 半分 / スコア 1.5倍";
        public const string DESC_MODE_HIGH_RISK = "ハイリスク：HP 1 / スコア 2.0倍";

        // 初期ボール数
        public const int BALL_COUNT_BALANCE = 3;
        public const int BALL_COUNT_RAPID = 5;
        public const int BALL_COUNT_ONE_SHOT = 1;

        // スコア倍率
        public const float SCORE_RATE_NORMAL = 1.0f;
        public const float SCORE_RATE_RISK = 1.5f;
        public const float SCORE_RATE_HIGH_RISK = 2.0f;

        // 基本最大HP（例：10）
        public const int BASE_MAX_HP = 10;
        public const int HP_HIGH_RISK = 1;
    }
}