using UnityEngine;
using UnityEngine.Video; // Thư viện bắt buộc để dùng VideoPlayer

public class PlayVideoControl : MonoBehaviour
{
    private VideoPlayer myVideoPlayer;

    void Start()
    {
        // Lấy component VideoPlayer được gắn trên cùng đối tượng với script này
        myVideoPlayer = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        // Kiểm tra nếu người dùng nhấn phím V xuống
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (myVideoPlayer != null)
            {
                myVideoPlayer.Play();
                Debug.Log("Video đang chạy!");
            }
        }
    }
}