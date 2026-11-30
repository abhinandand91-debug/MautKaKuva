namespace MautKaKuva.Presentation
{
    public interface ICameraImpact
    {
        void Impact(float trauma, float fovPunchAmount);

        void HitStop(float seconds);

        void CancelHitStop();
    }
}
