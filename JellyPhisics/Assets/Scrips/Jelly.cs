using System.Collections.Generic;
using UnityEngine;

public class Jelly : MonoBehaviour
{
    [SerializeField] private float springForce = 500f;
    [SerializeField] private float damper = 50f;
    [SerializeField] private float minDistance = 0.1f;
    [SerializeField] private float maxDistance = 0.5f;

    [SerializeField] private GameObject armature;
    [SerializeField] private List<Rigidbody> bones;

    void Start()
    {
        InitSpringJoints();
    }

    private void InitSpringJoints()
    {
        foreach (var bone in bones)
        {
            var joint = armature.AddComponent<SpringJoint>();
            joint.connectedBody = bone;
            joint.spring = springForce;
            joint.damper = damper;
            joint.minDistance = minDistance;
            joint.maxDistance = maxDistance;
            joint.tolerance = 0.025f;
        }
    }

}
