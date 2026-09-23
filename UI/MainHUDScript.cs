using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using Stride.UI;
using Stride.UI.Controls;
using Stride.UI.Events;
using Silk.NET.OpenXR;
using Stride.Rendering.Sprites;
using Stride.Graphics;
using System.Security.Cryptography.X509Certificates;
using MindsMoba.Match;

namespace MindsMoba;

public class MainHUDScript : SyncScript
{
    Button lockButton;
    private GameContext gameContext;
    private UIComponent uIComponent;
    ImageElement lockButtonImage;
    SpriteFromSheet lockSprite;
    SpriteFromSheet lockSpriteDisabled;
    
    public override void Start()
    {
    
    
       gameContext = Game.Services.GetService<GameContext>();
       uIComponent = Entity.Get<UIComponent>();
       lockButton = uIComponent.Page.RootElement.FindVisualChildOfType<Button>("ToggleLockCameraButton");
       lockButtonImage = uIComponent.Page.RootElement.FindVisualChildOfType<ImageElement>("LockStateImage");
       lockButton.Click += OnLockToggle;
      
       SpriteSheet lockSpriteSheet = Content.Load<SpriteSheet>("UI/MainHUD/CameraSpriteSheet");
      
       lockSpriteDisabled = new SpriteFromSheet{
       Sheet = lockSpriteSheet,
       CurrentFrame = lockSpriteSheet.FindImageIndex("DisabledCamera")
       };
       lockSprite = new SpriteFromSheet
       {
       Sheet = lockSpriteSheet,
       CurrentFrame = lockSpriteSheet.FindImageIndex("Camera")
       };
       
       if(gameContext.isCameraLocked == false)
            {
                gameContext.isCameraLocked = true; 
                lockButtonImage.Source = lockSprite;
            } else {gameContext.isCameraLocked = false;  lockButtonImage.Source = lockSpriteDisabled; }
    }

    public override void Update()
    {
      
    }
    
    public void OnLockToggle(object sender, RoutedEventArgs e)
    {
        if(gameContext.isCameraLocked == false)
            {
                gameContext.isCameraLocked = true; 
                lockButtonImage.Source = lockSprite;
            } else {gameContext.isCameraLocked = false;  lockButtonImage.Source = lockSpriteDisabled; }
    }

    public override void Cancel()
    {
        lockButton.Click -= OnLockToggle;
    }
}
