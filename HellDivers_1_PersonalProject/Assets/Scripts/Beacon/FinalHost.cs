using UnityEngine;

public class FinalHost : MonoBehaviour
{
    [SerializeField] private LayerMask _playerLayer;
    
    private void OnTriggerEnter(Collider other)
    {
        if (_playerLayer.value == (1 << other.gameObject.layer))
        {
            Debug.Log("탈출 비컨 활성화");
            StratagemSystem.Instance.RandomStratagemArrow();
            MissionManager.Instance.SetFinalMission(true);
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (_playerLayer.value == (1 << other.gameObject.layer))
        {
            MissionManager.Instance.SetFinalMission(false);
        }
    }
}
