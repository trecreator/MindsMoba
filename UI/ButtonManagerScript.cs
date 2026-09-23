using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using Stride.UI.Controls;
using Stride.UI;
using MindsMoba.Match;

namespace MindsMoba.UI;

public class ButtonManagerScript : SyncScript
{

    private List<ButtonBehaviourScript>buttons = new List<ButtonBehaviourScript>();
    private UIPage uiComponent;
    //para o lucas do futuro: aq eu preciso criar uma action para cada acao diferente que eu for querer fazer e passar para o 
    //botao de acordo com o nome dele. Se o nome for FindMatchButton, eu vinculo o botao a action customizada

    public override void Start()
    {
        uiComponent = Entity.Get<UIComponent>().Page;
        var rootElement = uiComponent.RootElement;
     
        foreach(Button b in rootElement.FindVisualChildrenOfType<Button>())
        {
            
            buttons.Add(new ButtonBehaviourScript(b));
        
        }
        //Duvida: aqui precisaria disso? Game.Services.GetService<GameContext>().OnMatchStateChanged += Cancel;
    }
    
    public override void Update()
    {
      
    }

    public override void Cancel()
    {
        foreach(ButtonBehaviourScript b in buttons){b.Unsubscribe();}
    }
 
}
