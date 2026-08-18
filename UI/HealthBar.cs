using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Stride.Core.Diagnostics;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using MindsMoba.Components;
using Stride.UI;
using Stride.UI.Panels;
using MindsMoba.Entities;
using MindsMoba.Types;
using Serilog;


namespace MindsMoba.UI;


public class HealthBar : ProgressBar
{

    SimUnit simUnit;
    EntityScript entityScript;
    HealthScript healthScript;
    Stride.UI.Panels.Grid fillGrid;

        public void Initialize(EntityScript parent)
        { 
           simUnit = parent.simUnit;
           entityScript = parent;
            if (simUnit != null && entityScript != null)
            {

             UIComponent uiComponent = entityScript.uiComponentRef;
             healthScript = simUnit.Get<HealthScript>();
             Log.Information($"uiComponente é null? {uiComponent == null}");
            Log.Information("OOOOIIII");
             if (uiComponent != null)
             {
                Log.Information($"uiComponent.Page é null? {uiComponent.Page == null}");
             }
             
             if(uiComponent != null && uiComponent.Page != null){
                var rootElement = uiComponent.Page.RootElement;
                if (rootElement != null)
                {
                    fillGrid = rootElement.FindVisualChildOfType<Stride.UI.Panels.Grid>("FillGrid");
                }
             }
            };
            
         UpdateData();
        }
        
        
        

    public void UpdateData() //metodo chamado por healthScript ou CombatScript quando relevante
    {
        if (simUnit == null || healthScript == null || entityScript == null){ Log.Error("UPDATEDATA FALHOU"); return; }
        FixedFloat health = healthScript.Health;
        FixedFloat maxHealth = healthScript.MaxHealth;
        FixedFloat percent = (FixedFloat)health / (FixedFloat)maxHealth;
        Log.Debug(health.ToString());

        if(fillGrid != null){
            fillGrid.ColumnDefinitions[0].SizeValue = percent;
            fillGrid.ColumnDefinitions[1].SizeValue = 1f - percent;
        }

    }

}
