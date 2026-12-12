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
        [SerializeField] private TMP_Text _highScoreText = null;
        [SerializeField] private TMP_Text _loadoutDescriptionText = null;
        [SerializeField] private Button _balanceButton = null;
        [SerializeField] private Button _rapidFireButton = null;
        [SerializeField] private Button _highRiskButton = null;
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

            SelectLoadout(LoadoutType.Balance);
        }

        private void BindEvents()
        {
            if (_balanceButton != null)
            {
                _balanceButton.onClick.AddListener(OnClickBalance);
            }
            if (_rapidFireButton != null)
            {
                _rapidFireButton.onClick.AddListener(OnClickRapidFire);
            }
            if (_highRiskButton != null)
            {
                _highRiskButton.onClick.AddListener(OnClickHighRisk);
            }
            if (_startButton != null)
            {
                _startButton.onClick.AddListener(OnClickStart);
            }
        }

        private void UnbindEvents()
        {
            if (_balanceButton != null)
            {
                _balanceButton.onClick.RemoveListener(OnClickBalance);
            }
            if (_rapidFireButton != null)
            {
                _rapidFireButton.onClick.RemoveListener(OnClickRapidFire);
            }
            if (_highRiskButton != null)
            {
                _highRiskButton.onClick.RemoveListener(OnClickHighRisk);
            }
            if (_startButton != null)
            {
                _startButton.onClick.RemoveListener(OnClickStart);
            }
        }

        private void OnClickBalance()
        {
            SelectLoadout(LoadoutType.Balance);
        }

        private void OnClickRapidFire()
        {
            SelectLoadout(LoadoutType.RapidFire);
        }

        private void OnClickHighRisk()
        {
            SelectLoadout(LoadoutType.HighRisk);
        }

        private void SelectLoadout(LoadoutType type)
        {
            GameSessionConfig.SelectedLoadout = type;

            if (_loadoutDescriptionText == null)
            {
                return;
            }

            string description = "";
            if (type == LoadoutType.Balance)
            {
                description = Consts.DESC_LOADOUT_BALANCE;
            }
            else if (type == LoadoutType.RapidFire)
            {
                description = Consts.DESC_LOADOUT_RAPID;
            }
            else if (type == LoadoutType.HighRisk)
            {
                description = Consts.DESC_LOADOUT_HIGH_RISK;
            }

            _loadoutDescriptionText.text = description;
        }

        private void OnClickStart()
        {
            SceneManager.LoadScene(Consts.SCENE_GAME);
        }
    }
}