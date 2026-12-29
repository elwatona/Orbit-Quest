using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSpawnPresetModule", menuName = "Proto-Pablo/Presets/Player Spawn", order = 3)]
public class PlayerSpawnPresetModule : PresetModuleAsset
{
    public const string ModuleId = "playerSpawn";

    public override string Id => ModuleId;

    public override string Capture(PresetSessionContext context)
    {
        var payload = new PlayerSpawnPresetPayload
        {
            Position = context.PlayerSpawn.position
        };

        TransformOrbiter orbiter = context.PlayerSpawn.GetComponent<TransformOrbiter>();
        if (orbiter == null)
            return "{\"Position\":" + JsonUtility.ToJson(payload.Position) + "}";

        payload.Speed = orbiter.Speed;
        payload.Radius = orbiter.Radius;
        payload.Eccentricity = orbiter.Eccentricity;
        IEditable[] targets = orbiter.TargetsEditable ?? Array.Empty<IEditable>();
        payload.TargetIndices = context.AstroManager != null
            ? context.AstroManager.GetAstroTargetIndices(targets)
            : Array.Empty<int>();

        SpawnAnchor spawnAnchor = context.PlayerSpawn.GetComponent<SpawnAnchor>();
        if (spawnAnchor == null)
            return SerializeOrbiterPayloadWithoutRotationSpeed(payload);

        payload.RotationSpeed = spawnAnchor.Data.body.rotationSpeed;
        return JsonUtility.ToJson(payload);
    }

    public override void Apply(string payload, PresetSessionContext context)
    {
        if (string.IsNullOrEmpty(payload))
            return;

        try
        {
            if (!PresetPayloadJson.TryFromJson(payload, out PlayerSpawnPresetPayload parsed) || !payload.Contains("\"Position\""))
            {
                Debug.LogError($"Preset module '{Id}' could not parse payload.");
                return;
            }

            context.PlayerSpawn.position = parsed.Position;

            TransformOrbiter orbiter = context.PlayerSpawn.GetComponent<TransformOrbiter>();
            SpawnAnchor spawnAnchor = context.PlayerSpawn.GetComponent<SpawnAnchor>();
            if (payload.Contains("\"RotationSpeed\"") && spawnAnchor != null)
                spawnAnchor.UpdateBodyRotationSpeed(parsed.RotationSpeed);

            bool hasOrbiterKeys = payload.Contains("\"Speed\"") || payload.Contains("\"TargetIndices\"");
            if (!hasOrbiterKeys)
            {
                ClearSpawnTargets(spawnAnchor, orbiter);
                return;
            }

            if (orbiter == null)
                return;

            ApplyOrbiterValue(spawnAnchor, orbiter, parsed);
            IEditable[] targets = Array.Empty<IEditable>();
            if (context.AstroManager != null)
                targets = FilterValidTargets(context.AstroManager.GetAstrosFromTargetIndices(parsed.TargetIndices));

            if (spawnAnchor != null)
                spawnAnchor.UpdateOrbiterTargets(targets);
            else
                orbiter.SetTargets(targets);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Preset module '{Id}' failed to apply payload: {exception}");
        }
    }

    static string SerializeOrbiterPayloadWithoutRotationSpeed(PlayerSpawnPresetPayload payload)
    {
        return JsonUtility.ToJson(new PlayerSpawnOrbiterPresetPayload
        {
            Position = payload.Position,
            Speed = payload.Speed,
            Radius = payload.Radius,
            Eccentricity = payload.Eccentricity,
            TargetIndices = payload.TargetIndices
        });
    }

    static void ApplyOrbiterValue(SpawnAnchor spawnAnchor, TransformOrbiter orbiter, PlayerSpawnPresetPayload parsed)
    {
        if (spawnAnchor != null)
        {
            spawnAnchor.UpdateOrbiterSpeed(parsed.Speed);
            spawnAnchor.UpdateOrbiterRadius(parsed.Radius);
            spawnAnchor.UpdateOrbiterEccentricity(parsed.Eccentricity);
            return;
        }

        orbiter.SetSpeed(parsed.Speed);
        orbiter.SetRadius(parsed.Radius);
        orbiter.SetEccentricity(parsed.Eccentricity);
    }

    static void ClearSpawnTargets(SpawnAnchor spawnAnchor, TransformOrbiter orbiter)
    {
        if (spawnAnchor != null)
            spawnAnchor.UpdateOrbiterTargets(Array.Empty<IEditable>());
        else if (orbiter != null)
            orbiter.SetTargets(Array.Empty<IEditable>());
    }

    static IEditable[] FilterValidTargets(IEditable[] targets)
    {
        if (targets == null || targets.Length == 0)
            return Array.Empty<IEditable>();

        int validCount = 0;
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
                validCount++;
        }

        if (validCount == 0)
            return Array.Empty<IEditable>();
        if (validCount == targets.Length)
            return targets;

        IEditable[] filtered = new IEditable[validCount];
        int index = 0;
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
                filtered[index++] = targets[i];
        }
        return filtered;
    }
}

[Serializable]
public struct PlayerSpawnPresetPayload
{
    public Vector3 Position;
    public float Speed;
    public float Radius;
    public float Eccentricity;
    public int[] TargetIndices;
    public float RotationSpeed;
}

[Serializable]
struct PlayerSpawnOrbiterPresetPayload
{
    public Vector3 Position;
    public float Speed;
    public float Radius;
    public float Eccentricity;
    public int[] TargetIndices;
}
