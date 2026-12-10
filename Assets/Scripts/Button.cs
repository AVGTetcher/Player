using UnityEngine;

public class Button : MonoBehaviour
{
public void Button()
{
    Vector3 pos = button.transform.position;
    pos.y -= 1f;
    button.transform.position = pos;
}
public void DestroyGameobj()
{
    Destroy(unichozhen);
}
}
