using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Engine;

namespace MindsMoba.Match;

public class GameContext 
{
    
    public bool inMatch = false;
    public Entity playerChampion;
    
    public event Action OnMatchStateChanged;
    
    public void EnterMatch(){
    
        inMatch = true;
        OnMatchStateChanged?.Invoke();
    
    }
    
    public void ExitMatch(){
    
        inMatch = false;
        OnMatchStateChanged?.Invoke();
    }
}
