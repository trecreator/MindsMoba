using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MindsMoba.Types;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using MindsMoba.Entities;

namespace MindsMoba.Match;
//AS ENTIDADES DEVEM SER SPAWNADAS VIA MATCHMANAGER PARA QUE O TICK FUNCIONE
//ESSE SCRIPT EH MUITO IMPORTANTE E PRECISA SER EXECUTADO ANTES DE QUALQUER OUTRO
public class MatchManager : SyncScript
{

     public static MatchManager Instance { get; private set; }
    

    List<SimulationTick> tickables = new List<SimulationTick>(); 

     Grid globalGrid = new Grid();

    public override void Start()
    {
     Instance = this;
    }
    

    
    public void SpawnEntity(Entity entity, FixedVector3 position){
    
    SimUnit simUnit = new SimUnit();
    
     EntityScript entidade = entity.Get<EntityScript>();
    
     simUnit.grid = globalGrid;
    
     tickables.Add(simUnit);
     simUnit.MatchMakerStart();
     entidade.simUnit = simUnit;
   
     entidade.simUnit.position = position;
     SceneSystem.SceneInstance.RootScene.Entities.Add(entity);
    
    
    }

    public void RegisterEntityScript(EntityScript entity)
    {


        SimUnit simUnit = new SimUnit();

        
        
            EntityScript entidade = entity;

            simUnit.grid = globalGrid;

            tickables.Add(simUnit);
            entity.simUnit = simUnit;
            simUnit.MatchMakerStart();
            return;

        
        return;
    }

    //LOGICA DE TICK DETERMINISTICA 
    private FixedFloat tickInterval = 0.2;
    private FixedFloat timePast = 0;

    public override void Update()
    {
        timePast += (FixedFloat)Game.UpdateTime.Elapsed.TotalSeconds;
    
        while (timePast >= tickInterval)
        {
    
            foreach(SimulationTick tickable in tickables.ToList())
            {
    
                tickable.Tick();
                
            }
            
            timePast -= tickInterval;
    
        }   
    
    
    }
}

public interface SimulationTick{

void Tick();



}