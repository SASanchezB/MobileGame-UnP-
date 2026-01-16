/*using UnityEngine;
using UnityEngine.EventSystems;

public class SwipeDetector : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public RandomDirectionsGenerator directionsGenerator;

    private int currentDirectionIndex = 0;

    public void OnDrag(PointerEventData eventData)
    {
        // No necesitamos hacer nada mientras el usuario está arrastrando el dedo
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2 dragVector = eventData.delta;

        if (Mathf.Abs(dragVector.x) > Mathf.Abs(dragVector.y))
        {
            // Swipe horizontal
            if (dragVector.x > 0)
            {
                CheckDirection("Derecha");
            }
            else
            {
                CheckDirection("Izquierda");
            }
        }
        else
        {
            // Swipe vertical
            if (dragVector.y > 0)
            {
                CheckDirection("Arriba");
            }
            else
            {
                CheckDirection("Abajo");
            }
        }
    }

    void CheckDirection(string swipedDirection)
    {
        if (swipedDirection == directionsGenerator.generatedDirections[currentDirectionIndex])
        {
            currentDirectionIndex++;

            if (currentDirectionIndex == directionsGenerator.generatedDirections.Length)
            {
                // Si se han acertado todas las direcciones, borrar el texto y generar nuevas direcciones
                currentDirectionIndex = 0;
                directionsGenerator.ClearText();
                directionsGenerator.GenerateDirections();
                directionsGenerator.DisplayDirections();
            }
        }
        else
        {
            // Si la dirección es incorrecta, volver al inicio y regenerar las direcciones
            currentDirectionIndex = 0;
            directionsGenerator.GenerateDirections();
            directionsGenerator.DisplayDirections();
        }
    }
}*/