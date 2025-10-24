using UnityEngine;
using UnityEngine.Rendering;

public class AnimationController : MonoBehaviour
{
    private Animator _anim;
    private string _currentAnimation;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        ServiceLocator.For(this).Register(this);
    }

    public void SetMoveAnimation(Vector2 direction, bool isRunning)
    {
        if (direction.magnitude < 0.1f)
        {
            ChangeAnimation("Idle Tree");
            return;
        }

        _anim.SetFloat("x", direction.x);
        _anim.SetFloat("y", direction.y);

        if (isRunning)
        {
            ChangeAnimation("Run Tree");
        }
        else
        {
            ChangeAnimation("Walk Tree");
        }
    }

    private void ChangeAnimation(string newAnimation)
    {
        if (_currentAnimation == newAnimation) return;

        _currentAnimation = newAnimation;
        _anim.Play(newAnimation);
    }
}
