using MindsMoba.Components.BaseComponents;
using MindsMoba.Entities;
using MindsMoba.Interfaces;
using MindsMoba.Match;
using MindsMoba.Types;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace MindsMoba.Components;

public class SphereCollider : Collider
{
  
  
  
  
   
   
    public void Tick(){

                entitiesInRange.RemoveAll(e =>
                {
                    FixedFloat radiusFixed = (FixedFloat)radius;
                    if (complexDist){
                    FixedFloat dist = MathFunctions.GetDistance(e.Get<EntityScript>().simUnit.position, position);
                
                    return dist > radiusFixed;
                    }
                    FixedFloat distResult = MathFunctions.GetDistanceSquared(e.Get<EntityScript>().simUnit.position, position);
                    return distResult > (FixedFloat)radius * (FixedFloat)radius;
                });
    
        }
    
   
    
}
