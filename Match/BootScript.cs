using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;

namespace MindsMoba.Match;

public class BootScript : StartupScript
{


    public override void Start()
    {
        Services.AddService(new GameContext());
    }
}
