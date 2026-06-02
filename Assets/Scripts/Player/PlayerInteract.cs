using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Camera cam;


    [SerializeField] private float distance = 3f; // range apo laser
    [SerializeField] private LayerMask mask; //se pio layer tha balw to object pou tha mporei  na kanei interact

    private PlayerUI playerUI;
    private InputManager inputManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;
        playerUI = GetComponent<PlayerUI>();
        inputManager = GetComponent<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        playerUI.updateText(string.Empty);

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);
        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo, distance, mask))
        {
            if (hitInfo.collider.GetComponent<Interactable>() != null)
            {
                Interactable interactable = hitInfo.collider.GetComponent<Interactable>();
                //Debug.Log(hitInfo.collider.GetComponent<Interactable>().promptMessage);
                //playerUI.updateText(hitInfo.collider.GetComponent<Interactable>().promptMessage);
                playerUI.updateText(interactable.promptMessage);

                if (inputManager.onFoot.Interact.triggered) 
                {
                    interactable.BaseInteract();
                }
            }
        }
    }
}
