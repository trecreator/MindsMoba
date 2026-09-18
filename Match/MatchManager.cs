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
using System.Drawing.Interop;

namespace MindsMoba.Match;
//AS ENTIDADES DEVEM SER SPAWNADAS VIA MATCHMANAGER PARA QUE O TICK FUNCIONE
//ESSE SCRIPT EH MUITO IMPORTANTE E PRECISA SER EXECUTADO ANTES DE QUALQUER OUTRO
public class MatchManager : SyncScript
{

    private GameContext context;
    public static MatchManager Instance { get; private set; }
    

    public List<SimulationTick> tickables = new List<SimulationTick>(); 

     Grid globalGrid = new Grid();

    public override void Start()
    {
     this.Priority = -1000;
     Instance = this;
     context = Services.GetService<GameContext>();
     context.OnMatchStateChanged += OnMatchStateChanged;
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

        
      
    }

    //LOGICA DE TICK DETERMINISTICA 
    public readonly FixedFloat tickInterval = 0.05;
    public FixedFloat timePast = 0;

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
    
    public void OnMatchStateChanged(){
    
        if(context.inMatch == true)
        {
        
        }
        else
        {
        
        }
    
    }
}

public interface SimulationTick{

void Tick();



}