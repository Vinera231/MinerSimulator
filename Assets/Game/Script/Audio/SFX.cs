using UnityEngine;

public class SFX : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _soundHammer;
    [SerializeField] private AudioClip _soundPick;
    [SerializeField] private AudioClip _soundMinedResourse;
    [SerializeField] private AudioClip _soundSmelt;
    [SerializeField] private AudioClip _soundSwing;

    public void PlayPickSound()
    {
        if (_audioSource != null && _soundPick != null)
            _audioSource.PlayOneShot(_soundPick);
    }

    public void PlayHammerSound()
    {
        if (_audioSource != null && _soundHammer != null)
            _audioSource.PlayOneShot(_soundHammer);
    }

    public void PlayMinedResourseSound()
    {
        if (_audioSource != null && _soundMinedResourse != null)
            _audioSource.PlayOneShot(_soundMinedResourse);
    }
    public void PlaySmeltSound()
    {
        if (_audioSource != null && _soundSmelt != null)
            _audioSource.PlayOneShot(_soundSmelt);
    }

    public void PlaySwingSound()
    {
        if (_audioSource != null && _soundSwing != null)
            _audioSource.PlayOneShot(_soundSwing);
    }

    public void StopPlaySwingSound()
    {
        if(_soundSwing = null)
        _audioSource.Stop();
    }
}