using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using System.ComponentModel;
using MindsMoba.Entities;

namespace MindsMoba.Types;

public class Grid{

int cellSize = 250;

public (int x, int y) GetGridCellWithPosition(FixedVector3 Position){
    
FixedFloat rawX = Position.rawX / (FixedFloat)cellSize;
FixedFloat rawY = Position.rawY / (FixedFloat)cellSize;

int resultX = rawX.ToInt();
int resultY = rawY.ToInt();

return ((int)resultX, (int)resultY);
}

public Dictionary<(int x, int y), List<SimUnit>> cellContents = new Dictionary<(int x, int y), List<SimUnit>>();

public List<SimUnit> GetEntitiesInCell(int x, int y){

if (cellContents.ContainsKey((x, y)))
{
List<SimUnit> entidadesNaCelula = cellContents[(x, y)];
return entidadesNaCelula;
} else 
{
List<SimUnit>entidadesNaCelula = null;
return entidadesNaCelula;
}

}

    public List<SimUnit> GetEntitiesInRadius(int radius, FixedVector3 position, bool ignoreSelf, SimUnit owner){
    
        FixedFloat raio = (FixedFloat)radius / (FixedFloat)cellSize;
        FixedFloat novoRaio = raio.Ceil();
        (int x, int y)celulaCentral = GetGridCellWithPosition(position);
        List<SimUnit>listaEntidadesCapturadas = [];
        int raioInt = novoRaio.ToInt();
        
            for (int x = celulaCentral.x - raioInt; x <= celulaCentral.x + raioInt; x++){
            
                for (int y = celulaCentral.y - raioInt; y <= celulaCentral.y + raioInt; y++){
                
                List<SimUnit> Entidades = GetEntitiesInCell(x, y);
                if (Entidades != null){
                if (ignoreSelf && Entidades.Contains(owner)){
                Entidades.Remove(owner);
            
                }
                listaEntidadesCapturadas.AddRange(Entidades);
                 }
            }
            }
        
        return listaEntidadesCapturadas;
    }
    
}