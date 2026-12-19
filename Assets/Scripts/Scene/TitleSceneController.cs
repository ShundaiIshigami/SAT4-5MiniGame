using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using KTC.Common;
using KTC.Domain;

namespace KTC.Scene
{
    public class TitleSceneController : MonoBehaviour
    {
        [Header("Texts")]
        [SerializeField] private TMP_Text _highScoreText = null;
        [SerializeField] private TMP_Text _loadoutLabelText = null;
        [SerializeField] private TMP_Text _loadoutDescriptionText = null;
        [SerializeField] private TMP_Text _modeLabelText = null;
        [SerializeField] private TMP_Text _modeDescriptionText = null;

        [Header("Cycle Buttons")]
        [SerializeField] private Button _loadoutCycleButton = null;
        [SerializeField] private Button _modeCycleButton = null;

        [Header("Start")]
        [SerializeField] private Button _startButton = null;

        private void Start()
        {
            InitializeView();
            BindEvents();
        }

        private void OnDestroy()
        {
            UnbindEvents();
        }

        private void InitializeView()
        {
            int bestScore = GameSessionConfig.GetHighScore();
            if (_highScoreText != null)
            {
                _highScoreText.text = string.Format(Consts.FORMAT_HIGH_SCORE, bestScore);
            }

            ApplyLoadoutView(GameSessionConfig.SelectedLoadout);
            ApplyModeView(GameSessionConfig.SelectedMode);
        }

        private void BindEvents()
        {
            if (_loadoutCycleButton != null)
            {
                _loadoutCycleButton.onClick.AddListener(OnClickCycleLoadout);
            }
            if (_modeCycleButton != null)
            {
                _modeCycleButton.onClick.AddListener(OnClickCycleMode);
            }
            if (_startButton != null)
            {
                _startButton.onClick.AddListener(OnClickStart);
            }
        }

        private void UnbindEvents()
        {
            if (_loadoutCycleButton != null)
            {
                _loadoutCycleButton.onClick.RemoveListener(OnClickCycleLoadout);
            }
            if (_modeCycleButton != null)
            {
                _modeCycleButton.onClick.RemoveListener(OnClickCycleMode);
            }
            if (_startButton != null)
            {
                _startButton.onClick.RemoveListener(OnClickStart);
            }
        }

        private void OnClickCycleLoadout()
        {
            int nextIndex = ((int)GameSessionConfig.SelectedLoadout + 1) % 3;
            LoadoutType nextLoadout = (LoadoutType)nextIndex;

            GameSessionConfig.SelectedLoadout = nextLoadout;
            ApplyLoadoutView(nextLoadout);
        }

        private void OnClickCycleMode()
        {
            int nextIndex = ((int)GameSessionConfig.SelectedMode + 1) % 3;
            GameModeType nextMode = (GameModeType)nextIndex;

            GameSessionConfig.SelectedMode = nextMode;
            ApplyModeView(nextMode);
        }

        private void ApplyLoadoutView(LoadoutType type)
        {
            string label = "バランス";
            string description = Consts.DESC_LOADOUT_BALANCE;

            if (type == LoadoutType.RapidFire)
            {
                label = "手数";
                description = Consts.DESC_LOADOUT_RAPID;
            }
            else if (type == LoadoutType.OneShot)
            {
                label = "一撃";
                description = Consts.DESC_LOADOUT_ONE_SHOT;
            }

            if (_loadoutLabelText != null)
            {
                _loadoutLabelText.text = label;
            }
            if (_loadoutDescriptionText != null)
            {
                _loadoutDescriptionText.text = description;
            }
        }

        private void ApplyModeView(GameModeType mode)
        {
            string label = "ノーマル";
            string description = Consts.DESC_MODE_NORMAL;

            if (mode == GameModeType.Risk)
            {
                label = "リスク";
                description = Consts.DESC_MODE_RISK;
            }
            else if (mode == GameModeType.HighRisk)
            {
                label = "ハイリスク";
                description = Consts.DESC_MODE_HIGH_RISK;
            }

            if (_modeLabelText != null)
            {
                _modeLabelText.text = label;
            }
            if (_modeDescriptionText != null)
            {
                _modeDescriptionText.text = description;
            }
        }

        private void OnClickStart()
        {
            SceneManager.LoadScene(Consts.SCENE_GAME);
        }
    }
}