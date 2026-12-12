using System.Collections.Generic;
using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Toca a trilha sonora e os efeitos. Os clipes ficam em Assets/Resources/Audio
    /// e são carregados pelo nome, com cache. Usa um pequeno "pool" de AudioSources
    /// para que vários efeitos possam tocar ao mesmo tempo.
    /// Tecla M liga/desliga a música.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        static AudioManager instancia;
        public static AudioManager Instance
        {
            get
            {
                if (instancia == null)
                {
                    GameObject go = new GameObject("AudioManager");
                    instancia = go.AddComponent<AudioManager>();
                    DontDestroyOnLoad(go);
                }
                return instancia;
            }
        }

        [Range(0f, 1f)] public float volumeMusica = 0.45f;
        [Range(0f, 1f)] public float volumeEfeitos = 0.8f;

        AudioSource musica;
        AudioSource[] efeitos;
        int proximo;
        readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        readonly Dictionary<string, float> ultimoToque = new Dictionary<string, float>();
        bool mudo;

        void Awake()
        {
            if (instancia != null && instancia != this) { Destroy(gameObject); return; }
            instancia = this;
            musica = gameObject.AddComponent<AudioSource>();
            musica.loop = true;
            musica.playOnAwake = false;
            musica.volume = volumeMusica;
            efeitos = new AudioSource[10];
            for (int i = 0; i < efeitos.Length; i++)
            {
                efeitos[i] = gameObject.AddComponent<AudioSource>();
                efeitos[i].playOnAwake = false;
            }
        }

        void Update()
        {
            if (GameInput.MutarPressionado())
            {
                mudo = !mudo;
                musica.mute = mudo;
            }
        }

        public AudioClip Clip(string nome)
        {
            AudioClip c;
            if (!cache.TryGetValue(nome, out c))
            {
                c = Resources.Load<AudioClip>("Audio/" + nome);
                if (c == null) Debug.LogWarning("Áudio não encontrado: " + nome);
                cache[nome] = c;
            }
            return c;
        }

        public void TocarMusica(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return;
            AudioClip c = Clip(nome);
            if (c == null) return;
            if (musica.clip == c && musica.isPlaying) return;
            musica.clip = c;
            musica.volume = volumeMusica;
            musica.Play();
        }

        public void PararMusica() { musica.Stop(); }

        /// <summary>Toca um efeito sonoro. variacaoTom dá um leve "sorteio" de afinação para não cansar o ouvido.</summary>
        public void Tocar(string nome, float variacaoTom = 0f, float volume = 1f, float intervaloMinimo = 0.03f)
        {
            AudioClip c = Clip(nome);
            if (c == null) return;
            float agora = Time.unscaledTime;
            float ultimo;
            if (ultimoToque.TryGetValue(nome, out ultimo) && agora - ultimo < intervaloMinimo) return;
            ultimoToque[nome] = agora;
            AudioSource s = efeitos[proximo];
            proximo = (proximo + 1) % efeitos.Length;
            s.pitch = 1f + Random.Range(-variacaoTom, variacaoTom);
            s.PlayOneShot(c, volume * volumeEfeitos);
        }
    }
}
