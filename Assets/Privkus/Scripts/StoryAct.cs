using UnityEngine;

public class StoryAct : MonoBehaviour
{
    [SerializeField] string actId;

    public string ActId => actId;

    public void SetId(string value)
    {
        actId = value;
    }
}
