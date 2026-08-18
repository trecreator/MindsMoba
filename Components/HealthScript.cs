using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Input;
using MindsMoba.Components.BaseComponents;
using Stride.Engine;
using MindsMoba.UI;



namespace MindsMoba.Components;

[DataContract]
public class HealthScript : Component
{
    
    public HealthBar? HB;
  
    public FixedFloat Health { get { return InitialBaseHealth + BonusHealth; } set { BonusHealth = value - (InitialBaseHealth + BonusBaseHealth); HB?.UpdateData();}} 
    [DataMemberIgnore]
    public FixedFloat MaxHealth => InitialBaseHealth * MaxHealthMultiplier;
   
    public FixedFloat BonusHealth;
    [DataMemberIgnore]
    public FixedFloat MaxHealthMultiplier = 1;
    [Display("MaxVidaBaseInicial", "Vida")]
    public FixedFloat InitialBaseHealth;
    public FixedFloat BonusBaseHealth;
    
    //Regeneracao de vida
    [DataMemberIgnore]
    public FixedFloat HealthRegen => BaseHealthRegen * HealthRegenMultiplier;
    [DataMemberIgnore]
    public FixedFloat HealthRegenMultiplier = 1;
    public FixedFloat BaseHealthRegen;

    //Defesas
    [DataMemberIgnore]
    public FixedFloat Armor => BaseArmor * ArmorMultiplier;
    [DataMemberIgnore]
    public FixedFloat ArmorMultiplier = 1;
    [Display("ArmorInicial", "Defences")]
    public FixedFloat BaseArmor;
    
    [DataMemberIgnore]
    public FixedFloat MagicResist => BaseMagicResist * MagicResistMultiplier;
    [DataMemberIgnore]
    public FixedFloat MagicResistMultiplier = 1;
    [Display("MagicResistInicial", "Defences")]
    public FixedFloat BaseMagicResist;
 
    //Level
    [Display(null, "Level")]
    public FixedFloat HealthGrowthPerLevel;
    [Display(null, "Level")]
    public FixedFloat ArmorGrowthPerLevel;
    [Display(null, "Level")]
    public FixedFloat MagicResistGrowthPerLevel;
 
 
}

public enum HealthBarStyle
{
    Unit, Building, Simple
}