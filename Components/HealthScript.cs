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
using MindsMoba.Match;
using MindsMoba.Entities;
using Serilog;



namespace MindsMoba.Components;

[DataContract]
public class HealthScript : Component, SimulationTick
{
    
    public HealthBar HB;
    public MatchManager matchManager;
    private FixedFloat _health;

    public FixedFloat Health
    {
        get => _health;
        set
        {
            FixedFloat maxHealth = MaxHealth;
    
            if (value < 0)
                value = 0;
    
            if (value > maxHealth)
                value = maxHealth;
    
            _health = value;
    
            HB?.UpdateData();
        }
    }   
    
        public FixedFloat MaxHealth
    {
        get => InitialBaseHealth + BonusBaseHealth + BonusHealth;
    }
    private FixedFloat _bonusHealth;

    public FixedFloat BonusHealth
    {
     get => _bonusHealth;
     set
     {
           _bonusHealth = value;
         HB?.UpdateData();
     }
    }
    
    
    [Display("MaxVidaBaseInicial", "Vida")]
    private FixedFloat _initialBaseHealth;
    [Display("MaxVidaBaseInicial", "Vida")]
    public FixedFloat InitialBaseHealth {
        get => _initialBaseHealth;
        set { _initialBaseHealth = value; HB?.UpdateData(); }
    }
    public FixedFloat BonusBaseHealth => (HealthGrowthPerLevel * Level);
    
    //Regeneracao de vida
    public FixedFloat HealthRegen => BaseHealthRegen * HealthRegenMultiplier;
    
    public FixedFloat HealthRegenMultiplier = 1;
    public FixedFloat BaseHealthRegen;

    //Defesas
    
    public FixedFloat Armor => BaseArmor * ArmorMultiplier;
    
    public FixedFloat ArmorMultiplier = 1;
    [Display("ArmorInicial", "Defences")]
    public FixedFloat BaseArmor;
    
    
    public FixedFloat MagicResist => BaseMagicResist * MagicResistMultiplier;
    
    public FixedFloat MagicResistMultiplier = 1;
    [Display("MagicResistInicial", "Defences")]
    public FixedFloat BaseMagicResist;
 
    //Level
    private int _level = 0;
    [Display(null, "Level")]
    public int Level {
        get => _level;
        set { _level = value; HB?.UpdateData(); }
    }
    private FixedFloat _healthGrowthPerLevel;
    [Display(null, "Level")]
    public FixedFloat HealthGrowthPerLevel {
        get => _healthGrowthPerLevel;
        set { _healthGrowthPerLevel = value; HB?.UpdateData(); }
    }
    [Display(null, "Level")]
    public FixedFloat ArmorGrowthPerLevel;
    [Display(null, "Level")]
    public FixedFloat MagicResistGrowthPerLevel;
 
     public void Start(SimUnit owner)
    {
        matchManager = MatchManager.Instance;
        parent = owner;
        HB = parent.Get<HealthBar>();
        matchManager.tickables.Add(this);
    }
 
    public void Tick(){

        Health += matchManager.tickInterval * HealthRegen; 
       
        
    }
    
   
}

public enum HealthBarStyle
{
    Unit, Building, Simple
}


