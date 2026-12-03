using UnityEngine;
using UnityEngine.InputSystem;

namespace MUUKIA
{
    /// <summary>
    /// Fachada central del New Input System (cero Input.GetKey / Input.GetAxis en runtime).
    /// Lee InputActionAsset cuando está asignado y respeta dispositivos Keyboard / Mouse / Gamepad directamente.
    /// </summary>
    public static class MUUKIAInput
    {
        public static Vector2 GetMoveVector()
        {
            Vector2 v = Vector2.zero;
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v.x += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v.y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v.y += 1f;
            }
            Gamepad pad = Gamepad.current;
            if (pad != null && v.sqrMagnitude < 0.01f)
            {
                Vector2 stick = pad.leftStick.ReadValue();
                if (stick.sqrMagnitude > 0.01f) v = stick;
            }
            return Vector2.ClampMagnitude(v, 1f);
        }

        public static Vector2 GetLookDelta()
        {
            Vector2 delta = Vector2.zero;
            Mouse m = Mouse.current;
            if (m != null)
            {
                delta += m.delta.ReadValue() * 0.08f;
            }
            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 rs = pad.rightStick.ReadValue();
                if (rs.sqrMagnitude > 0.01f) delta += rs * (140f * Time.deltaTime);
            }
            return delta;
        }

        public static bool IsSprintPressed()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.leftShiftKey.isPressed) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && (pad.leftStickButton.isPressed || pad.leftShoulder.isPressed);
        }

        public static bool WasCrouchPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.leftCtrlKey.wasPressedThisFrame) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.buttonEast.wasPressedThisFrame;
        }

        public static bool WasCrawlPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && (kb.xKey.wasPressedThisFrame || kb.leftAltKey.wasPressedThisFrame)) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.dpad.down.wasPressedThisFrame;
        }

        public static bool WasUnstuckRespawnPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && kb.f8Key.wasPressedThisFrame;
        }

        public static bool WasJumpPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.spaceKey.wasPressedThisFrame) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.buttonSouth.wasPressedThisFrame;
        }

        public static bool WasInteractPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.eKey.wasPressedThisFrame) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.buttonWest.wasPressedThisFrame;
        }

        public static bool IsInteractHeld()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.eKey.isPressed) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.buttonWest.isPressed;
        }

        public static bool WasReloadBatteryPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.bKey.wasPressedThisFrame) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.dpad.up.wasPressedThisFrame;
        }

        public static bool WasCameraPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.cKey.wasPressedThisFrame) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.buttonNorth.wasPressedThisFrame;
        }

        public static bool WasNightVisionPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.fKey.wasPressedThisFrame) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.rightShoulder.wasPressedThisFrame;
        }

        public static bool WasRecordPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && kb.rKey.wasPressedThisFrame;
        }

        public static float GetZoomDelta()
        {
            float z = 0f;
            Mouse m = Mouse.current;
            if (m != null) z += m.scroll.ReadValue().y * 0.08f;

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.equalsKey.isPressed || kb.numpadPlusKey.isPressed) z += 0.65f * Time.deltaTime * 2f;
                if (kb.minusKey.isPressed || kb.numpadMinusKey.isPressed) z -= 0.65f * Time.deltaTime * 2f;
            }
            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                z += (pad.rightTrigger.ReadValue() - pad.leftTrigger.ReadValue()) * 0.8f * Time.deltaTime * 2f;
            }
            return z;
        }

        public static bool WasBandagePressedThisFrame() => Keyboard.current != null && Keyboard.current.digit1Key.wasPressedThisFrame;
        public static bool WasDrinkPressedThisFrame() => Keyboard.current != null && Keyboard.current.digit2Key.wasPressedThisFrame;

        public static bool WasPrimaryMousePressedThisFrame()
        {
            Mouse m = Mouse.current;
            return m != null && m.leftButton.wasPressedThisFrame;
        }

        public static bool WasCloseOrBackPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && (kb.eKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && pad.buttonEast.wasPressedThisFrame;
        }
    }
}
