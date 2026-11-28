using UnityEngine;

public class GoalTile : MonoBehaviour
{
    private bool hasBox = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Box") && !hasBox)
        {
            GameManager.instance.AddGoal();
            GameManager.instance.PlayGoalSound();
            other.gameObject.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Box") && hasBox)
        {
            hasBox = false;
            GameManager.instance.RemoveGoal();
        }
    }
}
