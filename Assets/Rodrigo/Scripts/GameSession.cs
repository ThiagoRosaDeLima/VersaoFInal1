using System.Collections.Generic;
using UnityEngine.InputSystem;

public static class GameSession
{
    public struct PlayerSlot
    {
        public string scheme;          // "Keyboard&Mouse" ou "Gamepad"
        public InputDevice[] devices;  // dispositivos que esse jogador usa
        public string label;           // texto mostrado na tela de seleção
    }

    public static readonly List<PlayerSlot> Players = new List<PlayerSlot>();
    public static int Count => Players.Count;

    public static PlayerSlot KeyboardSlot()
    {
        var devices = Mouse.current != null
            ? new InputDevice[] { Keyboard.current, Mouse.current }
            : new InputDevice[] { Keyboard.current };
        return new PlayerSlot { scheme = "Keyboard&Mouse", devices = devices, label = "TECLADO E MOUSE" };
    }

    public static PlayerSlot GamepadSlot(Gamepad pad)
    {
        int number = 1;
        for (int i = 0; i < Gamepad.all.Count; i++)
            if (Gamepad.all[i] == pad) number = i + 1;

        return new PlayerSlot { scheme = "Gamepad", devices = new InputDevice[] { pad }, label = "CONTROLE " + number };
    }

    // Se a cena do jogo foi aberta direto (sem passar pela seleção), joga sozinho com o que houver
    public static void EnsureDefaults()
    {
        Players.RemoveAll(slot => !IsConnected(slot));
        if (Players.Count > 0) return;

        if (Keyboard.current != null) Players.Add(KeyboardSlot());
        else if (Gamepad.all.Count > 0) Players.Add(GamepadSlot(Gamepad.all[0]));
    }

    static bool IsConnected(PlayerSlot slot)
    {
        if (slot.devices == null) return false;
        foreach (var device in slot.devices)
            if (device == null || !device.added) return false;
        return true;
    }
}