
using UnityEngine;

public class HoverBehavior : MonoBehaviour
{
    public RectTransform cursor;
    public Camera cam;
    public LayerMask animalLayer;
    public float animalZ = 0f;

    public GameObject CurrentAnimal {get; private set;}

    private void Update()
    {
        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, cursor.position);

        Ray ray = cam.ScreenPointToRay(screenPosition);

        Plane animalPlane = new Plane(Vector3.forward, new Vector3(0f, 0f, animalZ));

        if (animalPlane.Raycast(ray, out float distance))
        {
            Vector3 worldPosition = ray.GetPoint(distance);

            Collider2D hit = Physics2D.OverlapPoint(new Vector2(worldPosition.x, worldPosition.y), animalLayer);

            if(hit != null)
            {
                SetHoveredAnimal(hit.gameObject);
            }
            else
            {
                SetHoveredAnimal(null);
            }

        }
        else
        {
            SetHoveredAnimal(null);
        }
    }

    private void SetHoveredAnimal(GameObject animal)
    {
        if (CurrentAnimal == animal)
            return;

        CurrentAnimal = animal;
    }
}
