using UnityEngine;
using UnityEngine.Video;

public class IntroManager : MonoBehaviour
{
    [Header("Cấu hình Video & UI")]
    public VideoPlayer introVideo;    // Kéo Main Camera (có VideoPlayer) vào đây
    public GameObject introUI;        // Kéo Canvas vào đây

    [Header("Cấu hình Âm thanh")]
    public AudioSource introMusic;    // Kéo đối tượng phát nhạc vào đây

    [Header("Cấu hình Gameplay")]
    public GameObject gameplayGroup;  // Kéo cái "Cảnh Game Giả" (Cube/Plane) vào đây

    void Start()
    {
        // Đăng ký sự kiện: Khi xem hết video tự động gọi hàm Kết thúc
        if (introVideo != null)
        {
            introVideo.loopPointReached += OnVideoFinished;
        }
    }

    // Hàm này chạy khi video kết thúc tự nhiên
    void OnVideoFinished(VideoPlayer vp)
    {
        StartGameplay();
    }

    // Hàm này bạn gán vào nút Skip (On Click)
    public void SkipIntro()
    {
        StartGameplay();
    }

    void StartGameplay()
    {
        // 1. Tắt giao diện Intro (Hình ảnh video và nút Skip)
        if (introUI != null) 
            introUI.SetActive(false);

        // 2. Dừng Video hoàn toàn
        if (introVideo != null) 
            introVideo.Stop();

        // 3. Dừng Nhạc nền Intro hoàn toàn
        if (introMusic != null) 
            introMusic.Stop();

        // 4. Hiển thị cảnh Game giả lên
        if (gameplayGroup != null) 
            gameplayGroup.SetActive(true);

        Debug.Log("chuyển sang cảnh game giả");
    }
}