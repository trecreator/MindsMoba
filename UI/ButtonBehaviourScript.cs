using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using Stride.UI.Controls;
using Stride.UI.Events;
using Silk.NET.SDL;
using FFmpeg.AutoGen;

namespace MindsMoba;

public class ButtonBehaviourScript
{
    public string textContent;
    public string imageURL;
    
    private Button reference;
    private Action action;
    
    public float fadeTime = 1f;
    public float fadeIntensity = 0.35f;
    public bool fade = true;
    
    public ButtonBehaviourScript(Button reference, Action action)
    {
        this.reference = reference;
        this.action = action;
    }
    
    public void Initialize()
    {
      reference.Click += Clicked;
      
    }
    
    public void Update()
    {
     
    }
    
    public void Clicked(object sender, RoutedEventArgs e)
    {
        action?.Invoke();
    }
    
    public void Unsubscribe()
    {
        reference.Click -= Clicked;
    }
}
