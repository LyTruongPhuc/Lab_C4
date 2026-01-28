using UnityEngine;
using UnityEngine.Video; // Thư viện video
using UnityEngine.SceneManagement; // Thư viện để chuyển Scene

public class VideoEventHandler : MonoBehaviour
{
    public VideoPlayer myVideoPlayer;
    public GameObject endUI; // Kéo cái Button/Panel vào đây

    void Start()
    {
        // 1. Đăng ký sự kiện chuẩn bị xong
        myVideoPlayer.prepareCompleted += OnVideoPrepared;
        
        // 2. Đăng ký sự kiện khi chạy hết video
        myVideoPlayer.loopPointReached += OnVideoFinished;

        // Bắt đầu nạp video
        myVideoPlayer.Prepare();
    }

    // Hàm này chạy khi video đã sẵn sàng
    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video đã nạp xong! Đang tự động phát...");
        vp.Play();
    }

    // Hàm này chạy khi video kết thúc
    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video đã kết thúc rồi!");
        
        // Hiển thị UI kết thúc
        if (endUI != null)
        {
            endUI.SetActive(true);
        }

        // Hoặc nếu muốn chuyển Scene ngay lập tức:
        // SceneManager.LoadScene("Tên_Scene_Của_Bạn");
    }
}