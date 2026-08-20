using Godot;
using System.Collections.Generic;

public partial class StatusEffectManager : Node
{
    private List<StatusEffect> _effects = new List<StatusEffect>();

    public void AddEffect(StatusEffect effect, CharacterStats target)
    {
        effect.OnApply(target);
        _effects.Add(effect);
    }

    public void Tick(float delta)
    {
        for (int i = _effects.Count - 1; i >= 0; i--)
        {
            _effects[i].OnTick(delta);
            if (_effects[i].IsExpired())
            {
                _effects[i].OnExpire();
                _effects.Remove(_effects[i]);
            }
        }
    }

    public void ModifyATBSpeed(ref float speed)
    {
        foreach (var effect in _effects)
            effect.ModifyATBSpeed(ref speed);
    }

    public void ModifyDefense(ref float defense)
    {
        foreach (var effect in _effects)
            effect.ModifyDefense(ref defense);
    }

    public void ModifyAttack(ref float attack)
    {
        foreach (var effect in _effects)
            effect.ModifyAttack(ref attack);
    }

    public bool HasEffect<T>() where T : StatusEffect
    {
        return _effects.Exists(e => e is T);
    }

    public void RemoveEffect<T>() where T : StatusEffect
    {
        _effects.RemoveAll(e => e is T);
    }
}