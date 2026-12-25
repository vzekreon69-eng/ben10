using System.Collections.Generic;
using System.Reflection;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Ben10MiraMod.Visuals;

/// <summary>Draws an alien PNG over a player in place of the crewmate body.</summary>
public sealed class AlienSprite
{
    // Tune these after seeing your art in game.
    private const float PixelsPerUnit = 150f; // higher = smaller
    private const float HeightOffset = 0f;    // higher = further up
    private const float BobHeight = 0.06f;
    private const float BobSpeed = 14f;

    private static readonly Dictionary<AlienType, LoadableResourceAsset> Cache = new();

    private readonly PlayerControl _player;
    private readonly SpriteRenderer _renderer;
    private Vector3 _lastPosition;
    private float _stillTime = 1f;

    private AlienSprite(PlayerControl player, Sprite sprite)
    {
        _player = player;
        var holder = new GameObject("Ben10AlienSprite") { layer = player.gameObject.layer };
        holder.transform.SetParent(player.transform, false);
        _renderer = holder.AddComponent<SpriteRenderer>();
        _renderer.sprite = sprite;
        _lastPosition = player.transform.position;
        Update();
    }

    /// <returns>Null if there is no PNG for this alien yet.</returns>
    public static AlienSprite? TryCreate(PlayerControl player, AlienType alien)
    {
        if (!Cache.TryGetValue(alien, out var asset))
        {
            // Resources/Aliens/xlr8.png, Resources/Aliens/fourarms.png
            var path = $"Ben10MiraMod.Resources.Aliens.{alien.ToString().ToLowerInvariant()}.png";
            if (Assembly.GetExecutingAssembly().GetManifestResourceInfo(path) == null) return null;

            asset = new LoadableResourceAsset(path, PixelsPerUnit);
            Cache[alien] = asset;
        }

        return new AlienSprite(player, asset.LoadAsset());
    }

    public void Update()
    {
        var body = _player.cosmetics.currentBodySprite.BodySprite;
        body.enabled = false;

        var position = _player.transform.position;
        var moved = position - _lastPosition;
        _lastPosition = position;

        // Remote players don't move every frame, so wait a moment before stopping the bob.
        _stillTime = moved.sqrMagnitude > 0.000001f ? 0f : _stillTime + Time.deltaTime;
        var bob = _stillTime < 0.1f ? Mathf.Abs(Mathf.Sin(Time.time * BobSpeed)) * BobHeight : 0f;

        if (Mathf.Abs(moved.x) > 0.001f) _renderer.flipX = moved.x < 0;

        _renderer.transform.localPosition = new Vector3(0f, HeightOffset + bob, -0.001f);
        _renderer.enabled = _player.Visible && !_player.inVent;
    }

    public void Destroy()
    {
        _player.cosmetics.currentBodySprite.BodySprite.enabled = true;
        Object.Destroy(_renderer.gameObject);
    }
}
