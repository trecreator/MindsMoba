using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using MindsMoba.Entities;
using Stride.Input;
using MindsMoba.Types;
using MindsMoba.Components.BaseComponents;
using MindsMoba.Components;
using Stride.Engine;
using Stride.Core;
using MindsMoba.Interfaces;
using MindsMoba.Match;
using System.Buffers;

namespace MindsMoba.Types;

public interface TargetSelector
{
 SimUnit UpdatedTargetList(List<SimUnit> targets, SimUnit self);

}

[DataContract]
public class TowerTargetSelector : TargetSelector
{


    public SimUnit UpdatedTargetList(List<SimUnit> targets, SimUnit self)
    {

        FixedFloat MostHealthTarget = 0;
        Type type;
        subType subType;
        SimUnit target = null;

        foreach (SimUnit t in targets)
        {
            targets.RemoveAll(e => e.team == self.team);

            if(t.subType == subType.Champion) { target = t; }


            targets.RemoveAll(e => e.type == Type.Building || e.type == Type.Ignore);

            if(t.subType == subType.Minion) 
            {
            
                HealthScript HS = t.Get<HealthScript>();
                if((FixedFloat)HS.MaxHealth > (FixedFloat)MostHealthTarget)
                {
                    MostHealthTarget = HS.MaxHealth;
                    target = t;
                }
                
            }


        }

        
        
        return target;
    }

}



public class AttackComponent : Component, SimulationTick, ColliderEvents
{
    public SimUnit owner;
    public TargetSelector AI;
    private SphereCollider colisor = new SphereCollider();
    public SimUnit currentTarget;

    protected List<SimUnit> possiveisAlvos = [];

    public void OnEntitiesEnter(List<SimUnit> entidades) 
    {
        possiveisAlvos.AddRange(entidades);
        currentTarget = AI.UpdatedTargetList(possiveisAlvos, owner);
    }

    public void OnEntitiesLeave(List<SimUnit> entidades)
    {
        foreach (SimUnit e in entidades)
        {
            possiveisAlvos.Remove(e);

        }
        currentTarget = AI.UpdatedTargetList(possiveisAlvos, owner);

    }

    public void OnEntitiesStay(List<SimUnit> entidades)
    {
        //Provavelmente esse evento nao sera utilizado aqui, nao agora.

    }

    public void Start()
    {

        colisor.Start(owner);

    }

        public void Tick()
    {
        colisor.position = owner.position;

    }
}