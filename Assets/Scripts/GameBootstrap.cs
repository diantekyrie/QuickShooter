using UnityEngine;

// Builds the whole game from code when Play is pressed, so no scene setup is needed.
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnGameStart() => Build();

    public static void Build()
    {
        var cam = Camera.main;
        if (cam == null)
        {
            cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
        }
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.orthographic = true;
        cam.orthographicSize = 8f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Palette.Background;
        CameraShake.Attach(cam);
        Sfx.Attach(cam);
        PostFx.Attach(cam);

        var root = new GameObject("Game");
        var game = root.AddComponent<GameManager>();
        Background.Build(cam, root.transform);

        var playerObj = SpriteFactory.Create("Player", SpriteFactory.Circle, Palette.Ink, 1f, root.transform, SortOrder.Player);
        SpriteFactory.AddTrigger(playerObj);
        playerObj.GetComponent<CircleCollider2D>().radius = 0.32f;
        CombatVisuals.BuildPlayer(playerObj.transform);
        var player = playerObj.AddComponent<PlayerController>();
        var relic = ExpeditionObjective.Build(root.transform, player.transform);

        var spawner = root.AddComponent<EnemySpawner>();
        game.Init(player);
        game.SetObjective(relic.transform);
        spawner.Init(player.transform, root.transform);
    }
}
