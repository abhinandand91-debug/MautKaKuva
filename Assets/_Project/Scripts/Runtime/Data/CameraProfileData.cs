using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Camera Profile", fileName = "CameraProfile")]
    public sealed class CameraProfileData : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private bool rotatesWithCar = true;
        [SerializeField] private Vector3 offset = new Vector3(0f, 9f, -12f);
        [SerializeField] private float lookHeight = 1f;
        [SerializeField] private float fieldOfView = 55f;
        [SerializeField] private float followSharpness = 8f;
        [SerializeField] private bool ballCam;
        [SerializeField] private bool firstPerson;

        public string DisplayName => displayName;
        public bool RotatesWithCar => rotatesWithCar;
        public Vector3 Offset => offset;
        public float LookHeight => lookHeight;
        public float FieldOfView => fieldOfView;
        public float FollowSharpness => followSharpness;
        public bool BallCam => ballCam;
        public bool FirstPerson => firstPerson;
    }
}
