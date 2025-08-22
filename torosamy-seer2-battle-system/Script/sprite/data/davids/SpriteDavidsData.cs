using System.Collections.Generic;

namespace torosamy_seer2_battle_system.Script.sprite.data.davids;

public sealed class SpriteDavidsData {
    private readonly List<SpriteDavids> _davids = [];

    public IReadOnlyList<SpriteDavids> Davids => _davids;
    
    public const int MaxDavids = 6;
    public const int MinDavids = 1;
}