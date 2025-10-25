using UnityEngine;

public class CharacterData : MonoBehaviour
{
    [SerializeField] private Transform characterTransform;
    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator animator;

    public Transform CharacterTransform => characterTransform;
    public CharacterController Controller => controller;
    public Animator Animator => animator;
}
