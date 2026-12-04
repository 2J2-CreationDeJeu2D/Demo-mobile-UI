using UnityEngine;
using UnityEngine.InputSystem;
public class DeplacementAvion : MonoBehaviour
{
    [SerializeField] InputAction deplacementAction;
    [SerializeField] InputAction tirAction;
    [SerializeField] float vitesseDeplacement = 10f;
    [SerializeField] GameObject prefabTir;

    void OnEnable()
    {
        deplacementAction.Enable();
        tirAction.Enable();
    }
    void OnDisable()
    {
        deplacementAction.Disable();
        tirAction.Disable();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        bool tirInput = tirAction.WasPressedThisFrame();
        Vector2 deplacementInput = deplacementAction.ReadValue<Vector2>();

        transform.Translate(deplacementInput * vitesseDeplacement * Time.deltaTime);

        if (tirInput)
        {
            GameObject clone = Instantiate(prefabTir, transform.position, Quaternion.identity);
            clone.SetActive(true);
            Destroy(clone, 5f);
        }


    }
}
