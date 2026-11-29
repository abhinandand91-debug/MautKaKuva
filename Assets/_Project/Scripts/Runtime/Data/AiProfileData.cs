using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Ai Profile", fileName = "AiProfile")]
    public sealed class AiProfileData : ScriptableObject
    {
        [Header("Senses")]
        [SerializeField, Range(0.05f, 1f)] private float reactionSeconds = 0.45f;
        [SerializeField, Range(0f, 30f)] private float aimErrorDegrees = 14f;

        [Header("Temperament")]
        [SerializeField, Range(0f, 1f)] private float aggression = 0.5f;
        [SerializeField, Range(0f, 0.6f)] private float courage = 0.25f;
        [SerializeField] private float attackSeconds = 1.6f;
        [SerializeField] private float restSeconds = 2.4f;
        [SerializeField] private float preferredRange = 11f;

        [Header("Driving")]
        [SerializeField, Range(1f, 12f)] private float steerRate = 3.5f;
        [SerializeField, Range(0f, 1f)] private float wobble = 0.5f;

        [Header("Tow")]
        [SerializeField, Range(0f, 1f)] private float towWillingness = 0.5f;

        public float ReactionSeconds => reactionSeconds;
        public float AimErrorDegrees => aimErrorDegrees;
        public float Aggression => aggression;
        public float Courage => courage;
        public float AttackSeconds => attackSeconds;
        public float RestSeconds => restSeconds;
        public float PreferredRange => preferredRange;
        public float SteerRate => steerRate;
        public float Wobble => wobble;
        public float TowWillingness => towWillingness;
    }
}
