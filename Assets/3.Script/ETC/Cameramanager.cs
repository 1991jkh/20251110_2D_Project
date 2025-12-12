using UnityEngine;

public class Cameramanager : MonoBehaviour
{
    [SerializeField] private Playercontrol player;

    
    private void LateUpdate()
    {
        transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
    }
}
