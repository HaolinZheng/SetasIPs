using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;


public class PlayerStateManager: NetworkBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private SpriteRenderer[] renderers;
    [SerializeField] private Collider2D playerCollider;


    public void Enable() {
        EnableClientRpc();
    }


    [ClientRpc]
    private void EnableClientRpc() {
        playerCollider.enabled = true;
        foreach (SpriteRenderer renderer in renderers) {
            Color color = renderer.color;
            color.a = 1f; // opaque
            renderer.color = color;
        }
    }


    public void Disable() {
        DisableClientRpc();
    }


    [ClientRpc]
    private void DisableClientRpc() {
        playerCollider.enabled = false;
        foreach (SpriteRenderer renderer in renderers) {
            Color color = renderer.color;
            color.a = 0.2f; // semitransparent
            renderer.color = color;
        }
    }
}
