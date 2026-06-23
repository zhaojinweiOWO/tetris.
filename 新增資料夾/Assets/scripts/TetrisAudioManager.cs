using System.Collections;
using UnityEngine;

// 俄羅斯方塊音效管理器
// 負責控制背景音樂、音效開關，以及用程式產生簡單音調
public class TetrisAudioManager : MonoBehaviour
{
    // 單例模式，讓其他腳本可以用 TetrisAudioManager.I 存取
    public static TetrisAudioManager I;

    // 播放聲音用的 AudioSource
    AudioSource audioSource;

    // 背景音樂協程
    Coroutine musicRoutine;

    // 是否開啟背景音樂
    public bool musicEnabled = true;

    // 是否開啟音效
    public bool sfxEnabled = true;

    void Awake()
    {
        // 將目前這個物件指定為音效管理器
        I = this;

        // 在目前物件上新增 AudioSource 元件
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    // 切換背景音樂開關
    public void ToggleMusic()
    {
        musicEnabled = !musicEnabled;
    }

    // 切換音效開關
    public void ToggleSfx()
    {
        sfxEnabled = !sfxEnabled;
    }

    // 開始播放背景音樂
    public void StartMusic()
    {
        // 先停止舊的音樂，避免重複播放
        StopMusic();

        // 啟動背景音樂循環
        musicRoutine = StartCoroutine(MusicLoop());
    }

    // 停止背景音樂
    public void StopMusic()
    {
        // 如果音樂協程存在，就停止它
        if (musicRoutine != null)
            StopCoroutine(musicRoutine);

        // 清空協程紀錄
        musicRoutine = null;
    }

    // 背景音樂循環
    IEnumerator MusicLoop()
    {
        // 背景音樂音符頻率
        // 這些數字代表不同音高的 Hz 頻率
        float[] notes = { 659, 494, 523, 587, 523, 494, 440, 440, 523, 659, 587, 523, 494, 523, 587, 659 };

        // 只要遊戲進行中且沒有 Game Over，就持續播放
        while (TetrisGameManager.I.isPlaying && !TetrisGameManager.I.isGameOver)
        {
            // 如果沒有暫停，且音樂開啟
            if (!TetrisGameManager.I.isPaused && musicEnabled)
            {
                // 依序播放每個音符
                foreach (float n in notes)
                {
                    // 如果遊戲停止或 Game Over，就離開播放
                    if (!TetrisGameManager.I.isPlaying || TetrisGameManager.I.isGameOver)
                        break;

                    // 如果沒有暫停，且音樂開啟，就播放音符
                    if (!TetrisGameManager.I.isPaused && musicEnabled)
                        PlayTone(n, 0.12f, 0.025f);

                    // 等待一小段時間再播放下一個音符
                    yield return new WaitForSeconds(0.13f);
                }
            }

            // 等待下一幀，避免 while 迴圈過度消耗效能
            yield return null;
        }
    }

    // 播放音效
    // frequency：音效頻率，數值越高聲音越尖
    // duration：音效持續時間
    // volume：音量大小
    public void PlaySfx(float frequency, float duration, float volume)
    {
        // 如果音效關閉，就不播放
        if (!sfxEnabled) return;

        // 播放指定音調
        PlayTone(frequency, duration, volume);
    }

    // 產生並播放一段簡單音調
    void PlayTone(float frequency, float duration, float volume)
    {
        // 如果沒有 AudioSource，就不播放
        if (audioSource == null) return;

        // 音訊取樣率
        int sampleRate = 44100;

        // 根據持續時間計算需要多少取樣點
        int sampleLength = Mathf.RoundToInt(sampleRate * duration);

        // 建立一段 AudioClip
        AudioClip clip = AudioClip.Create("tone", sampleLength, 1, sampleRate, false);

        // 儲存音訊波形資料
        float[] samples = new float[sampleLength];

        // 逐點產生正弦波聲音
        for (int i = 0; i < sampleLength; i++)
        {
            // 計算目前取樣點的時間
            float t = i / (float)sampleRate;

            // 使用 Sin 波產生指定頻率的聲音
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * volume;
        }

        // 將產生好的聲音資料放進 AudioClip
        clip.SetData(samples, 0);

        // 播放這段音效
        audioSource.PlayOneShot(clip);
    }
}