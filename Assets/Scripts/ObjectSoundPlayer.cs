using UnityEngine;

public class ObjectSoundPlayer : MonoBehaviour
{
    // We reference the AudioSource on THIS specific object
    public AudioSource myAudioSource;
    
    // The list of sounds specific to THIS object (e.g. Only Sword sounds)
    public SoundGroup[] mySounds;

    private void Reset()
    {
        // Helper: Automatically finds the audio source when you add the script
        myAudioSource = GetComponent<AudioSource>();
    }

    public void PlayObjectSound(string groupName)
    {
        // 1. Find the sound in THIS object's list
        SoundGroup group = System.Array.Find(mySounds, g => g.name == groupName);

        if (group != null && group.sounds.Length > 0)
        {
            AudioClip clip = group.sounds[Random.Range(0, group.sounds.Length)];

            // 2. Randomize Pitch (Optional, but recommended)
            myAudioSource.pitch = Random.Range(group.minPitch, group.maxPitch);

            // 3. Play it locally
            myAudioSource.PlayOneShot(clip, group.volume);
        }
        else
        {
            // Debug Log helps you know if you typo'd the name
            Debug.LogWarning($"Sound '{groupName}' not found on object {gameObject.name}");
        }
    }
}