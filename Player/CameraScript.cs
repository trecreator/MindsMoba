using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using SharpFont.PostScript;
using SharpDX.Direct3D11;
using SharpFont;
using MindsMoba.Match;

namespace MindsMoba.Player;

public class CameraScript : SyncScript
{
    private GameContext gameContext;

    private float cameraSpeed = 4.5f;
    private float edgeScrollSpeed = 1.5f;
    private double delta;
    
    private float movimentoX = 0f;
    private float movimentoY = 0f;

    private float edgeScrollMinTolerance = 0.05f;
    private float edgeScrollMaxTolerance = 0.95f;
    private Vector2 mousePosition;
    


    public override void Start()
    {
     gameContext = Game.Services.GetService<GameContext>();
    }

    public override void Update()
    {
      
      float velAtual = cameraSpeed;
      delta = Game.UpdateTime.Elapsed.TotalSeconds;
      mousePosition = Input.MousePosition;
      float alvoX = 0f;
      float alvoY = 0f;
      
      if(gameContext.isCameraLocked == false){
      
      //EdgeScroll Movement
      if(mousePosition.X < edgeScrollMinTolerance) //Esquerda
      {
        alvoX = -edgeScrollSpeed;
        
      } 
      
      if(mousePosition.X > edgeScrollMaxTolerance) //Direita
      {
        alvoX = edgeScrollSpeed;
      
      } 
      
      if(mousePosition.Y < edgeScrollMinTolerance) //Baixo
      {
         alvoY =  edgeScrollSpeed;
        
      }
      
      if(mousePosition.Y > edgeScrollMaxTolerance) //Cima
      {
         alvoY =  -edgeScrollSpeed;
       
      } 
      
      float bonus;
      if(Input.IsKeyDown(Keys.LeftShift)){bonus = 3.5f;}else {bonus = 0;};
      
      //WASD Movement
      if(Input.IsKeyDown(Keys.W)){ alvoY += (cameraSpeed + bonus);};
      if(Input.IsKeyDown(Keys.A)){ alvoX -= (cameraSpeed + bonus);};
      if(Input.IsKeyDown(Keys.S)){ alvoY -= (cameraSpeed + bonus);};
      if(Input.IsKeyDown(Keys.D)){ alvoX += (cameraSpeed + bonus);};
      
    movimentoX = MathUtil.Lerp(movimentoX,alvoX,(9.5f * (float)delta));
    movimentoY = MathUtil.Lerp(movimentoY,alvoY,(9.5f * (float)delta));
    
    Vector3 forwardDirection = Entity.Transform.LocalMatrix.Forward;
    forwardDirection.Y = 0;
    forwardDirection.Normalize();
    
    Vector3 rightDirection = Entity.Transform.LocalMatrix.Right;
    rightDirection.Y = 0;
    rightDirection.Normalize();
    
    Entity.Transform.Position += (forwardDirection * movimentoY  * (float)delta);
    Entity.Transform.Position += (rightDirection * movimentoX * (float)delta);
    
        } 
        else //Se a camera for fixa no campeao...
        {
            if(gameContext.playerChampion != null)
            {
             Entity.Transform.Position = gameContext.playerChampion.Transform.Position;
            }
        }
    } 
}
