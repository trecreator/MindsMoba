using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using MindsMoba.Types;
using Stride.Core.Reflection;
using MindsMoba.Match;
using MindsMoba.Components.BaseComponents;
using Stride.Core.Serialization;
using System.Runtime.Serialization;
using MindsMoba.UI;
using MindsMoba.Components;
using Stride.Input;
using Stride.Graphics;
using System.Security.Cryptography;

namespace MindsMoba.Entities;


public class EntityScript : SyncScript
{
    private MatchManager matchManager = MatchManager.Instance;
    public SimUnit simUnit;
  
    
    [DataMember]
    public List<Component> initialComponents { get; set; } = new List<Component>();
    public UIComponent uiComponentRef;


    private Entity healthBar;

    public override void Start()
    {
        matchManager = MatchManager.Instance;
        if (matchManager == null) { matchManager = MatchManager.Instance; }
        if (simUnit == null) { matchManager.RegisterEntityScript(this); }

        foreach (object c in initialComponents.ToList())
        {
            if (c != null && simUnit != null)
            {
                simUnit.Add(c);
            }
        }

        simUnit.InitializeComponents();
        CreateHealthBar();

        
        if (healthBar != null)
        {
            //Inicia a barra de vida principal, se existir
            simUnit.Get<HealthBar>().Initialize(this);

        }



        
        
    }
   
    public void CreateHealthBar() 
    {
        if (simUnit.Get<HealthScript>() != null)
        {


           
            healthBar = new Entity("HealthBar");
           
            var page = Content.Load<UIPage>("ProgressBar/Page");
            if (page == null) { return; }

            simUnit.Get<HealthBar>().barColor = new Color(235, 25, 0);
            simUnit.Get<HealthScript>().HB = simUnit.Get<HealthBar>();

            var uiComponent = new UIComponent
            {

                IsFullScreen = false,
                IsBillboard = true,
                IsFixedSize = true,
                SnapText = true,
                Size = new Vector3(0.8f, 0.4f, 1), // 11, 5, 1 originalmente
                Resolution = new Vector3(1280, 720, 1000),
                Page = page,
                Enabled = true,
                
                

            };
            
            
            healthBar.Add(uiComponent);
            healthBar.Transform.Position = new Vector3(0, 2f, 0);
            Entity.AddChild(healthBar);
            uiComponentRef = uiComponent;

            


        }
     
    }
 public override void Update()
{
   

    if (matchManager == null)
    {
        matchManager = Services.GetService<MatchManager>();
        return;
    }
    
    Entity.Transform.Position = new Vector3(
        simUnit.position.rawX,
        simUnit.position.rawY,
        simUnit.position.rawZ
    );

    HealthBar healthBar = simUnit?.Get<HealthBar>();

        if (healthBar != null)
        {
            healthBar.UpdateAnimation(Game.UpdateTime);
        }
        if(Input.IsKeyReleased(Keys.E)){simUnit.Get<HealthScript>().Health -= 80;};
}
}

public class SimUnit : SimulationTick{


    public Type type;
    public subType subType;
    public Team team;

    HealthScript healthScript;

     public Grid grid; //Ref para a instancia de grid compartilhada dessa partida
    
    private FixedVector3 _Position = new FixedVector3(0,0,0);
    public FixedVector3 position{
        get{
            return _Position;
        }
        set{
        _Position = (FixedVector3)value;
            UpdateCell();
        }
        
    }
    
    public (int x, int y) cell;

      public void UpdateCell(){
    
    if (grid == null) {return; }
    
    (int x, int y) newCell = grid.GetGridCellWithPosition((FixedVector3)position); // Retorna em forma de numero int em tupla, a celula que a entidade esta atualmente, de acordo com a posicao atual.
    if (newCell == cell) {return;} 
    
    bool chaveExiste = grid.cellContents.ContainsKey((newCell)); //Primeiro, verifica se a celula existe na lista(dicionario)
        if (!chaveExiste) { grid.cellContents[(newCell)] = new List<SimUnit>(); }
        //Depois, adiciona essa entidade a lista de entidades dentro da celula se ja nao estiver
      
       
             List<SimUnit> unidadesNaCelula = grid.cellContents[(newCell)]; 
            if (unidadesNaCelula.Contains(this)) {return;} //Se nao, adiciona a lista de entidades na lista do dicionario
    
    
    grid.cellContents[(newCell)].Add(this);
    
    
        //Remove essa entidade da lista antiga
        if (grid.cellContents.ContainsKey((cell))) {
        grid.cellContents[(cell)].Remove(this);
        }
    cell = newCell;
     
    }

    public void Tick(){}

    public void MatchMakerStart()
    {
     UpdateCell();
    }

    public void InitializeComponents()
    {
        //Inicia o componente de ataque, se existir
        AttackComponent AC = Get<AttackComponent>();
        if (AC != null) { AC.Start(); }
        healthScript = this.Get<HealthScript>();
        if(healthScript != null)
        {
            HealthBar healthBar = new HealthBar();
            components.Add(healthBar);
            healthScript.Start(this);
            healthScript.Health = healthScript.MaxHealth;
            
        }
      
    
    }

    public List<object> components = new List<object>();
    public T Get<T>() where T : class{
    
        foreach (object c in components.ToList()){
            if(c is T){return c as T;}
        }
        return null;
    }
    
    public void Add<A>(A c) where A : class
    {
            components.Add(c);
    }
    
    
    
    
}