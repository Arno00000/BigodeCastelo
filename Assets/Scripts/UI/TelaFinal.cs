using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Bigode
{
    /// <summary>Tela de vitória depois da Torre: mostra pontuação e recorde.</summary>
    public class TelaFinal : MonoBehaviour
    {
        public Text txtPontos;
        public Button btnMenu;

        void Start()
        {
            Time.timeScale = 1f;
            GameManager gm = GameManager.Instance;
            gm.SalvarRecorde();
            AudioManager.Instance.TocarMusica("musica_menu");
            AudioManager.Instance.Tocar("sfx_vitoria");
            string s = "Pontuação final: " + gm.Pontos + "\nVidas restantes: " + gm.Vidas;
            s += gm.NovoRecorde ? "\nNOVO RECORDE!" : "\nRecorde: " + gm.Recorde;
            txtPontos.text = s;
            btnMenu.onClick.AddListener(delegate { AudioManager.Instance.Tocar("sfx_menu"); gm.IrParaMenu(); });
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(btnMenu.gameObject);
        }
    }
}
