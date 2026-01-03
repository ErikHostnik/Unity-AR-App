using System.Collections.Generic;
using UnityEngine;

public abstract class ARInteractableObject : MonoBehaviour
{
    private List<ARInteractableObject> _interactables = new List<ARInteractableObject>();

    protected IReadOnlyList<ARInteractableObject> Interactables => _interactables;

    protected enum State
    {
        Idle, Active
    }

    protected State ARObjectState = State.Idle;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ARInteractableObject interactable))
        {
            AddInteractable(interactable);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ARInteractableObject interactable))
        {
            RemoveInteractable(interactable);
        }
    }

    protected void AddInteractable(ARInteractableObject interactable)
    {
        if (!_interactables.Contains(interactable))
        {
            _interactables.Add(interactable);
        }
        EvaluateState();
    }

    protected void RemoveInteractable(ARInteractableObject interactable)
    {
        _interactables.Remove(interactable);
        EvaluateState();
    }

    private void EvaluateState()
    {
        SetState(_interactables.Count > 0 ? State.Active : State.Idle);
    }

    protected virtual void SetState(State state)
    {
        ARObjectState = state;
    }
}
