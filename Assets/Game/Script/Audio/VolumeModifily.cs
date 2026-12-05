using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeModifily : MonoBehaviour
{
    private float _minimumVolume = -80f;
    private float _maxVolume = 20f;

    private const string Music = nameof(Music);
    private const string Sound = nameof(Sound);

    private const string MusicPrefsKey = "MusicVolume";
    private const string SoundPrefsKey = "SoundVolume";

    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _soundSlider;
    [SerializeField] private AudioMixer _audioMixer;

    private float _minValueSlider;
    private float _maxValueSlider;

    private void Start()
    {
        if (_musicSlider == null || _soundSlider == null || _audioMixer == null)
        {
            Debug.LogError("VolumeModifily: Не все поля назначены в инспекторе!");
            return;
        }

        _minValueSlider = _musicSlider.minValue;
        _maxValueSlider = _musicSlider.maxValue;

        // 1. Загружаем сохранения (по умолчанию 0.7)
        float savedMusic = PlayerPrefs.GetFloat(MusicPrefsKey, 0.7f);
        float savedSound = PlayerPrefs.GetFloat(SoundPrefsKey, 0.7f);

        // 2. Ставим ползунки в нужное положение БЕЗ вызова события OnValueChanged
        _musicSlider.SetValueWithoutNotify(savedMusic);
        _soundSlider.SetValueWithoutNotify(savedSound);

        // 3. СРАЗУ применяем громкость к микшеру
        SetLevel(Music, savedMusic);
        SetLevel(Sound, savedSound);

        // 4. Подписываемся на изменения
        _musicSlider.onValueChanged.AddListener(OnChangedMusic);
        _soundSlider.onValueChanged.AddListener(OnChangedSound);
    }

    private void OnDestroy()
    {
        if (_musicSlider != null) _musicSlider.onValueChanged.RemoveListener(OnChangedMusic);
        if (_soundSlider != null) _soundSlider.onValueChanged.RemoveListener(OnChangedSound);
    }

    private void OnChangedSound(float value)
    {
        SetLevel(Sound, value);
        PlayerPrefs.SetFloat(SoundPrefsKey, value);
        PlayerPrefs.Save();
    }

    private void OnChangedMusic(float value)
    {
        SetLevel(Music, value);
        PlayerPrefs.SetFloat(MusicPrefsKey, value);
        PlayerPrefs.Save();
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