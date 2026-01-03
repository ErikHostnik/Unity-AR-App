using UnityEngine;
using TMPro;

public class Skodelica : ARInteractableObject
{
    [Header("References")]
    [SerializeField] private Animator tekocinaAnimator;
    [SerializeField] private ParticleSystem steam;
    [SerializeField] private GameObject teaMessage;

    private bool isFilled = false;
    private bool isSweetened = false;
    private bool messageShown = false;

    private void Awake()
    {
        if (tekocinaAnimator == null)
            tekocinaAnimator = transform.Find("tekocina")?.GetComponent<Animator>();

        if (steam == null)
            steam = transform.Find("para")?.GetComponent<ParticleSystem>();

        if (teaMessage != null)
            teaMessage.SetActive(false);
    }

    private void OnEnable()
    {
        ResetCup();
    }

    protected override void SetState(State state)
    {
        base.SetState(state);

        bool hasCajnik = false;
        bool hasSkatla = false;
        bool hasPiskoti = false;
        Sladkor sladkor = null;

        foreach (var obj in Interactables)
        {
            if (obj is Cajnik) hasCajnik = true;
            else if (obj is Skatla) hasSkatla = true;
            else if (obj is Sladkor) sladkor = obj as Sladkor;
            else if (obj is Piskoti) hasPiskoti = true;
        }

        if (hasCajnik && hasSkatla && !isFilled)
        {
            FillCup();
        }

        if (isFilled && sladkor != null && sladkor.HasSugar())
        {
            SweetenTea(sladkor);
        }

        if (isFilled && isSweetened && hasPiskoti)
        {
            ShowMessage();
        }
        else
        {
            HideMessage();
        }

    }

    private void FillCup()
    {
        isFilled = true;
        isSweetened = false;
        messageShown = false;

        if (tekocinaAnimator != null)
        {
            tekocinaAnimator.gameObject.SetActive(true);
            tekocinaAnimator.ResetTrigger("Fill");
            tekocinaAnimator.SetTrigger("Fill");
        }

        if (steam != null && !steam.isPlaying)
            steam.Play();
    }

    private void SweetenTea(Sladkor sladkor)
    {
        if (isSweetened)
        {
            sladkor.RemoveOneSugarCube();
            return;
        }

        isSweetened = true;
        sladkor.RemoveOneSugarCube();

        if (steam != null)
            steam.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void ShowMessage()
    {
        if (messageShown || teaMessage == null)
            return;

        messageShown = true;
        teaMessage.SetActive(true);
    }

    private void HideMessage()
    {
        if (!messageShown || teaMessage == null)
            return;

        messageShown = false;
        teaMessage.SetActive(false);
    }

    private void ResetCup()
    {
        isFilled = false;
        isSweetened = false;
        messageShown = false;

        if (steam != null)
            steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (tekocinaAnimator != null)
            tekocinaAnimator.gameObject.SetActive(false);

        if (teaMessage != null)
            teaMessage.SetActive(false);
    }
}
