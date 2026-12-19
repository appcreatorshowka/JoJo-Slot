using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossEffectSO", menuName = "Scriptable Objects/BossEffectSO")]
public class BossEffectSO : ScriptableObject
{
    public List<BossImageEffect> bossImageEffectList = new List<BossImageEffect>();
}
