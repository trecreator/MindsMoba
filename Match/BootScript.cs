using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using Stride.Core;
using Stride.Core.Serialization.Contents;

namespace MindsMoba.Match;

public class BootScript : StartupScript
{
    public override void Start()
    {
        Services.AddService(new SceneLoader(Services)); //Nao alterar a ordem dos servicos
        Services.AddService(new GameContext(Services));
        
       
    }
}
