using UnityEngine;

public class EquipamentoVisual : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void EquiparConjunto(AnimatorOverrideController novoConjunto)
    {
        if (animator != null && novoConjunto != null)
        {
            animator.runtimeAnimatorController = novoConjunto;
            animator.Play("idlegato", 0, 0f);
        }
    }
}