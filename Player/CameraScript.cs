using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;

namespace MindsMoba.Player;

public class CameraScript : SyncScript
{
    private float cameraSpeed => 1f * (float)delta;
    private float edgeScrollSpeed => 0.5f * (float)delta;
    private double delta;
    
    public bool LockInChamp = false;
    private float edgeScrollMinTolerance = 0.05f;
    private float edgeScrollMaxTolerance = 0.95f;
    private Vector2 mousePosition;
    
    private CameraComponent camera;

    public override void Start()
    {
       camera = Entity.Get<CameraComponent>();
    }

    public override void Update()
    {
      delta = Game.UpdateTime.Elapsed.TotalSeconds;
      mousePosition = Input.MousePosition;
      
      if(LockInChamp == false){
      
      //EdgeScroll Movement
      if(mousePosition.X < edgeScrollMinTolerance) //Superior
      {
        Entity.Transform.Position.X -= (edgeScrollSpeed);
      } 
      
      if(mousePosition.X > edgeScrollMaxTolerance) //Inferior
      {
        Entity.Transform.Position.X += edgeScrollSpeed;
      }
      
      if(mousePosition.Y < edgeScrollMinTolerance) //Esquerda
      {
        Entity.Transform.Position.Z += edgeScrollSpeed;
      }
      
      if(mousePosition.Y > edgeScrollMaxTolerance) //Direita
      {
        Entity.Transform.Position.Z -= edgeScrollSpeed;
      }
      
      //WASD Movement
      if(Input.IsKeyDown(Keys.W)){Entity.Transform.Position.X -= cameraSpeed; };
      if(Input.IsKeyDown(Keys.A)){Entity.Transform.Position.Z -= cameraSpeed; };
      if(Input.IsKeyDown(Keys.S)){Entity.Transform.Position.X += cameraSpeed; };
      if(Input.IsKeyDown(Keys.D)){Entity.Transform.Position.Z += cameraSpeed; };
      };
      
      //LEMBRAR DE ADD ESSE SCRIPT NO OBJETO DA CAMERA
    }
}
