using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using Stride.UI;

namespace MindsMoba.UI;

public class MenuUIScript : SyncScript
{
   
    UIElement menuUIPage;

    public override void Start()
    {
       menuUIPage = Entity.Get<UIComponent>().Page.RootElement;
       
    }

    public override void Update()
    {
       
    }
}
