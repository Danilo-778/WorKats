using UnityEngine;

public class EquipamentoVisual : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void EquiparConjunto(AnimatorOverrideController novoVisual)
    {
        if (novoVisual != null)
        {
            animator.runtimeAnimatorController = novoVisual;
        }
    }
}