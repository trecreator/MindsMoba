using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using MindsMoba.Entities;

namespace MindsMoba.Interfaces;



    public interface  ColliderEvents {

        void OnEntitiesEnter(List<SimUnit>entidades);
        void OnEntitiesStay(List<SimUnit>entidades);
        void OnEntitiesLeave(List<SimUnit>entidades);
        
    }
