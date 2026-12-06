using UnityEngine;
[CreateAssetMenu(fileName = "newBlaster", menuName = "Def/Weapon/Blaster")]
public class BlasterDefinition : ScriptableObject
{
    public float AttackDelay = 1f;
    public AudioClip BlasterFireAudioClip;
    public AudioClip BlasterReloadAudioClip;
}

