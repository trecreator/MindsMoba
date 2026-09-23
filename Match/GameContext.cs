using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MindsMoba.Player;
using ServiceWire;
using Stride.Core;
using Stride.Engine;
using Stride.Rendering.Compositing;

namespace MindsMoba.Match;

public class GameContext 
{
    
    public MatchStateEnum matchState {get; private set;}
    public Entity playerChampion;
    private SceneLoader sceneLoader;
    
    public GameContext(IServiceRegistry services)
    {
     this.sceneLoader = services.GetService<SceneLoader>();
    }
    
    //camera
    public bool isCameraLocked = false;
    
    public event Action OnMatchStateChanged;
    
    public void EnterMatch(){
    
        matchState = MatchStateEnum.InMatch;
        OnMatchStateChanged?.Invoke();
        sceneLoader.EnterMatch("Scenes/Valley");
    
    }
    
    public void EnterSelection()
    {
      matchState = MatchStateEnum.UnderSelection;
      OnMatchStateChanged?.Invoke();
    }
    
    public void ExitMatch()
    {
    
        matchState = MatchStateEnum.Menu;
        OnMatchStateChanged?.Invoke();
        sceneLoader.ExitMatch();
    }
}
