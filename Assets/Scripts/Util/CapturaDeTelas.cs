using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Bigode
{
    /// <summary>
    /// Modo de captura automática de prints para o README/portfólio.
    /// Rode o executável com:  BigodeCastelo.exe -prints "C:\pasta\de\saida"
    /// O jogo abre o menu, cada fase (em alguns pontos) e a tela final,
    /// salva um PNG de cada e fecha sozinho.
    /// </summary>
    public class CapturaDeTelas : MonoBehaviour
    {
        string pasta;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Iniciar()
        {
            string dir = Argumento("-prints");
            if (dir == null) return;
            GameObject go = new GameObject("CapturaDeTelas");
            DontDestroyOnLoad(go);
            go.AddComponent<CapturaDeTelas>().pasta = dir;
        }

        static string Argumento(string nome)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i] == nome) return i + 1 < args.Length ? args[i + 1] : Path.Combine(Application.dataPath, "..", "Prints");
            return null;
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(pasta);
            PlayerHealth.ModoPrint = true;
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            yield return new WaitForSecondsRealtime(1f);

            SceneManager.LoadScene(GameManager.CenaMenu);
            yield return new WaitForSecondsRealtime(2.5f);
            yield return Capturar("01_menu");

            for (int i = 0; i < GameManager.Fases.Length; i++)
            {
                GameManager.Instance.CarregarFase(i);
                yield return new WaitForSecondsRealtime(1.2f);
                yield return Capturar("0" + (i + 2) + "_fase" + (i + 1) + "_inicio");
                LevelManager lm = LevelManager.Instance;
                if (lm != null && lm.pontosDePrint != null)
                {
                    for (int k = 0; k < lm.pontosDePrint.Length; k++)
                    {
                        lm.jogador.Teleportar(lm.pontosDePrint[k]);
                        if (lm.cameraJogo != null) lm.cameraJogo.Encaixar();
                        yield return new WaitForSecondsRealtime(1.5f);
                        yield return Capturar("0" + (i + 2) + "_fase" + (i + 1) + "_" + (char)('a' + k));
                    }
                }
            }

            SceneManager.LoadScene(GameManager.CenaFinal);
            yield return new WaitForSecondsRealtime(2.5f);
            yield return Capturar("07_final");
            Application.Quit();
        }

        IEnumerator Capturar(string nome)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(pasta, nome + ".png"));
            yield return new WaitForSecondsRealtime(0.3f);
        }
    }
}
