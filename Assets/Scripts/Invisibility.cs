using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
public class InvisibilityPowerUp : PowerUp
{
    public float duration = 5f;

    protected override void Apply(PlayerController player)
    {
        player.StartCoroutine(InvisibilityCoroutine(player));
    }

    private IEnumerator InvisibilityCoroutine(PlayerController player)
{
    // находим ВСЕХ врагов
    var enemyObjects = GameObject.FindGameObjectsWithTag("enemy");
    var agents = new List<NavMeshAgent>();

    foreach (var e in enemyObjects)
    {
        var agent = e.GetComponent<NavMeshAgent>();
        if (agent != null) agents.Add(agent);
    }

    player.isInvisible = true;
    foreach (var agent in agents) agent.enabled = false;

    var renderer = player.GetComponent<Renderer>();
    if (renderer != null)
    {
        renderer.material.SetFloat("_Surface", 1);
        Color c = renderer.material.color;
        c.a = 0.3f;
        renderer.material.color = c;
    }

    yield return new WaitForSeconds(duration);

    player.isInvisible = false;
    foreach (var agent in agents)
        if (agent != null) agent.enabled = true;

    if (renderer != null)
    {
        Color c = renderer.material.color;
        c.a = 1f;
        renderer.material.color = c;
        renderer.material.SetFloat("_Surface", 0);
    }
}
}