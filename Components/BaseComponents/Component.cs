using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using MindsMoba.Entities;
using Stride.Engine;
using Stride.Core;

namespace MindsMoba.Components.BaseComponents;

[DataContract(Inherited = true)]
public abstract class Component 
{
   public SimUnit parent;
}
