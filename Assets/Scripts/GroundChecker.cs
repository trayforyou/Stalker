using System.Collections.Generic;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    public bool IsGrounded => _colliders.Count > 0;

    private HashSet<Collider> _colliders = new HashSet<Collider>();

    private void OnTriggerEnter(Collider other) =>
        _colliders.Add(other);

    private void OnTriggerExit(Collider other) =>
        _colliders.Remove(other);
}