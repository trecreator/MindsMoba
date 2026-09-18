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
using Stride.UI.Controls;
using System.Dynamic;
using System.Runtime.CompilerServices;
using SharpFont.PostScript;
using MindsMoba.Match;
using Stride.Games;


namespace MindsMoba.UI;


public class HealthBar : ProgressBar
{
    
    
    ImageElement fillImage;
    ImageElement fillAnimatedImage;
    SimUnit simUnit;
    EntityScript entityScript;
    HealthScript healthScript;
    Stride.UI.Panels.Grid fillGrid;
    public EntityScript parent;

 
    private float targetPercent = 1f;
    private float animatedPercent = 1f;
    private float animationSpeed = 0.8f;

        public void Initialize(EntityScript owner)
        {
          
           
           parent = owner;
           LarguraMaxima = 635;
           simUnit = parent.simUnit;
           entityScript = parent;
            if (simUnit != null && entityScript != null)
            {

             UIComponent uiComponent = entityScript.uiComponentRef;
             healthScript = simUnit.Get<HealthScript>();
             
             if(uiComponent != null && uiComponent.Page != null){
                var rootElement = uiComponent.Page.RootElement;
                if (rootElement != null)
                {
                    fillGrid = rootElement.FindVisualChildOfType<Stride.UI.Panels.Grid>("FillGrid");
                    if (fillGrid != null)
                    {
                        fillImage = fillGrid.FindVisualChildOfType<ImageElement>("IE");
                        fillAnimatedImage = fillGrid.FindVisualChildOfType<ImageElement>("AnimationBar");
                    
                    
                        if(fillImage != null){
                        fillImage.MinimumWidth = 0;
                        fillImage.MaximumWidth = LarguraMaxima;
                            fillImage.Color = barColor;
                        };
                    };
                }
             }
             uiComponent.RenderGroup = RG;
            };
         
         UpdateData();
        }
        
        
        

    public void UpdateData()
{
      if (simUnit == null || healthScript == null || entityScript == null){Log.Debug("Erro ao atualizar barra de vida: UpdateData, null refs"); return; }
    
        FixedFloat health = healthScript.Health;
        FixedFloat maxHealth = healthScript.MaxHealth;
        FixedFloat percent = (FixedFloat)health / (FixedFloat)maxHealth;
        

   





targetPercent = percent;


        
    if (simUnit == null || healthScript == null || entityScript == null || fillImage == null)
        return;
   
    if (maxHealth <= 0)
    {
        fillImage.Width = 0;
        return;
    }
    
    
    
    
    targetPercent = percent;

    float width = LarguraMaxima * (float)percent;
    fillImage.Width = width;
    
    

    
}

public void UpdateAnimation(GameTime gameTime)
{
     

    float deltaTime = (float)gameTime.Elapsed.TotalSeconds;

    if (fillAnimatedImage == null)
        return;

    float difference = targetPercent - animatedPercent;
    float movement = animationSpeed * deltaTime;

  
    

    if (MathF.Abs(difference) <= movement)
    {
        animatedPercent = targetPercent;
    }
    else
    {
        animatedPercent += MathF.Sign(difference) * movement;
    }

    fillAnimatedImage.Width = LarguraMaxima * animatedPercent;
  
}






}