using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MindsMoba.Interfaces;
using Stride.Core.Mathematics;
using Stride.Input;
using MindsMoba.Entities;
using MindsMoba.Types;
using Stride.Engine;
using MindsMoba.Match;
using System.Net.WebSockets;


namespace MindsMoba.Components.BaseComponents;

public class Collider : SimulationTick
{


    public bool detectSelf = false;
    public FixedVector3 position;
    public int radius;
    protected Grid grid;
    public SimUnit parent;

    

    protected List<ColliderEvents> listeners = new List<ColliderEvents>();

    public void OnEntitiesEnter(List<SimUnit>entidades){}
    public void OnEntitiesStay(List<SimUnit> entidades) {}
    public void OnEntitiesLeave(List<SimUnit> entidades) {}
    
    public bool  complexDist = false; //Deve ser ativado caso a funcao GetEntitiesInRange queira retornar a distancia exata do alvo ate o objetivo.
  
  
    protected List<SimUnit>entitiesInRange = [];
    protected List<SimUnit>lastEntitiesInRange = [];

    public void Start(SimUnit owner)
    {
        parent = owner;
        grid = GetGrid();
    }

   
    private Grid GetGrid()
    {
    
        if (parent != null)
        {
            SimUnit entityScript = parent;
       
            if(entityScript != null)
            {
        
                 Grid newGrid = entityScript.grid;
                 if (newGrid != null)
                 {
                    return newGrid;
                 }
            }
        }
        return null;
    }
  
    
    public void Tick(){
    
        List<SimUnit>entraram = entitiesInRange.Except(lastEntitiesInRange).ToList(); // O except compara duas listas e retorna a divergencia entre as duas
            if(entraram.Count > 0){
                    foreach (ColliderEvents listener in listeners)
                    {
                        listener.OnEntitiesEnter(entraram);
                    }
            }
        List<SimUnit>sairam = lastEntitiesInRange.Except(entitiesInRange).ToList();
            if(sairam.Count > 0){
                    foreach (ColliderEvents listener in listeners)
                    {
                        listener.OnEntitiesLeave(sairam);
                    }
            };
        List<SimUnit>ficaram = entitiesInRange.Intersect(lastEntitiesInRange).ToList(); //Interset retorna apenas os membros que aparecem nas duas listas ao mesmo tempo
            if(ficaram.Count > 0){
                    foreach (ColliderEvents listener in listeners)
                    {
                        listener.OnEntitiesStay(ficaram);
                    }
            };
            
            lastEntitiesInRange = entitiesInRange; 
    


    }

}

public class ColliderView : SyncScript{

public override void Start(){}
public override void Update(){}
public Collider colliderRef;
   
}