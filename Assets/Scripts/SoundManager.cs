using UnityEngine;

[System.Serializable]
public class SoundGroup
{
    public string name;
    public AudioClip[] sounds;

    [Range(0f, 1f)] 
    public float volume = 1f;

    // NEW: Pitch controls. 1.0 is normal speed.
    // Lower than 1 is slower/deeper, Higher than 1 is faster/squeakier.
    [Range(0.1f, 3f)] public float minPitch = 0.8f;
    [Range(0.1f, 3f)] public float maxPitch = 1.2f;
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioSource sfxSource;
    public SoundGroup[] soundGroups;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlaySound(string groupName)
    {
        SoundGroup group = System.Array.Find(soundGroups, g => g.name == groupName);

        if (group != null && group.sounds.Length > 0)
        {
            // 1. Pick a random clip
            AudioClip clip = group.sounds[Random.Range(0, group.sounds.Length)];

            // 2. Randomize the pitch of the Source
            sfxSource.pitch = Random.Range(group.minPitch, group.maxPitch);

            // 3. Play the sound with the group's specific volume
            sfxSource.PlayOneShot(clip, group.volume);
        }
        else
        {
            Debug.LogWarning("Sound Group not found: " + groupName);
        }
    }
}