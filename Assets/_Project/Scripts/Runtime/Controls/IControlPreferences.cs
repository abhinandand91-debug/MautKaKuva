using System;

namespace MautKaKuva.Controls
{
    public interface IControlPreferences
    {
        SteeringMode Mode { get; }
        float AssistStrength { get; }
        bool AimAssist { get; }
        bool LeftHanded { get; }
        bool HapticsEnabled { get; }

        event Action Changed;
    }
}
