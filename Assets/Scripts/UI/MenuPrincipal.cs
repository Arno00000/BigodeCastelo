using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Bigode
{
    /// <summary>Tela inicial: Jogar, Como Jogar, Créditos e Sair.</summary>
    public class MenuPrincipal : MonoBehaviour
    {
        public GameObject painelPrincipal;
        public GameObject painelComoJogar;
        public GameObject painelCreditos;
        public Button btnJogar;
        public Button btnComoJogar;
        public Button btnCreditos;
        public Button btnSair;
        public Button btnVoltarComoJogar;
        public Button btnVoltarCreditos;
        public Text txtRecorde;

        void Start()
        {
            Time.timeScale = 1f;
            AudioManager.Instance.TocarMusica("musica_menu");
            btnJogar.onClick.AddListener(delegate { Clique(); GameManager.Instance.NovoJogo(); });
            btnComoJogar.onClick.AddListener(delegate { Abrir(painelComoJogar, btnVoltarComoJogar); });
            btnCreditos.onClick.AddListener(delegate { Abrir(painelCreditos, btnVoltarCreditos); });
            btnSair.onClick.AddListener(Sair);
            btnVoltarComoJogar.onClick.AddListener(Voltar);
            btnVoltarCreditos.onClick.AddListener(Voltar);
            int recorde = GameManager.Instance.Recorde;
            if (txtRecorde != null) txtRecorde.text = recorde > 0 ? "Recorde: " + recorde : "";
            Voltar();
        }

        void Update()
        {
            bool subPainel = painelComoJogar.activeSelf || painelCreditos.activeSelf;
            if (subPainel && GameInput.PausaPressionada()) Voltar();
        }

        void Abrir(GameObject painel, Button foco)
        {
            Clique();
            painelPrincipal.SetActive(false);
            painel.SetActive(true);
            Selecionar(foco);
        }

        void Voltar()
        {
            painelComoJogar.SetActive(false);
            painelCreditos.SetActive(false);
            painelPrincipal.SetActive(true);
            Selecionar(btnJogar);
        }

        void Sair()
        {
            Clique();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        static void Clique() { AudioManager.Instance.Tocar("sfx_menu"); }

        static void Selecionar(Button b)
        {
            if (b != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(b.gameObject);
        }
    }
}
