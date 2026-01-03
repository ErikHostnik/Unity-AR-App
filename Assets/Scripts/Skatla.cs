using UnityEngine;

public class Skatla : ARInteractableObject
{
    private Animator _animator;

    private static readonly int IsOpenHash = Animator.StringToHash("IsOpen");

    private void OnEnable()
    {
        _animator = GetComponentInChildren<Animator>();

        if (_animator == null)
        {
            Debug.LogError("[Skatla] Animator not found in children!");
        }
        else
        {
            _animator.SetBool(IsOpenHash, false);
        }
    }

    protected override void SetState(State state)
    {
        base.SetState(state);

        if (_animator == null)
            return;

        bool hasCajnik = false;

        foreach (var obj in Interactables)
        {
            if (obj is Cajnik)
            {
                hasCajnik = true;
                break;
            }
        }

        _animator.SetBool(IsOpenHash, hasCajnik);


    }
}
