using System;
using NeonCaliber.Core;

namespace NeonCaliber.Upgrades
{
    /// <summary>Combat moments a perk can react to.</summary>
    public enum PerkTrigger
    {
        ReloadStarted,
        ReloadFinished
    }

    /// <summary>Subscribes a callback to the CombatEvents event matching a PerkTrigger.</summary>
    public static class PerkTriggers
    {
        public static void Subscribe(PerkTrigger trigger, Action callback, ref Action<float> startedHandler, ref Action finishedHandler)
        {
            switch (trigger)
            {
                case PerkTrigger.ReloadStarted:
                    startedHandler = _ => callback();
                    CombatEvents.ReloadStarted += startedHandler;
                    break;
                case PerkTrigger.ReloadFinished:
                    finishedHandler = callback;
                    CombatEvents.ReloadFinished += finishedHandler;
                    break;
            }
        }

        public static void Unsubscribe(ref Action<float> startedHandler, ref Action finishedHandler)
        {
            if (startedHandler != null) CombatEvents.ReloadStarted -= startedHandler;
            if (finishedHandler != null) CombatEvents.ReloadFinished -= finishedHandler;
            startedHandler = null;
            finishedHandler = null;
        }
    }
}
