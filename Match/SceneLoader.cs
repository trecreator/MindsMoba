using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Core.Serialization.Contents;
using Stride.Engine;
using System.Drawing;
using Stride.Core;
using ServiceWire;
using SharpFont.MultipleMasters;

namespace MindsMoba.Match;

public class SceneLoader 
{

    private readonly IServiceRegistry services; 
    private ContentManager contentService;
    SceneSystem sceneSystem;
    
     public SceneLoader(IServiceRegistry services)
    {
        this.services = services;
        sceneSystem = services.GetService<SceneSystem>();
        
      
        contentService = services.GetService<ContentManager>();
        
    }
    
    public void EnterMatch(string URL)
    {
       Scene newScene = contentService.Load<Scene>(URL);
       sceneSystem.SceneInstance.RootScene.Children.Clear();
       sceneSystem.SceneInstance.RootScene.Children.Add(newScene);
      
      
    }
    
    public void ExitMatch()
    {
       Scene menuScene = contentService.Load<Scene>("Scenes/Menu");
       sceneSystem.SceneInstance.RootScene.Children.Clear();
       sceneSystem.SceneInstance.RootScene.Children.Add(menuScene);
     
    }
    
    public void InitializeMainMenu()
    {
       //Depois de iniciar tudo que precisa no boot, a cena do menu eh carregada para o jogador poder interagir com o jogo
        sceneSystem.SceneInstance.RootScene.Children.Clear();
        Scene newScene = contentService.Load<Scene>("Scenes/Menu");
        sceneSystem.SceneInstance.RootScene.Children.Add(newScene);
    }
    
}
