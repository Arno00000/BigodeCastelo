using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Bigode
{
    /// <summary>
    /// Camada única de entrada do jogo. Funciona tanto com o Input System novo
    /// (padrão nos projetos Unity 6) quanto com o Input Manager antigo, então o
    /// resto do código nunca precisa saber qual dos dois está ativo.
    /// Teclado: A/D ou setas = andar | W/S ou setas = escalar | ESPAÇO = pular
    /// SHIFT = correr | ESC/P = pausa | M = liga/desliga música.
    /// Controle: analógico/direcional, A = pular, X ou RB = correr, START = pausa.
    /// </summary>
    public static class GameInput
    {
        const float ZonaMorta = 0.4f;

        public static float Horizontal()
        {
            float x = 0f;
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
            }
            Gamepad g = Gamepad.current;
            if (g != null && Mathf.Abs(x) < 0.01f)
            {
                float s = g.leftStick.ReadValue().x;
                if (g.dpad.left.isPressed) s = -1f;
                if (g.dpad.right.isPressed) s = 1f;
                if (Mathf.Abs(s) > ZonaMorta) x = Mathf.Sign(s);
            }
#else
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;
            if (Mathf.Abs(x) < 0.01f)
            {
                float s = Input.GetAxisRaw("Horizontal");
                if (Mathf.Abs(s) > ZonaMorta) x = Mathf.Sign(s);
            }
#endif
            return x;
        }

        public static float Vertical()
        {
            float y = 0f;
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.sKey.isPressed || k.downArrowKey.isPressed) y -= 1f;
                if (k.wKey.isPressed || k.upArrowKey.isPressed) y += 1f;
            }
            Gamepad g = Gamepad.current;
            if (g != null && Mathf.Abs(y) < 0.01f)
            {
                float s = g.leftStick.ReadValue().y;
                if (g.dpad.down.isPressed) s = -1f;
                if (g.dpad.up.isPressed) s = 1f;
                if (Mathf.Abs(s) > ZonaMorta) y = Mathf.Sign(s);
            }
#else
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y += 1f;
            if (Mathf.Abs(y) < 0.01f)
            {
                float s = Input.GetAxisRaw("Vertical");
                if (Mathf.Abs(s) > ZonaMorta) y = Mathf.Sign(s);
            }
#endif
            return y;
        }

        public static bool PuloPressionado()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            return (k != null && (k.spaceKey.wasPressedThisFrame || k.kKey.wasPressedThisFrame || k.zKey.wasPressedThisFrame))
                || (g != null && g.buttonSouth.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.Z)
                || Input.GetKeyDown(KeyCode.JoystickButton0);
#endif
        }

        public static bool PuloSegurado()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            return (k != null && (k.spaceKey.isPressed || k.kKey.isPressed || k.zKey.isPressed))
                || (g != null && g.buttonSouth.isPressed);
#else
            return Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.K) || Input.GetKey(KeyCode.Z)
                || Input.GetKey(KeyCode.JoystickButton0);
#endif
        }

        public static bool Correr()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            return (k != null && (k.leftShiftKey.isPressed || k.rightShiftKey.isPressed || k.jKey.isPressed || k.xKey.isPressed))
                || (g != null && (g.buttonWest.isPressed || g.rightShoulder.isPressed || g.rightTrigger.isPressed));
#else
            return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.J)
                || Input.GetKey(KeyCode.X) || Input.GetKey(KeyCode.JoystickButton2) || Input.GetKey(KeyCode.JoystickButton5);
#endif
        }

        public static bool PausaPressionada()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            return (k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame))
                || (g != null && g.startButton.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.JoystickButton7);
#endif
        }

        public static bool ConfirmarPressionado()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            return (k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame))
                || (g != null && g.buttonSouth.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.JoystickButton0);
#endif
        }

        public static bool MutarPressionado()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            return k != null && k.mKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.M);
#endif
        }
    }
}
