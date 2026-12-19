
using System;
using UnityEngine;

public class PopUpController : MonoBehaviour
{
    [Serializable]
    public class AnimalPopup
    {
        public string animalObjectName;
        public CanvasGroup popup;

        [HideInInspector]
        public float openTimer;

        [HideInInspector]
        public float lostTimer;

        [HideInInspector]
        public bool shouldBeVisible;
    }

    public HandGestureRecognizer handRecognizer;
    public HoverBehavior hoverDetector;

    public float showDelay = 1f;
    public float hideDelay = 0.75f;
    public float fadeDuration = 0.25f;
    private string selectedAnimal;

    public AnimalPopup[] animalPopups;

    private void Update()
    {

        if(hoverDetector.CurrentAnimal != null)
        {
           selectedAnimal = hoverDetector.CurrentAnimal.name;
        }
        else
        {
            selectedAnimal = null;
        }

        bool closedFist = handRecognizer.IsClosedFist;

        foreach (AnimalPopup animal in animalPopups)
        {
            bool isSelected = animal.animalObjectName == selectedAnimal;

            if (isSelected && closedFist)
            {
                animal.openTimer += Time.deltaTime;
                animal.lostTimer = 0f;

                if (animal.openTimer >= showDelay)
                    animal.shouldBeVisible = true;
            }
            else
            {
                animal.openTimer = 0f;

                if (animal.shouldBeVisible)
                {
                    animal.lostTimer += Time.deltaTime;

                    if (animal.lostTimer >= hideDelay)
                    animal.shouldBeVisible = false;
                }
            }

            float targetAlpha = animal.shouldBeVisible ? 1f : 0f;

            animal.popup.alpha = Mathf.MoveTowards(
                animal.popup.alpha,
                targetAlpha,
                Time.deltaTime / fadeDuration
            );
        }
    }
}
