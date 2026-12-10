using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("BGM Clip (ใส่ Title_bgm ในหน้า Title / InGame_bgm ในด่าน)")]
    [SerializeField] private AudioClip bgmClip;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip swordClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip characterHurtClip;
    [SerializeField] private AudioClip monsterHurtClip;
    [SerializeField] private AudioClip returnClip;
    [SerializeField] private AudioClip warpClip;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null); // ป้องกัน Error หากเผลอวางไว้ใต้ Object อื่น
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            // ส่งไฟล์เพลงของฉากใหม่ให้ตัวหลักเช็กก่อนทำลายตัวซ้ำทิ้ง
            Instance.ChangeBGM(bgmClip);
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        ApplySavedVolumes();
        ChangeBGM(bgmClip);
    }

    private void Update()
    {
        // อัปเดตความดังตามหลอด Music และ SFX ในหน้า Settings แบบเรียลไทม์
        ApplySavedVolumes();
    }

    private void ApplySavedVolumes()
    {
        if (bgmSource != null)
        {
            bgmSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        }

        if (sfxSource != null)
        {
            sfxSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        }
    }

    // เปลี่ยนเพลงเฉพาะตอนที่ไฟล์เพลงต่างจากเดิม (ถ้าเพลงเดิมจะเล่นต่อเรื่อยๆ)
    public void ChangeBGM(AudioClip newClip)
    {
        if (bgmSource == null || newClip == null) return;

        if (bgmSource.clip == newClip)
        {
            if (!bgmSource.isPlaying)
            {
                bgmSource.loop = true;
                bgmSource.Play();
            }
            return;
        }

        bgmSource.clip = newClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // เรียกใช้ฟังก์ชันนี้หากต้องการให้เพลงเริ่มใหม่ตั้งแต่ต้นหลังตัวละครตาย
    public void RestartBGM()
    {
        if (bgmSource != null && bgmSource.clip != null)
        {
            bgmSource.Stop();
            bgmSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // ฟังก์ชันสำเร็จรูปสำหรับเรียกใช้จากสคริปต์อื่นในด่าน
    public void PlaySword() => PlaySFX(swordClip);
    public void PlayJump() => PlaySFX(jumpClip);
    public void PlayCharacterHurt() => PlaySFX(characterHurtClip);
    public void PlayMonsterHurt() => PlaySFX(monsterHurtClip);
    public void PlayReturn() => PlaySFX(returnClip);
    public void PlayWarp() => PlaySFX(warpClip);
}