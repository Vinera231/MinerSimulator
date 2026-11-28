using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeModifily : MonoBehaviour
{
    private float _minimumVolume = -80f;
    private float _maxVolume = 20f;

    private const string Music = nameof(Music);
    private const string Sound = nameof(Sound);

    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _soundSlider;
    [SerializeField] private AudioMixer _audioMixer;

    private float _minValueSlider;
    private float _maxValueSlider;

    private void OnEnable()
    {
        _minValueSlider = _musicSlider.minValue;
        _maxValueSlider = _musicSlider.maxValue;

        _musicSlider.onValueChanged.AddListener(OnChangedMusic);
        _soundSlider.onValueChanged.AddListener(OnChangedSound);

        OnChangedMusic(_musicSlider.value);
        OnChangedSound(_soundSlider.value);
    }

    private void OnDisable()
    {
        _musicSlider.onValueChanged.RemoveListener(OnChangedMusic);
        _soundSlider.onValueChanged.RemoveListener(OnChangedSound);
    }

    private void OnChangedSound(float value)
    {
        SetLevel(Sound, value);
    }
    private void OnChangedMusic(float value)
    {
        SetLevel(Music, value);
    }

    private void SetLevel(string group, float value)
    {
        float level = ConvertVolumeToLevel(NormalizeValue(value));
        _audioMixer.SetFloat(group, level);
    }

    private float NormalizeValue(float value) =>
        Mathf.InverseLerp(_minValueSlider, _maxValueSlider, value);

    private float ConvertVolumeToLevel(float value) =>
        value == 0 ? _minimumVolume : Mathf.Log10(value) * _maxVolume;
}
