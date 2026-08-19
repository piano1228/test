using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private float limitX = 100.0f;

	//[SerializeField] private float limitY = 100.0f;

	//うんこんにちわ

    private void LateUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        if (player == null)
        {
            Debug.Log("PlayerのTransformのデータがありません。");
            return;
        }

        float clampedX = Mathf.Clamp(player.position.x, 0f, limitX);

        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}
