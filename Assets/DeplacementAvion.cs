using UnityEngine;
using UnityEngine.InputSystem;
public class DeplacementAvion : MonoBehaviour
{
    [SerializeField] InputAction deplacementAction;
    [SerializeField] float vitesseDeplacement = 10f;

    void OnEnable()
    {
        deplacementAction.Enable();
    }
    void OnDisable()
    {
        deplacementAction.Disable();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 deplacementInput = deplacementAction.ReadValue<Vector2>();

        transform.Translate(deplacementInput * vitesseDeplacement * Time.deltaTime);

    }
}
