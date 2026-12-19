
using System;
using UnityEngine;
using Live2D.Cubism.Core;

public class AnimalReactionController : MonoBehaviour
{
    [Serializable]
    public class AnimalReaction
    {
        public string animalObjectName;
        public string parameterID;

        [NonSerialized]
        public CubismParameter parameter;

        [HideInInspector]
        public float progress;
    }

    public HoverBehavior hoverDetector;
    public CubismModel cubismModel;

    public float targetValue = 30f;
    public float reactionDuration = 0.3f;

    private AnimationCurve reactionCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(1f, 1f, 0f, 0f)
    );

    public AnimalReaction[] animalReactions;

    private void Start()
    {
        foreach (AnimalReaction reaction in animalReactions)
        {
            reaction.parameter = cubismModel.Parameters.FindById(reaction.parameterID);
        }
    }

    private void LateUpdate()
    {
        string hoveredAnimal = hoverDetector.CurrentAnimal != null
            ? hoverDetector.CurrentAnimal.name : null;

        foreach (AnimalReaction reaction in animalReactions)
        {
            float targetProgress = reaction.animalObjectName == hoveredAnimal ? 1f : 0f;

            reaction.progress = Mathf.MoveTowards(
                reaction.progress,
                targetProgress,
                Time.deltaTime/reactionDuration
            );

            float easedProgress = reactionCurve.Evaluate(reaction.progress);

            reaction.parameter.Value = easedProgress * targetValue;
        }
    }
}
