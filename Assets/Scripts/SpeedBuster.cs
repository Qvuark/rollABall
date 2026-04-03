// SpeedBoostPowerUp.cs
using System.Collections;
using UnityEngine;

public class SpeedBoostPowerUp : PowerUp
{
    public float multiplier = 2f;
    public float duration = 5f;

    protected override void Apply(PlayerController player)
    {
        player.StartCoroutine(BoostCoroutine(player));
    }

    private IEnumerator BoostCoroutine(PlayerController player)
    {
        player.speed *= multiplier;
        yield return new WaitForSeconds(duration);
        player.speed /= multiplier;
    }
}