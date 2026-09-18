using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Rendering;
using Stride.Engine;
using Stride.UI.Panels;

namespace MindsMoba.UI;

public class ProgressBar
{
  public Grid grid;
  public Color barColor;
  protected int LarguraMaxima;
  protected RenderGroup RG = Stride.Rendering.RenderGroup.Group26;
}
