using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace Bigode.EditorTools
{
    /// <summary>
    /// Monta o jogo inteiro a partir dos arquivos do projeto:
    ///  1. configura a importação dos sprites (pixel art 16 px por unidade, filtro Point);
    ///  2. cria Tiles, clipes de animação, Animator Controllers e Prefabs em Assets/Gerado;
    ///  3. gera as cenas Menu, Fase1..Fase4 e Final a partir dos mapas em texto;
    ///  4. registra as cenas no Build e (opcional) exporta o executável + .zip + prints.
    /// Roda sozinho na primeira vez que o projeto é aberto. Depois, use o menu "Bigode".
    /// </summary>
    [InitializeOnLoad]
    public static class ConstrutorDoJogo
    {
        const string Arte = "Assets/Art";
        const string Gerado = "Assets/Gerado";
        const string Cenas = "Assets/Scenes";
        const string Marcador = "Assets/Gerado/construido.txt";
        const string NomeProduto = "Bigode e o Castelo dos Ratos";
        const string NomeExecutavel = "BigodeCastelo";

        static readonly Color Dourado = new Color(1f, 0.84f, 0.29f);
        static readonly Color FundoPainel = new Color(0.08f, 0.06f, 0.16f, 0.88f);
        static readonly Color BotaoNormal = new Color(0.23f, 0.18f, 0.39f, 1f);
        static readonly Color BotaoRealce = new Color(0.45f, 0.32f, 0.78f, 1f);

        static Dictionary<string, Sprite> sprites;
        static Font fonteTitulo, fonteTexto;
        static Material materialSprite;   // só usado se o projeto for URP
        static PhysicsMaterial2D semAtrito;
        static Dictionary<string, GameObject> prefabs;
        static Dictionary<string, TileBase> tiles;
        static Dictionary<string, RuntimeAnimatorController> controladores;

        // ------------------------------------------------------------------ execução automática
        static ConstrutorDoJogo()
        {
            EditorApplication.delayCall += TalvezConstruirSozinho;
        }

        static void TalvezConstruirSozinho()
        {
            if (Application.isBatchMode || File.Exists(Marcador)) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += TalvezConstruirSozinho;
                return;
            }
            Debug.Log("[Bigode] Primeira abertura do projeto: construindo cenas, executável e prints...");
            ConstruirTudo();
        }

        // ------------------------------------------------------------------ menus
        [MenuItem("Bigode/Construir TUDO (cenas + executável + prints)", false, 0)]
        public static void ConstruirTudo()
        {
            if (!ConstruirCenas()) return;
            string pastaJogo = Exportar();
            if (pastaJogo != null) TirarPrints(pastaJogo);
            AbrirMenuPrincipal();
        }

        [MenuItem("Bigode/1 - Construir cenas e prefabs", false, 20)]
        public static void MenuConstruirCenas()
        {
            if (ConstruirCenas()) AbrirMenuPrincipal();
        }

        [MenuItem("Bigode/2 - Gerar executável (.exe) e .zip", false, 21)]
        public static void MenuExportar()
        {
            string pasta = Exportar();
            if (pasta != null) EditorUtility.RevealInFinder(pasta);
        }

        [MenuItem("Bigode/3 - Tirar prints do jogo", false, 22)]
        public static void MenuPrints()
        {
            string pasta = Path.Combine(PastaBuild(), NomeExecutavel);
            if (!Directory.Exists(pasta)) pasta = Exportar();
            if (pasta != null) TirarPrints(pasta);
        }

        [MenuItem("Bigode/Abrir menu principal", false, 40)]
        public static void AbrirMenuPrincipal()
        {
            string p = Cenas + "/Menu.unity";
            if (File.Exists(p)) EditorSceneManager.OpenScene(p);
        }

        /// <summary>Para linha de comando: Unity -batchmode -projectPath . -executeMethod Bigode.EditorTools.ConstrutorDoJogo.ConstruirTudoBatch -quit</summary>
        public static void ConstruirTudoBatch()
        {
            bool ok = ConstruirCenas() && Exportar() != null;
            EditorApplication.Exit(ok ? 0 : 1);
        }

        // ------------------------------------------------------------------ construção das cenas
        public static bool ConstruirCenas()
        {
            try
            {
                EditorUtility.DisplayProgressBar("Bigode", "Configurando sprites...", 0.05f);
                ConfigurarSprites();
                CriarPastas();
                CarregarRecursos();
                EditorUtility.DisplayProgressBar("Bigode", "Criando tiles e animações...", 0.2f);
                CriarTiles();
                CriarAnimacoes();
                EditorUtility.DisplayProgressBar("Bigode", "Criando prefabs...", 0.35f);
                CriarPrefabs();

                List<string> cenasBuild = new List<string>();
                EditorUtility.DisplayProgressBar("Bigode", "Cena do menu...", 0.45f);
                cenasBuild.Add(ConstruirMenu());
                TextAsset[] mapas = CarregarMapas();
                for (int i = 0; i < mapas.Length; i++)
                {
                    EditorUtility.DisplayProgressBar("Bigode", "Fase " + (i + 1) + "...", 0.5f + 0.4f * i / mapas.Length);
                    cenasBuild.Add(ConstruirFase(LevelData.Ler(mapas[i].text), i));
                }
                cenasBuild.Add(ConstruirFinal());

                List<EditorBuildSettingsScene> lista = new List<EditorBuildSettingsScene>();
                foreach (string c in cenasBuild) lista.Add(new EditorBuildSettingsScene(c, true));
                EditorBuildSettings.scenes = lista.ToArray();

                PlayerSettings.productName = NomeProduto;
                PlayerSettings.companyName = "Bigode";
                PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
                PlayerSettings.defaultScreenWidth = 1280;
                PlayerSettings.defaultScreenHeight = 720;
                PlayerSettings.resizableWindow = true;
                PlayerSettings.runInBackground = true;

                File.WriteAllText(Marcador, "Cenas geradas em " + DateTime.Now + ". Apague este arquivo para reconstruir automaticamente.");
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Bigode] Cenas construídas: " + string.Join(", ", cenasBuild.ToArray()));
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("[Bigode] Falha ao construir as cenas: " + e);
                return false;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        static void CriarPastas()
        {
            foreach (string p in new[] { Gerado, Gerado + "/Tiles", Gerado + "/Animacoes", Gerado + "/Prefabs", Cenas })
            {
                if (AssetDatabase.IsValidFolder(p)) continue;
                string pai = Path.GetDirectoryName(p).Replace('\\', '/');
                AssetDatabase.CreateFolder(pai, Path.GetFileName(p));
            }
        }

        static void ConfigurarSprites()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Arte });
            foreach (string g in guids)
            {
                string caminho = AssetDatabase.GUIDToAssetPath(g);
                TextureImporter imp = AssetImporter.GetAtPath(caminho) as TextureImporter;
                if (imp == null) continue;
                bool mudou = false;
                if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; mudou = true; }
                if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; mudou = true; }
                if (Mathf.Abs(imp.spritePixelsPerUnit - 16f) > 0.01f) { imp.spritePixelsPerUnit = 16f; mudou = true; }
                if (imp.filterMode != FilterMode.Point) { imp.filterMode = FilterMode.Point; mudou = true; }
                if (imp.textureCompression != TextureImporterCompression.Uncompressed) { imp.textureCompression = TextureImporterCompression.Uncompressed; mudou = true; }
                if (imp.mipmapEnabled) { imp.mipmapEnabled = false; mudou = true; }
                if (!imp.alphaIsTransparency) { imp.alphaIsTransparency = true; mudou = true; }
                if (imp.wrapMode != TextureWrapMode.Clamp) { imp.wrapMode = TextureWrapMode.Clamp; mudou = true; }
                TextureImporterSettings s = new TextureImporterSettings();
                imp.ReadTextureSettings(s);
                if (s.spriteMeshType != SpriteMeshType.FullRect)
                {
                    s.spriteMeshType = SpriteMeshType.FullRect;
                    imp.SetTextureSettings(s);
                    mudou = true;
                }
                if (mudou) imp.SaveAndReimport();
            }
        }

        static void CarregarRecursos()
        {
            sprites = new Dictionary<string, Sprite>();
            foreach (string g in AssetDatabase.FindAssets("t:Sprite", new[] { Arte }))
            {
                string caminho = AssetDatabase.GUIDToAssetPath(g);
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(caminho);
                if (s != null) sprites[Path.GetFileNameWithoutExtension(caminho)] = s;
            }
            fonteTitulo = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/PressStart2P-Regular.ttf");
            fonteTexto = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/PixelifySans-Regular.ttf");
            if (fonteTexto == null) fonteTexto = fonteTitulo;

            materialSprite = null;
            if (GraphicsSettings.currentRenderPipeline != null)
                materialSprite = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");

            string caminhoMat = Gerado + "/SemAtrito.physicsMaterial2D";
            semAtrito = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(caminhoMat);
            if (semAtrito == null)
            {
                semAtrito = new PhysicsMaterial2D("SemAtrito");
                semAtrito.friction = 0f;
                semAtrito.bounciness = 0f;
                AssetDatabase.CreateAsset(semAtrito, caminhoMat);
            }
        }

        static Sprite S(string nome)
        {
            Sprite s;
            if (!sprites.TryGetValue(nome, out s)) throw new Exception("Sprite não encontrado: " + nome);
            return s;
        }

        static Sprite[] Quadros(string prefixo)
        {
            List<Sprite> l = new List<Sprite>();
            for (int i = 0; i < 16; i++)
            {
                Sprite s;
                if (sprites.TryGetValue(prefixo + "_" + i, out s)) l.Add(s); else break;
            }
            if (l.Count == 0) l.Add(S(prefixo));
            return l.ToArray();
        }

        static TextAsset[] CarregarMapas()
        {
            List<TextAsset> l = new List<TextAsset>();
            for (int i = 1; i <= 9; i++)
            {
                TextAsset t = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Fases/Fase" + i + ".txt");
                if (t == null) break;
                l.Add(t);
            }
            return l.ToArray();
        }

        // ------------------------------------------------------------------ tiles
        static readonly string[] Temas = { "jardim", "salao", "masmorra", "torre" };

        static void CriarTiles()
        {
            tiles = new Dictionary<string, TileBase>();
            foreach (string t in Temas)
            {
                tiles[t + "_topo"] = CriarTile("tile_" + t + "_topo", Tile.ColliderType.Grid);
                tiles[t + "_terra"] = CriarTile("tile_" + t + "_terra", Tile.ColliderType.Grid);
                tiles[t + "_escalavel"] = CriarTile("escalavel_" + t, Tile.ColliderType.Grid);
            }
            tiles["tabua"] = CriarTile("tabua", Tile.ColliderType.Grid);
        }

        static TileBase CriarTile(string sprite, Tile.ColliderType colisor)
        {
            string caminho = Gerado + "/Tiles/" + sprite + ".asset";
            Tile t = AssetDatabase.LoadAssetAtPath<Tile>(caminho);
            if (t == null)
            {
                t = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(t, caminho);
            }
            t.sprite = S(sprite);
            t.colliderType = colisor;
            EditorUtility.SetDirty(t);
            return t;
        }

        // ------------------------------------------------------------------ animações
        static AnimationClip Clip(string nome, Sprite[] quadros, float fps, bool loop)
        {
            string caminho = Gerado + "/Animacoes/" + nome + ".anim";
            AssetDatabase.DeleteAsset(caminho);
            AnimationClip clip = new AnimationClip();
            clip.frameRate = fps;
            EditorCurveBinding b = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            ObjectReferenceKeyframe[] k = new ObjectReferenceKeyframe[quadros.Length + 1];
            for (int i = 0; i < quadros.Length; i++)
            {
                k[i].time = i / fps;
                k[i].value = quadros[i];
            }
            k[quadros.Length].time = quadros.Length / fps;
            k[quadros.Length].value = quadros[quadros.Length - 1];
            AnimationUtility.SetObjectReferenceCurve(clip, b, k);
            AnimationClipSettings st = AnimationUtility.GetAnimationClipSettings(clip);
            st.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, st);
            AssetDatabase.CreateAsset(clip, caminho);
            return clip;
        }

        static AnimatorController NovoControlador(string nome)
        {
            string caminho = Gerado + "/Animacoes/" + nome + ".controller";
            AssetDatabase.DeleteAsset(caminho);
            return AnimatorController.CreateAnimatorControllerAtPath(caminho);
        }

        static AnimatorController ControladorSimples(string nome, AnimationClip clip)
        {
            AnimatorController c = NovoControlador(nome);
            c.AddMotion(clip);
            return c;
        }

        static void CriarAnimacoes()
        {
            controladores = new Dictionary<string, RuntimeAnimatorController>();

            // Gato: máquina de estados dirigida pelo inteiro "Estado" (mesma ordem do enum EstadoGato).
            string[] nomes = { "Parado", "Andando", "Correndo", "Pulando", "Caindo", "Escalando", "Dano" };
            AnimationClip[] clips =
            {
                Clip("Gato_Parado", Quadros("gato_parado"), 4f, true),
                Clip("Gato_Andando", Quadros("gato_andando"), 10f, true),
                Clip("Gato_Correndo", Quadros("gato_correndo"), 14f, true),
                Clip("Gato_Pulando", Quadros("gato_pulando"), 1f, false),
                Clip("Gato_Caindo", Quadros("gato_caindo"), 1f, false),
                Clip("Gato_Escalando", Quadros("gato_escalando"), 6f, true),
                Clip("Gato_Dano", Quadros("gato_dano"), 1f, false),
            };
            AnimatorController gato = NovoControlador("Gato");
            gato.AddParameter("Estado", AnimatorControllerParameterType.Int);
            AnimatorStateMachine sm = gato.layers[0].stateMachine;
            AnimatorState primeiro = null;
            for (int i = 0; i < nomes.Length; i++)
            {
                AnimatorState st = sm.AddState(nomes[i], new Vector3(300f, 60f * i, 0f));
                st.motion = clips[i];
                if (primeiro == null) primeiro = st;
                AnimatorStateTransition tr = sm.AddAnyStateTransition(st);
                tr.AddCondition(AnimatorConditionMode.Equals, i, "Estado");
                tr.hasExitTime = false;
                tr.hasFixedDuration = true;
                tr.duration = 0f;
                tr.canTransitionToSelf = false;
            }
            sm.defaultState = primeiro;
            controladores["Gato"] = gato;
            controladores["GatoDesfile"] = ControladorSimples("GatoDesfile", clips[2]);

            controladores["Rato"] = ControladorSimples("Rato", Clip("Rato_Correndo", Quadros("rato_correndo"), 10f, true));
            controladores["ReiRato"] = ControladorSimples("ReiRato", Clip("ReiRato_Correndo", Quadros("reirato_correndo"), 10f, true));
            controladores["Aranha"] = ControladorSimples("Aranha", Clip("Aranha_Andando", Quadros("aranha_andando"), 6f, true));
            controladores["Morcego"] = ControladorSimples("Morcego", Clip("Morcego_Voando", Quadros("morcego_voando"), 10f, true));
            controladores["Peixe"] = ControladorSimples("Peixe", Clip("Peixe_Brilho", Quadros("peixe"), 7f, true));
            controladores["Tocha"] = ControladorSimples("Tocha", Clip("Tocha_Fogo", Quadros("tocha"), 8f, true));

            AnimatorController est = NovoControlador("Estandarte");
            est.AddParameter("Aceso", AnimatorControllerParameterType.Bool);
            AnimatorStateMachine esm = est.layers[0].stateMachine;
            AnimatorState apagado = esm.AddState("Apagado", new Vector3(300f, 0f, 0f));
            apagado.motion = Clip("Estandarte_Apagado", new[] { S("estandarte_apagado") }, 1f, false);
            AnimatorState aceso = esm.AddState("Aceso", new Vector3(300f, 80f, 0f));
            aceso.motion = Clip("Estandarte_Aceso", Quadros("estandarte_aceso"), 4f, true);
            AnimatorStateTransition t2 = apagado.AddTransition(aceso);
            t2.AddCondition(AnimatorConditionMode.If, 0f, "Aceso");
            t2.hasExitTime = false;
            t2.duration = 0f;
            esm.defaultState = apagado;
            controladores["Estandarte"] = est;
        }

        // ------------------------------------------------------------------ prefabs
        static GameObject Visual(GameObject raiz, string sprite, int ordem, string controlador)
        {
            GameObject v = new GameObject("Visual");
            v.transform.SetParent(raiz.transform, false);
            SpriteRenderer sr = v.AddComponent<SpriteRenderer>();
            sr.sprite = S(sprite);
            sr.sortingOrder = ordem;
            if (materialSprite != null) sr.sharedMaterial = materialSprite;
            if (controlador != null)
            {
                Animator a = v.AddComponent<Animator>();
                a.runtimeAnimatorController = controladores[controlador];
            }
            return v;
        }

        static Rigidbody2D Corpo(GameObject go, RigidbodyType2D tipo)
        {
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = tipo;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            return rb;
        }

        static BoxCollider2D Caixa(GameObject go, Vector2 tamanho, Vector2 offset, bool gatilho)
        {
            BoxCollider2D b = go.AddComponent<BoxCollider2D>();
            b.size = tamanho;
            b.offset = offset;
            b.isTrigger = gatilho;
            return b;
        }

        static GameObject SalvarPrefab(GameObject go)
        {
            string caminho = Gerado + "/Prefabs/" + go.name + ".prefab";
            GameObject p = PrefabUtility.SaveAsPrefabAsset(go, caminho);
            UnityEngine.Object.DestroyImmediate(go);
            return p;
        }

        static void CriarPrefabs()
        {
            prefabs = new Dictionary<string, GameObject>();

            // Bigode (jogador)
            GameObject g = new GameObject("Bigode");
            Rigidbody2D rb = Corpo(g, RigidbodyType2D.Dynamic);
            rb.gravityScale = 3.5f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.sharedMaterial = semAtrito;
            BoxCollider2D bc = Caixa(g, new Vector2(0.67f, 0.62f), new Vector2(0f, -0.15f), false);
            bc.edgeRadius = 0.04f;
            bc.sharedMaterial = semAtrito;
            g.AddComponent<PlayerController>();
            g.AddComponent<PlayerHealth>();
            Visual(g, "gato_parado_0", 20, "Gato");
            prefabs["gato"] = SalvarPrefab(g);

            // Rato e Rei Rato
            for (int i = 0; i < 2; i++)
            {
                bool rei = i == 1;
                GameObject r = new GameObject(rei ? "ReiRato" : "Rato");
                Corpo(r, RigidbodyType2D.Kinematic);
                Caixa(r, new Vector2(0.75f, 0.45f), new Vector2(0f, -0.275f), true);
                Rato rato = r.AddComponent<Rato>();
                rato.reiRato = rei;
                rato.pontos = rei ? 500 : 100;
                Visual(r, rei ? "reirato_correndo_0" : "rato_correndo_0", 10, rei ? "ReiRato" : "Rato");
                if (rei) r.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
                prefabs[rei ? "reirato" : "rato"] = SalvarPrefab(r);
            }

            // Aranha
            GameObject a = new GameObject("Aranha");
            Corpo(a, RigidbodyType2D.Kinematic);
            Caixa(a, new Vector2(0.8f, 0.5f), new Vector2(0f, -0.25f), true);
            Inimigo ia = a.AddComponent<Inimigo>();
            ia.pontos = 50;
            ia.spriteDerrotado = S("aranha_esmagada");
            a.AddComponent<PatrulhaChao>();
            Visual(a, "aranha_andando_0", 10, "Aranha");
            prefabs["aranha"] = SalvarPrefab(a);

            // Morcego
            GameObject m = new GameObject("Morcego");
            Corpo(m, RigidbodyType2D.Kinematic);
            Caixa(m, new Vector2(0.7f, 0.4f), new Vector2(0f, 0.1f), true);
            Inimigo im = m.AddComponent<Inimigo>();
            im.pontos = 75;
            m.AddComponent<PatrulhaVoo>();
            Visual(m, "morcego_voando_0", 11, "Morcego");
            prefabs["morcego"] = SalvarPrefab(m);

            // Peixe e Leite
            GameObject f = new GameObject("Peixe");
            f.AddComponent<CircleCollider2D>().isTrigger = true;
            f.GetComponent<CircleCollider2D>().radius = 0.35f;
            Coletavel cf = f.AddComponent<Coletavel>();
            cf.tipo = TipoColetavel.Peixe;
            cf.pontos = 10;
            Visual(f, "peixe_0", 8, "Peixe");
            prefabs["peixe"] = SalvarPrefab(f);

            GameObject l = new GameObject("Leite");
            l.AddComponent<CircleCollider2D>().isTrigger = true;
            l.GetComponent<CircleCollider2D>().radius = 0.4f;
            Coletavel cl = l.AddComponent<Coletavel>();
            cl.tipo = TipoColetavel.Leite;
            Visual(l, "leite", 8, null);
            prefabs["leite"] = SalvarPrefab(l);

            // Espinhos
            GameObject e = new GameObject("Espinhos");
            Caixa(e, new Vector2(0.8f, 0.45f), new Vector2(0f, -0.27f), true);
            e.AddComponent<Perigo>();
            Visual(e, "espinhos", 4, null);
            prefabs["espinhos"] = SalvarPrefab(e);

            // Estandarte (checkpoint)
            GameObject k = new GameObject("Estandarte");
            Caixa(k, new Vector2(0.8f, 2f), Vector2.zero, true);
            k.AddComponent<Checkpoint>();
            Visual(k, "estandarte_apagado", 3, "Estandarte");
            prefabs["estandarte"] = SalvarPrefab(k);

            // Porta
            GameObject d = new GameObject("Porta");
            Caixa(d, new Vector2(0.6f, 1.6f), new Vector2(0f, -0.2f), true);
            Porta porta = d.AddComponent<Porta>();
            porta.spriteTrancada = S("porta_trancada");
            porta.spriteAberta = S("porta_aberta");
            Visual(d, "porta_trancada", 3, null);
            prefabs["porta"] = SalvarPrefab(d);

            // Plataforma móvel (3 tiles)
            GameObject pm = new GameObject("PlataformaMovel");
            Corpo(pm, RigidbodyType2D.Kinematic);
            Caixa(pm, new Vector2(3f, 0.375f), new Vector2(0f, 0.3125f), false);
            pm.AddComponent<PlataformaMovel>();
            Visual(pm, "plataforma_movel", 2, null);
            prefabs["plataforma"] = SalvarPrefab(pm);

            // Tocha (decoração)
            GameObject t = new GameObject("Tocha");
            Visual(t, "tocha_0", -20, "Tocha");
            prefabs["tocha"] = SalvarPrefab(t);
        }

        // ------------------------------------------------------------------ cena de fase
        static Color CorDoTema(string tema)
        {
            switch (tema)
            {
                case "salao": return new Color(0.12f, 0.1f, 0.17f);
                case "masmorra": return new Color(0.05f, 0.04f, 0.08f);
                case "torre": return new Color(0.07f, 0.08f, 0.2f);
                default: return new Color(0.56f, 0.83f, 1f);
            }
        }

        static GameObject Instanciar(string chave, Vector3 pos, Transform pai)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[chave]);
            go.transform.position = pos;
            go.transform.SetParent(pai, true);
            return go;
        }

        static Tilemap NovoTilemap(Transform grid, string nome, int ordem)
        {
            GameObject go = new GameObject(nome);
            go.transform.SetParent(grid, false);
            Tilemap tm = go.AddComponent<Tilemap>();
            TilemapRenderer tr = go.AddComponent<TilemapRenderer>();
            tr.sortingOrder = ordem;
            if (materialSprite != null) tr.sharedMaterial = materialSprite;
            return tm;
        }

        static void ColisaoComposta(Tilemap tm, bool efetor)
        {
            GameObject go = tm.gameObject;
            TilemapCollider2D tc = go.AddComponent<TilemapCollider2D>();
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Static;
            CompositeCollider2D cc = go.AddComponent<CompositeCollider2D>();
            cc.geometryType = CompositeCollider2D.GeometryType.Polygons;
#if UNITY_6000_0_OR_NEWER
            tc.compositeOperation = Collider2D.CompositeOperation.Merge;
#else
            tc.usedByComposite = true;
#endif
            if (efetor)
            {
                cc.usedByEffector = true;
                PlatformEffector2D pe = go.AddComponent<PlatformEffector2D>();
                pe.useOneWay = true;
                pe.surfaceArc = 160f;
            }
            cc.GenerateGeometry();
        }

        static string ConstruirFase(LevelData d, int indice)
        {
            Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            string tema = d.tema;

            // ---- grade e tiles
            GameObject gridGO = new GameObject("Grid");
            gridGO.AddComponent<Grid>();
            Tilemap solido = NovoTilemap(gridGO.transform, "Solido", 0);
            Tilemap tabuas = NovoTilemap(gridGO.transform, "Tabuas", 1);
            Tilemap escalaveis = NovoTilemap(gridGO.transform, "Escalaveis", -10);

            Transform objetos = new GameObject("Objetos").transform;
            Transform inimigos = new GameObject("Inimigos").transform;
            Transform ratos = new GameObject("Ratos").transform;
            Transform itens = new GameObject("Itens").transform;
            Transform dicas = new GameObject("Dicas").transform;
            Transform decoracao = new GameObject("Decoracao").transform;

            PlayerController jogador = null;
            Porta porta = null;
            int totalRatos = 0, totalPeixes = 0;
            List<Vector3> pontosPrint = new List<Vector3>();
            Vector3 posPorta = Vector3.zero;

            for (int y = 0; y < d.Altura; y++)
            {
                for (int x = 0; x < d.Largura; x++)
                {
                    char c = d.Em(x, y);
                    Vector3Int cel = d.Celula(x, y);
                    Vector3 centro = d.Centro(x, y);
                    switch (c)
                    {
                        case '#':
                            solido.SetTile(cel, tiles[tema + (d.Em(x, y - 1) == '#' ? "_terra" : "_topo")]);
                            break;
                        case '=': tabuas.SetTile(cel, tiles["tabua"]); break;
                        case 'H': escalaveis.SetTile(cel, tiles[tema + "_escalavel"]); break;
                        case '^': Instanciar("espinhos", centro, objetos); break;
                        case 'r': Instanciar("rato", centro, ratos); totalRatos++; break;
                        case 'R': Instanciar("reirato", centro + new Vector3(0f, 0.2f, 0f), ratos); totalRatos++; break;
                        case 'f': Instanciar("peixe", centro, itens); totalPeixes++; break;
                        case 'm': Instanciar("leite", centro, itens); break;
                        case 's': Instanciar("aranha", centro, inimigos); break;
                        case 'b': Instanciar("morcego", centro, inimigos); break;
                        case 'k':
                            Instanciar("estandarte", centro + new Vector3(0f, 0.5f, 0f), objetos);
                            if (pontosPrint.Count < 1) pontosPrint.Add(centro);
                            break;
                        case 'D':
                            porta = Instanciar("porta", centro + new Vector3(0f, 0.5f, 0f), objetos).GetComponent<Porta>();
                            posPorta = centro;
                            break;
                        case 'P':
                            GameObject gato = Instanciar("gato", centro, null);
                            gato.transform.SetParent(null);
                            jogador = gato.GetComponent<PlayerController>();
                            break;
                        case 'M':
                        case 'V':
                            GameObject p = Instanciar("plataforma", centro + new Vector3(1f, 0f, 0f), objetos);
                            p.GetComponent<PlataformaMovel>().deslocamento = c == 'M' ? new Vector2(4f, 0f) : new Vector2(0f, 5f);
                            break;
                        default:
                            if (c >= '1' && c <= '9')
                            {
                                string texto;
                                if (d.dicas.TryGetValue(c - '0', out texto))
                                {
                                    GameObject dica = new GameObject("Dica " + c);
                                    dica.transform.SetParent(dicas, false);
                                    dica.transform.position = centro + new Vector3(0f, 1f, 0f);
                                    Caixa(dica, new Vector2(1f, 3f), Vector2.zero, true);
                                    dica.AddComponent<DicaTrigger>().texto = texto;
                                }
                            }
                            break;
                    }
                }
            }
            if (jogador == null) throw new Exception("Fase " + (indice + 1) + " sem 'P' (início do jogador).");
            pontosPrint.Add(posPorta + new Vector3(-3f, 0f, 0f));

            ColisaoComposta(solido, false);
            ColisaoComposta(tabuas, true);
            TilemapCollider2D colEscada = escalaveis.gameObject.AddComponent<TilemapCollider2D>();
            colEscada.isTrigger = true;
            escalaveis.gameObject.AddComponent<Escalavel>();

            // ---- tochas decorativas nas paredes de dentro do castelo
            if (tema != "jardim")
            {
                for (int x = 4; x < d.Largura - 3; x += 9)
                    for (int y = 1; y < d.Altura - 3; y++)
                    {
                        bool livre = d.Em(x, y) == '.' && d.Em(x, y + 1) == '.' && d.Em(x, y + 2) == '.'
                                     && d.Em(x - 1, y) == '.' && d.Em(x + 1, y) == '.';
                        char chao = d.Em(x, y + 3);
                        if (livre && (chao == '#' || chao == '=')) Instanciar("tocha", d.Centro(x, y), decoracao);
                    }
            }

            // ---- câmera e fundos
            Rect limites = new Rect(0f, 0f, d.Largura, d.Altura);
            Vector3 posGato = jogador.transform.position;
            float meiaAltura = 7f, meiaLargura = 7f * 16f / 9f;
            Vector3 posCam = new Vector3(
                Mathf.Clamp(posGato.x, limites.xMin + meiaLargura, limites.xMax - meiaLargura),
                Mathf.Clamp(posGato.y + 1.5f, limites.yMin + meiaAltura, Mathf.Max(limites.yMin + meiaAltura, limites.yMax - meiaAltura)),
                -10f);
            Camera cam = NovaCamera(CorDoTema(tema), posCam);
            CameraFollow segue = cam.gameObject.AddComponent<CameraFollow>();
            segue.limites = limites;
            FundoLonge(cam.transform, "fundo_" + tema + "_longe");
            FundoMeio(tema, posCam);

            // ---- sistemas da fase
            Efeitos efeitos = new GameObject("Efeitos").AddComponent<Efeitos>();
            efeitos.particula = S("particula");
            efeitos.brilho = S("brilho");
            efeitos.fumaca = S("fumaca");
            efeitos.material = materialSprite;

            LevelManager lm = new GameObject("LevelManager").AddComponent<LevelManager>();
            lm.indiceFase = indice;
            lm.nomeFase = d.nome;
            lm.musica = d.musica;
            lm.velocidadeRatos = d.velocidadeRato;
            lm.totalRatos = totalRatos;
            lm.totalPeixes = totalPeixes;
            lm.jogador = jogador;
            lm.porta = porta;
            lm.cameraJogo = segue;
            lm.limites = limites;
            lm.pontosDePrint = pontosPrint.ToArray();

            ConstruirHUD();
            NovoEventSystem();

            string caminho = Cenas + "/Fase" + (indice + 1) + ".unity";
            EditorSceneManager.SaveScene(cena, caminho);
            return caminho;
        }

        static Camera NovaCamera(Color fundo, Vector3 pos)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            go.transform.position = pos;
            Camera cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 7f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = fundo;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            go.AddComponent<AudioListener>();
            return cam;
        }

        static SpriteRenderer Figura(string nome, Sprite s, Transform pai, Vector3 posLocal, int ordem, float escala)
        {
            GameObject go = new GameObject(nome);
            go.transform.SetParent(pai, false);
            go.transform.localPosition = posLocal;
            go.transform.localScale = new Vector3(escala, escala, 1f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.sortingOrder = ordem;
            if (materialSprite != null) sr.sharedMaterial = materialSprite;
            return sr;
        }

        static void FundoLonge(Transform cam, string sprite)
        {
            Figura("Fundo_Longe", S(sprite), cam, new Vector3(0f, 0f, 20f), -100, 1.2f);
        }

        static void FundoMeio(string tema, Vector3 posCam)
        {
            Sprite s = S("fundo_" + tema + "_meio");
            float largura = s.rect.width / 16f, altura = s.rect.height / 16f;
            GameObject go = new GameObject("Fundo_Meio");
            Parallax p = go.AddComponent<Parallax>();
            p.largura = largura;
            p.altura = altura;
            bool torre = tema == "torre";
            p.fatorX = torre ? 0.3f : 0.5f;
            p.fatorY = torre ? 0.3f : 0.2f;
            p.repetirY = torre;
            go.transform.position = new Vector3(posCam.x, torre ? posCam.y : 1.5f + altura / 2f, 10f);
            int linhas = torre ? 1 : 0;
            for (int ix = -1; ix <= 1; ix++)
                for (int iy = -linhas; iy <= linhas; iy++)
                    Figura("Copia", s, go.transform, new Vector3(ix * largura, iy * altura, 0f), -90, 1f);
        }

        // ------------------------------------------------------------------ UI (helpers)
        static RectTransform NovoUI(string nome, Transform pai)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform));
            go.transform.SetParent(pai, false);
            return go.GetComponent<RectTransform>();
        }

        static RectTransform Posicionar(RectTransform rt, Vector2 ancora, Vector2 pivo, Vector2 pos, Vector2 tamanho)
        {
            rt.anchorMin = ancora;
            rt.anchorMax = ancora;
            rt.pivot = pivo;
            rt.anchoredPosition = pos;
            rt.sizeDelta = tamanho;
            return rt;
        }

        static RectTransform Esticar(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        static Text Texto(Transform pai, string nome, string conteudo, Font fonte, int tamanho, Color cor, TextAnchor alinhamento)
        {
            RectTransform rt = NovoUI(nome, pai);
            Text t = rt.gameObject.AddComponent<Text>();
            t.font = fonte;
            t.fontSize = tamanho;
            t.color = cor;
            t.alignment = alinhamento;
            t.text = conteudo;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.lineSpacing = 1.15f;
            Shadow sh = rt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.85f);
            sh.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        static Image Imagem(Transform pai, string nome, Sprite s, Color cor)
        {
            RectTransform rt = NovoUI(nome, pai);
            Image i = rt.gameObject.AddComponent<Image>();
            i.sprite = s;
            i.color = cor;
            i.preserveAspect = s != null;
            i.raycastTarget = false;
            return i;
        }

        static Button Botao(Transform pai, string rotulo, Vector2 pos, Vector2 tamanho)
        {
            RectTransform rt = Posicionar(NovoUI("Botao " + rotulo, pai), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, tamanho);
            Image fundo = rt.gameObject.AddComponent<Image>();
            fundo.color = Color.white;
            Button b = rt.gameObject.AddComponent<Button>();
            ColorBlock cores = b.colors;
            cores.normalColor = BotaoNormal;
            cores.highlightedColor = BotaoRealce;
            cores.selectedColor = BotaoRealce;
            cores.pressedColor = new Color(0.15f, 0.1f, 0.3f, 1f);
            cores.colorMultiplier = 1f;
            cores.fadeDuration = 0.08f;
            b.colors = cores;
            b.targetGraphic = fundo;
            Outline borda = rt.gameObject.AddComponent<Outline>();
            borda.effectColor = new Color(0f, 0f, 0f, 0.9f);
            borda.effectDistance = new Vector2(3f, -3f);
            Text t = Texto(rt, "Rotulo", rotulo, fonteTitulo, 16, Color.white, TextAnchor.MiddleCenter);
            Esticar(t.rectTransform);
            return b;
        }

        static RectTransform Painel(Transform pai, string nome, Vector2 tamanho, bool cobrirTela)
        {
            RectTransform raiz = Esticar(NovoUI(nome, pai));
            if (cobrirTela)
            {
                Image escurecer = raiz.gameObject.AddComponent<Image>();
                escurecer.color = new Color(0f, 0f, 0f, 0.6f);
            }
            RectTransform caixa = Posicionar(NovoUI("Caixa", raiz), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, tamanho);
            Image img = caixa.gameObject.AddComponent<Image>();
            img.color = FundoPainel;
            Outline o = caixa.gameObject.AddComponent<Outline>();
            o.effectColor = Dourado;
            o.effectDistance = new Vector2(3f, -3f);
            return caixa;
        }

        static Canvas NovoCanvas(string nome)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform));
            Canvas c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 10;
            CanvasScaler cs = go.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1280f, 720f);
            cs.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return c;
        }

        static void NovoEventSystem()
        {
            GameObject go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            UnityEngine.InputSystem.UI.InputSystemUIInputModule modulo = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            modulo.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        // ------------------------------------------------------------------ HUD da fase
        static void ConstruirHUD()
        {
            Canvas canvas = NovoCanvas("HUD");
            Transform raiz = canvas.transform;
            HUD hud = canvas.gameObject.AddComponent<HUD>();
            hud.fonte = fonteTitulo;
            hud.coracaoCheio = S("ui_coracao");
            hud.coracaoVazio = S("ui_coracao_vazio");

            Vector2 topoEsq = new Vector2(0f, 1f), topoDir = new Vector2(1f, 1f), centro = new Vector2(0.5f, 0.5f);

            // corações
            RectTransform gc = Posicionar(NovoUI("Coracoes", raiz), topoEsq, centro, new Vector2(16f + 54f, -12f - 16f), new Vector2(108f, 32f));
            hud.grupoCoracoes = gc;
            hud.coracoes = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                Image c = Imagem(gc, "Coracao" + i, S("ui_coracao"), Color.white);
                Posicionar(c.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(i * 38f, 0f), new Vector2(32f, 32f));
                hud.coracoes[i] = c;
            }
            // vidas
            RectTransform gv = Posicionar(NovoUI("Vidas", raiz), topoEsq, centro, new Vector2(16f + 60f, -54f - 14f), new Vector2(120f, 28f));
            hud.grupoVidas = gv;
            Image cabeca = Imagem(gv, "IconeGato", S("ui_gato"), Color.white);
            Posicionar(cabeca.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(40f, 24f));
            hud.txtVidas = Texto(gv, "TxtVidas", "x7", fonteTitulo, 18, Color.white, TextAnchor.MiddleLeft);
            Posicionar(hud.txtVidas.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(48f, 0f), new Vector2(80f, 28f));

            // pontos
            RectTransform gp = Posicionar(NovoUI("Pontos", raiz), topoDir, centro, new Vector2(-16f - 130f, -12f - 16f), new Vector2(260f, 32f));
            hud.grupoPontos = gp;
            Text rotulo = Texto(gp, "Rotulo", "PONTOS", fonteTitulo, 12, Dourado, TextAnchor.MiddleLeft);
            Esticar(rotulo.rectTransform);
            hud.txtPontos = Texto(gp, "TxtPontos", "000000", fonteTitulo, 20, Color.white, TextAnchor.MiddleRight);
            Esticar(hud.txtPontos.rectTransform);

            // ratos e peixes
            hud.grupoRatos = Contador(raiz, "Ratos", "ui_rato", new Vector2(-16f - 80f, -52f - 14f), out hud.txtRatos);
            hud.grupoPeixes = Contador(raiz, "Peixes", "ui_peixe", new Vector2(-16f - 80f, -86f - 14f), out hud.txtPeixes);

            // título da fase
            RectTransform tit = Posicionar(NovoUI("Titulo", raiz), centro, centro, new Vector2(0f, 150f), new Vector2(1100f, 140f));
            hud.grupoTitulo = tit.gameObject.AddComponent<CanvasGroup>();
            hud.grupoTitulo.blocksRaycasts = false;
            hud.txtTitulo = Texto(tit, "TxtTitulo", "FASE 1", fonteTitulo, 36, Dourado, TextAnchor.UpperCenter);
            Posicionar(hud.txtTitulo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1100f, 50f));
            hud.txtSubtitulo = Texto(tit, "TxtSubtitulo", "", fonteTexto, 34, Color.white, TextAnchor.UpperCenter);
            Posicionar(hud.txtSubtitulo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(1100f, 50f));

            // caixa de dicas
            RectTransform dica = Posicionar(NovoUI("CaixaDica", raiz), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(980f, 76f));
            Image fd = dica.gameObject.AddComponent<Image>();
            fd.color = FundoPainel;
            fd.raycastTarget = false;
            Outline od = dica.gameObject.AddComponent<Outline>();
            od.effectColor = Dourado;
            od.effectDistance = new Vector2(2f, -2f);
            hud.caixaDica = dica.gameObject;
            hud.txtDica = Texto(dica, "TxtDica", "", fonteTexto, 26, Color.white, TextAnchor.MiddleCenter);
            Esticar(hud.txtDica.rectTransform);
            hud.txtDica.rectTransform.offsetMin = new Vector2(16f, 6f);
            hud.txtDica.rectTransform.offsetMax = new Vector2(-16f, -6f);

            hud.camadaFlutuante = Esticar(NovoUI("TextosFlutuantes", raiz));

            // pausa
            RectTransform pausa = Painel(raiz, "PainelPausa", new Vector2(560f, 470f), true);
            hud.painelPausa = pausa.parent.gameObject;
            Text tp = Texto(pausa, "Titulo", "PAUSADO", fonteTitulo, 30, Dourado, TextAnchor.MiddleCenter);
            Posicionar(tp.rectTransform, centro, centro, new Vector2(0f, 180f), new Vector2(520f, 50f));
            hud.btnContinuar = Botao(pausa, "CONTINUAR", new Vector2(0f, 90f), new Vector2(380f, 56f));
            hud.btnReiniciar = Botao(pausa, "REINICIAR FASE", new Vector2(0f, 20f), new Vector2(380f, 56f));
            hud.btnMenuPausa = Botao(pausa, "MENU PRINCIPAL", new Vector2(0f, -50f), new Vector2(380f, 56f));
            Text ctrl = Texto(pausa, "Controles", "A/D andar • SHIFT correr • ESPAÇO pular\nW/S escalar • S + ESPAÇO desce da tábua • M música", fonteTexto, 20, new Color(0.85f, 0.85f, 0.95f), TextAnchor.MiddleCenter);
            Posicionar(ctrl.rectTransform, centro, centro, new Vector2(0f, -150f), new Vector2(520f, 80f));

            // fim de jogo
            RectTransform fim = Painel(raiz, "PainelFimDeJogo", new Vector2(600f, 440f), true);
            hud.painelFimDeJogo = fim.parent.gameObject;
            Text tf = Texto(fim, "Titulo", "FIM DE JOGO", fonteTitulo, 32, new Color(1f, 0.4f, 0.4f), TextAnchor.MiddleCenter);
            Posicionar(tf.rectTransform, centro, centro, new Vector2(0f, 165f), new Vector2(560f, 50f));
            hud.txtFimDeJogo = Texto(fim, "Texto", "", fonteTexto, 28, Color.white, TextAnchor.MiddleCenter);
            Posicionar(hud.txtFimDeJogo.rectTransform, centro, centro, new Vector2(0f, 45f), new Vector2(540f, 160f));
            hud.btnTentarDeNovo = Botao(fim, "TENTAR DE NOVO", new Vector2(0f, -90f), new Vector2(400f, 56f));
            hud.btnMenuFim = Botao(fim, "MENU PRINCIPAL", new Vector2(0f, -160f), new Vector2(400f, 56f));

            // fase concluída
            RectTransform ok = Painel(raiz, "PainelConcluida", new Vector2(620f, 470f), true);
            hud.painelConcluida = ok.parent.gameObject;
            Text to = Texto(ok, "Titulo", "FASE CONCLUÍDA!", fonteTitulo, 30, Dourado, TextAnchor.MiddleCenter);
            Posicionar(to.rectTransform, centro, centro, new Vector2(0f, 180f), new Vector2(600f, 50f));
            hud.txtConcluida = Texto(ok, "Texto", "", fonteTexto, 28, Color.white, TextAnchor.MiddleCenter);
            Posicionar(hud.txtConcluida.rectTransform, centro, centro, new Vector2(0f, 30f), new Vector2(560f, 230f));
            hud.btnAvancar = Botao(ok, "CONTINUAR (ENTER)", new Vector2(0f, -170f), new Vector2(440f, 56f));
        }

        static RectTransform Contador(Transform raiz, string nome, string icone, Vector2 pos, out Text txt)
        {
            RectTransform g = Posicionar(NovoUI(nome, raiz), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), pos, new Vector2(160f, 28f));
            Image i = Imagem(g, "Icone", S(icone), Color.white);
            Posicionar(i.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(40f, 32f));
            txt = Texto(g, "Txt", "0/0", fonteTitulo, 18, Color.white, TextAnchor.MiddleRight);
            Esticar(txt.rectTransform);
            return g;
        }

        // ------------------------------------------------------------------ menu principal
        static string ConstruirMenu()
        {
            Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera cam = NovaCamera(CorDoTema("jardim"), new Vector3(0f, 0f, -10f));
            Figura("Fundo", S("fundo_menu"), cam.transform, new Vector3(0f, 0f, 20f), -100, 1.2f);

            // desfile: o gato correndo atrás de um rato
            GameObject desfile = new GameObject("Desfile");
            desfile.transform.position = new Vector3(-14f, -5.9f, 0f);
            desfile.AddComponent<DesfileMenu>().velocidade = 3.2f;
            SpriteRenderer gato = Figura("Gato", S("gato_correndo_0"), desfile.transform, Vector3.zero, 20, 2f);
            gato.gameObject.AddComponent<Animator>().runtimeAnimatorController = controladores["GatoDesfile"];
            SpriteRenderer rato = Figura("Rato", S("rato_correndo_0"), desfile.transform, new Vector3(3.5f, -0.1f, 0f), 20, 2f);
            rato.gameObject.AddComponent<Animator>().runtimeAnimatorController = controladores["Rato"];

            Canvas canvas = NovoCanvas("Menu");
            Transform raiz = canvas.transform;
            MenuPrincipal menu = canvas.gameObject.AddComponent<MenuPrincipal>();
            Vector2 c = new Vector2(0.5f, 0.5f);

            RectTransform principal = Esticar(NovoUI("PainelPrincipal", raiz));
            menu.painelPrincipal = principal.gameObject;
            Text titulo = Texto(principal, "Titulo", "BIGODE", fonteTitulo, 72, Dourado, TextAnchor.MiddleCenter);
            Posicionar(titulo.rectTransform, new Vector2(0.5f, 1f), c, new Vector2(0f, -110f), new Vector2(1000f, 90f));
            Outline ot = titulo.gameObject.AddComponent<Outline>();
            ot.effectColor = new Color(0.2f, 0.1f, 0.25f);
            ot.effectDistance = new Vector2(4f, -4f);
            Text sub = Texto(principal, "Subtitulo", "e o Castelo dos Ratos", fonteTexto, 40, Color.white, TextAnchor.MiddleCenter);
            Posicionar(sub.rectTransform, new Vector2(0.5f, 1f), c, new Vector2(0f, -185f), new Vector2(1000f, 60f));
            menu.btnJogar = Botao(principal, "JOGAR", new Vector2(0f, 30f), new Vector2(340f, 58f));
            menu.btnComoJogar = Botao(principal, "COMO JOGAR", new Vector2(0f, -40f), new Vector2(340f, 58f));
            menu.btnCreditos = Botao(principal, "CRÉDITOS", new Vector2(0f, -110f), new Vector2(340f, 58f));
            menu.btnSair = Botao(principal, "SAIR", new Vector2(0f, -180f), new Vector2(340f, 58f));
            menu.txtRecorde = Texto(principal, "Recorde", "", fonteTitulo, 14, Dourado, TextAnchor.LowerRight);
            Posicionar(menu.txtRecorde.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-16f, 14f), new Vector2(400f, 30f));

            RectTransform como = Painel(raiz, "PainelComoJogar", new Vector2(1060f, 620f), false);
            menu.painelComoJogar = como.parent.gameObject;
            Text tc = Texto(como, "Titulo", "COMO JOGAR", fonteTitulo, 26, Dourado, TextAnchor.MiddleCenter);
            Posicionar(tc.rectTransform, c, c, new Vector2(0f, 265f), new Vector2(1000f, 40f));
            Text corpo = Texto(como, "Texto",
                "Numa noite de lua cheia, o REI RATO invadiu o Castelo de Pedravelha e seus súditos se espalharam do jardim até a torre mais alta. "
                + "Bigode, o gato guardião da Rainha, precisa caçar todos eles!\n\n"
                + "OBJETIVO: pegue TODOS os ratos de cada fase para destrancar a porta de saída. Na torre, capture o Rei Rato.\n\n"
                + "A / D ou SETAS — andar          SHIFT — correr (os ratos rápidos exigem!)\n"
                + "ESPAÇO — pular (segure para ir mais alto)          W / S — escalar vinhas, cordas e tapeçarias\n"
                + "S + ESPAÇO — descer de uma tábua          ESC — pausa          M — música\n\n"
                + "Pule em cima de aranhas e morcegos para derrotá-los. Fuja dos espinhos. Peixes dão pontos, "
                + "o leite recupera um coração e os estandartes salvam seu progresso. Pegue todos os peixes de uma fase para ganhar uma vida extra!",
                fonteTexto, 23, Color.white, TextAnchor.UpperLeft);
            Posicionar(corpo.rectTransform, c, c, new Vector2(0f, 10f), new Vector2(980f, 440f));
            menu.btnVoltarComoJogar = Botao(como, "VOLTAR", new Vector2(0f, -260f), new Vector2(260f, 52f));

            RectTransform cred = Painel(raiz, "PainelCreditos", new Vector2(900f, 560f), false);
            menu.painelCreditos = cred.parent.gameObject;
            Text tcr = Texto(cred, "Titulo", "CRÉDITOS", fonteTitulo, 26, Dourado, TextAnchor.MiddleCenter);
            Posicionar(tcr.rectTransform, c, c, new Vector2(0f, 235f), new Vector2(860f, 40f));
            Text corpoCred = Texto(cred, "Texto",
                "BIGODE E O CASTELO DOS RATOS\nDesenvolvido por André Vitor de Oliveira Cirino (RA 119010)\nDisciplina de Game Development — Prof. Vitor Vieira\n\n"
                + "Personagens, cenários, interface, trilha sonora e efeitos sonoros: originais, criados para este projeto.\n\n"
                + "Fontes (SIL Open Font License 1.1):\nPress Start 2P — CodeMan38\nPixelify Sans — Stefie Justprince\n\n"
                + "Obrigado por jogar!",
                fonteTexto, 24, Color.white, TextAnchor.UpperCenter);
            Posicionar(corpoCred.rectTransform, c, c, new Vector2(0f, 0f), new Vector2(820f, 380f));
            menu.btnVoltarCreditos = Botao(cred, "VOLTAR", new Vector2(0f, -230f), new Vector2(260f, 52f));

            NovoEventSystem();
            string caminho = Cenas + "/Menu.unity";
            EditorSceneManager.SaveScene(cena, caminho);
            return caminho;
        }

        // ------------------------------------------------------------------ tela final
        static string ConstruirFinal()
        {
            Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera cam = NovaCamera(CorDoTema("torre"), new Vector3(0f, 0f, -10f));
            Figura("Fundo", S("fundo_torre_longe"), cam.transform, new Vector3(0f, 0f, 20f), -100, 1.2f);
            SpriteRenderer gato = Figura("Bigode", S("gato_parado_0"), null, new Vector3(-2.5f, -4.6f, 0f), 20, 3f);
            gato.gameObject.AddComponent<Animator>().runtimeAnimatorController = controladores["Gato"];
            SpriteRenderer coroa = Figura("Coroa do Rei Rato", S("reirato_correndo_0"), null, new Vector3(2.5f, -4.9f, 0f), 20, 2.4f);
            coroa.flipX = true;
            coroa.color = new Color(1f, 1f, 1f, 0.95f);

            Canvas canvas = NovoCanvas("Final");
            Transform raiz = canvas.transform;
            TelaFinal tela = canvas.gameObject.AddComponent<TelaFinal>();
            Vector2 c = new Vector2(0.5f, 0.5f);
            Text t = Texto(raiz, "Titulo", "VITÓRIA!", fonteTitulo, 56, Dourado, TextAnchor.MiddleCenter);
            Posicionar(t.rectTransform, new Vector2(0.5f, 1f), c, new Vector2(0f, -90f), new Vector2(1100f, 80f));
            Text historia = Texto(raiz, "Historia",
                "O Rei Rato foi capturado e o castelo voltou a ficar em paz.\nA Rainha nomeou Bigode Cavaleiro Real dos Bigodes — e ele ganhou um peixe de ouro.",
                fonteTexto, 28, Color.white, TextAnchor.MiddleCenter);
            Posicionar(historia.rectTransform, new Vector2(0.5f, 1f), c, new Vector2(0f, -190f), new Vector2(1100f, 90f));
            tela.txtPontos = Texto(raiz, "Pontos", "", fonteTitulo, 20, Color.white, TextAnchor.MiddleCenter);
            Posicionar(tela.txtPontos.rectTransform, c, c, new Vector2(0f, 20f), new Vector2(1000f, 120f));
            tela.btnMenu = Botao(raiz, "MENU PRINCIPAL", new Vector2(0f, -90f), new Vector2(400f, 58f));

            NovoEventSystem();
            string caminho = Cenas + "/Final.unity";
            EditorSceneManager.SaveScene(cena, caminho);
            return caminho;
        }

        // ------------------------------------------------------------------ exportação
        static string PastaBuild()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Build"));
        }

        static string Exportar()
        {
            List<string> cenas = new List<string>();
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes) if (s.enabled) cenas.Add(s.path);
            if (cenas.Count == 0) { Debug.LogError("[Bigode] Nenhuma cena no Build. Rode 'Bigode/1 - Construir cenas' primeiro."); return null; }

            BuildTarget alvo;
            string arquivo, sufixo;
            if (Application.platform == RuntimePlatform.OSXEditor) { alvo = BuildTarget.StandaloneOSX; arquivo = NomeExecutavel + ".app"; sufixo = "Mac"; }
            else if (Application.platform == RuntimePlatform.LinuxEditor) { alvo = BuildTarget.StandaloneLinux64; arquivo = NomeExecutavel + ".x86_64"; sufixo = "Linux"; }
            else { alvo = BuildTarget.StandaloneWindows64; arquivo = NomeExecutavel + ".exe"; sufixo = "Windows"; }

            string pastaJogo = Path.Combine(PastaBuild(), NomeExecutavel);
            if (Directory.Exists(pastaJogo)) Directory.Delete(pastaJogo, true);
            Directory.CreateDirectory(pastaJogo);

            BuildPlayerOptions op = new BuildPlayerOptions();
            op.scenes = cenas.ToArray();
            op.locationPathName = Path.Combine(pastaJogo, arquivo);
            op.target = alvo;
            op.options = BuildOptions.None;
            BuildReport rel = BuildPipeline.BuildPlayer(op);
            if (rel.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("[Bigode] O build falhou (" + rel.summary.result + "). Veja o Console. Se faltar o módulo da plataforma, instale-o pelo Unity Hub.");
                return null;
            }
            foreach (string sobra in Directory.GetDirectories(pastaJogo, "*DoNotShip*")) Directory.Delete(sobra, true);

            string zip = Path.Combine(PastaBuild(), NomeExecutavel + "_" + sufixo + ".zip");
            if (Compactar(pastaJogo, zip)) Debug.Log("[Bigode] Executável pronto: " + op.locationPathName + "\n.zip para entrega: " + zip);
            else Debug.LogWarning("[Bigode] Executável pronto em " + pastaJogo + " (não consegui gerar o .zip automaticamente — compacte a pasta manualmente).");
            return pastaJogo;
        }

        static bool Compactar(string pasta, string zip)
        {
            try
            {
                if (File.Exists(zip)) File.Delete(zip);
                string[] candidatos =
                {
                    "System.IO.Compression.ZipFile, System.IO.Compression.ZipFile",
                    "System.IO.Compression.ZipFile, System.IO.Compression.FileSystem",
                    "System.IO.Compression.ZipFile, netstandard",
                };
                foreach (string nome in candidatos)
                {
                    Type t = Type.GetType(nome);
                    if (t == null) continue;
                    System.Reflection.MethodInfo m = t.GetMethod("CreateFromDirectory", new[] { typeof(string), typeof(string) });
                    if (m == null) continue;
                    m.Invoke(null, new object[] { pasta, zip });
                    return File.Exists(zip);
                }
                if (Application.platform == RuntimePlatform.WindowsEditor)
                {
                    System.Diagnostics.ProcessStartInfo ps = new System.Diagnostics.ProcessStartInfo("powershell",
                        "-NoProfile -Command \"Compress-Archive -Path '" + pasta + "\\*' -DestinationPath '" + zip + "' -Force\"");
                    ps.UseShellExecute = false;
                    ps.CreateNoWindow = true;
                    System.Diagnostics.Process p = System.Diagnostics.Process.Start(ps);
                    p.WaitForExit(120000);
                    return File.Exists(zip);
                }
            }
            catch (Exception e) { Debug.LogWarning("[Bigode] Erro ao compactar: " + e.Message); }
            return false;
        }

        static void TirarPrints(string pastaJogo)
        {
            string pastaPrints = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Prints"));
            string exe = null;
            if (Application.platform == RuntimePlatform.WindowsEditor) exe = Path.Combine(pastaJogo, NomeExecutavel + ".exe");
            else if (Application.platform == RuntimePlatform.LinuxEditor) exe = Path.Combine(pastaJogo, NomeExecutavel + ".x86_64");
            else if (Application.platform == RuntimePlatform.OSXEditor) exe = Path.Combine(pastaJogo, NomeExecutavel + ".app/Contents/MacOS/" + NomeProduto);
            if (exe == null || !File.Exists(exe)) { Debug.LogWarning("[Bigode] Executável não encontrado para tirar prints."); return; }
            try
            {
                System.Diagnostics.Process.Start(exe, "-prints \"" + pastaPrints + "\"");
                Debug.Log("[Bigode] O jogo vai abrir sozinho por ~30 s e salvar os prints em " + pastaPrints);
            }
            catch (Exception e) { Debug.LogWarning("[Bigode] Não consegui abrir o jogo para os prints: " + e.Message); }
        }
    }
}
