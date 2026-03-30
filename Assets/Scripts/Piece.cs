using UnityEngine;

public class Piece : MonoBehaviour
{
    public PieceType type; // enum: Normal, Special
    public enum PieceType
    {
        Normal,
        Special
    }

    Animator anim;
    
    void Start()
    {
        // Assuming the Animator is on the child object with the SpriteRenderer
        anim = GetComponentInChildren<Animator>();
    }

    public void PlayDrop()
    {
        if (anim != null)
        {
            anim.SetTrigger("Drop");
        }
        else
        {
            Debug.LogWarning("Animator not found on child object.");
        }
    }
}
