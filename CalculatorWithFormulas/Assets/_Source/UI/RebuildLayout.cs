using CalculatorSystem;
using Core;
using System.Collections;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RebuildLayout : MonoBehaviour
{
    [SerializeField] private GameObject hintObj;
    [SerializeField] private RectTransform formulaRoot;
    private InputAction _rebuildAction;

    private void OnEnable()
    {
        _rebuildAction = InputManager.Instance.GameInput.Mapa.RerenderLayout;
        _rebuildAction.performed += DoRebuild;
    }

    private void Start()
    {
        StartCoroutine(Hint());
    }

    private void OnDisable()
    {
        _rebuildAction.performed -= DoRebuild;
    }

    private void DoRebuild(InputAction.CallbackContext ctx)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(formulaRoot);
    }

    IEnumerator Hint()
    {
        hintObj.SetActive(true);
        yield return new WaitForSeconds(3);
        hintObj.SetActive(false);
    }
}
