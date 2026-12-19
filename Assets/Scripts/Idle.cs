
using UnityEngine;
using Live2D.Cubism.Core;
using System;
using System.Collections.Generic;

public class Idle : MonoBehaviour
{
    [Serializable]
    public class IdleParameter
    {
        public string parameterID;
        public float cyclesPerSec = 0.15f;
        public float offsetDeg = 0f;

        public CubismParameter parameter;
    }

    public List<IdleParameter> idleParameters = new List<IdleParameter>();

    private CubismModel model;

    private void Start()
    {
        model = GetComponent<CubismModel>();

        foreach (IdleParameter idle in idleParameters)
        {
            idle.parameter = model.Parameters.FindById(idle.parameterID);
        }
    }

    private void LateUpdate()
    {
        foreach (IdleParameter idle in idleParameters)
        {
            float phase = idle.offsetDeg * Mathf.Deg2Rad;

            idle.parameter.Value = 30f * Mathf.Sin(Time.time * 2f * Mathf.PI * idle.cyclesPerSec + phase);
        }
    }
}
