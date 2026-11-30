namespace MautKaKuva.Simulation
{
    public struct CarInput
    {
        public float Steer;
        public float Throttle;
        public bool Slot0;
        public bool Slot1;
        public bool HasAim;
        public int AimTargetId;

        public void SetSlot(int slotIndex, bool held)
        {
            if (slotIndex == 0)
            {
                Slot0 = held;
            }
            else
            {
                Slot1 = held;
            }
        }

        public bool IsSlotHeld(int slotIndex)
        {
            if (slotIndex == 0)
            {
                return Slot0;
            }

            return Slot1;
        }
    }
}
