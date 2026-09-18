using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using Stride.Core;
using SixLabors.ImageSharp;

namespace MindsMoba;

public enum Type{ 

    Unit, Building, Ignore

}

public enum subType
{
    Minion, ChampionPet, Champion, Monster, Dragon
}

public enum AttackType
{

    Melee, Ranged, None, RangedCure, RangedRepair

}

public enum EffectType
{
    IgnoreArmor, Cure, Repair, ApplySlow, ApplyStun, ApplyRoot, HealthBasedDamage, ApplyMovementBonus, ReduceArmor, Demolish, Upgrade
}

public enum Team
{
    Neutral, Blue, Red
}

public enum DamageType
{
    SpellDamage, AreaDamage, BurnDamage
}

[System.Serializable]
public struct TeamConfig
{
    public Team team;
    public Team[] allieds;
}

[System.Serializable]
public struct ApplyEffect
{
    public FixedFloat BaseIntensity; //Dano causado inicialmente ao aplicar o efeito
    public FixedFloat Loop; //Intervalo no qual o restante do dano eh aplicado, respeitando Duration
    public Image EffectIcon; // Imagem do efeito
    public FixedFloat Duration; //Duracao total do efeito
    public bool ApplyCrit; //Se deve aplicar cricito
    public FixedFloat CritBonus; //Porcentagem de critico que deve ser aplicado
    public bool IsConsideredBasicAttack; //Pergunta se deve ser aplicado como um ataque basico
    public FixedFloat Intensity; //Quantidade de cura/dano/...
    public EffectType Effect; //Define se eh uma cura, aplicacao de slow, reducao de Armadura, ...
    public DamageType DamageType; //Tipo do dano
}

public struct BulletData
{
    public FixedFloat InitialVelocity;
    public FixedFloat Velocity;
    public bool isHoming;
    public Entity HomingTarget;
    public FixedFloat Acceleration;
    public FixedFloat AccelerationInterval;
}

public enum status
{
    Failed, Sucess, Canceled, Blocked
}
[DataContract]
public struct FixedFloat
{

    public const int SHIFT = 16;
    private long raw; 
    
    
    [DataMember]
    public float Value
    {
        get => (float)this;
        set => this = (FixedFloat)value;
    }

    public static implicit operator FixedFloat(int value) 
    {
        FixedFloat f = new FixedFloat();
        f.raw = (long)value << SHIFT;
        return f;
    }

    public static implicit operator FixedFloat(float value)
    {
        FixedFloat f = new FixedFloat();
        f.raw = (long)(value * (1 << SHIFT));
        return f;
    }

    public static implicit operator FixedFloat(double value)
    {
        FixedFloat f = new FixedFloat();
        f.raw = (long)(value * (1 << SHIFT));
        return f;
    }

    public static implicit operator float(FixedFloat f)
    {
        return (float)f.raw / (1 << SHIFT);
    }

    public static FixedFloat operator +(FixedFloat a, FixedFloat b)
    {
        FixedFloat result = new FixedFloat();
        result.raw = a.raw + b.raw;
        return result;
    }

    public static FixedFloat operator -(FixedFloat a, FixedFloat b)
    {
        FixedFloat result = new FixedFloat();
        result.raw = a.raw - b.raw;
        return result;
    }

    public static FixedFloat operator *(FixedFloat a, FixedFloat b)
    {
        FixedFloat result = new FixedFloat();
        result.raw = a.raw * b.raw >> SHIFT;
        return result;
    }

    public static FixedFloat operator /(FixedFloat a, FixedFloat b)
    {
        if(a.raw == 0){return (FixedFloat)0;}
        if(b.raw == 0){return (FixedFloat)0;}
        
        
        FixedFloat result = new FixedFloat();
        
        result.raw = (int)(((long)a.raw << SHIFT) / b.raw);
        return result;
    }

    public FixedFloat Ceil(){
    long resultado = (int)this.raw;
    long mask = (1L << SHIFT) - 1;
    long fracao = raw & mask;
    if (fracao != 0){
    return this.ToInt() + 1;
    }
    return this.ToInt();
    }

    public static bool operator >(FixedFloat a, FixedFloat b) => a.raw > b.raw;
    public static bool operator <(FixedFloat a, FixedFloat b) => a.raw < b.raw;
    public static bool operator ==(FixedFloat a, FixedFloat b) => a.raw == b.raw;
    public static bool operator !=(FixedFloat a, FixedFloat b) => a.raw != b.raw;
    public static bool operator <=(FixedFloat a, FixedFloat b) => a.raw <= b.raw;
    public static bool operator >=(FixedFloat a, FixedFloat b) => a.raw >= b.raw;

    public override bool Equals(object obj) => obj is FixedFloat other && raw == other.raw;
    public override int GetHashCode() => raw.GetHashCode();

    public override string ToString() {

        float resultado = (float)this;
        return resultado.ToString();
    }
    
    public int ToInt(){
    return (int)(raw >> SHIFT);
    }
}
[DataContract]
public struct FixedVector3
{

    public FixedFloat rawX;
    public FixedFloat rawY;
    public FixedFloat rawZ;

    public FixedVector3(FixedFloat x, FixedFloat y, FixedFloat z){
    
        rawX = x;
        rawY = y;
        rawZ = z;
   
    }
    
    public static FixedVector3 operator /(FixedVector3 x, FixedVector3 y){
     
     FixedFloat resultX = x.rawX / y.rawX;
     FixedFloat resultY = x.rawY / y.rawY;
     FixedFloat resultZ = x.rawZ / y.rawZ;
     FixedVector3 result = new FixedVector3(resultX, resultY, resultZ);
     
     return result;
    }   

     public static FixedVector3 operator /(FixedVector3 x, FixedFloat y){
     
     FixedFloat resultX = x.rawX / y;
     FixedFloat resultY = x.rawY / y;
     FixedFloat resultZ = x.rawZ / y;
     FixedVector3 result = new FixedVector3(resultX, resultY, resultZ);
     
     return result;
    }  
    
    public static FixedVector3 operator -(FixedVector3 x, FixedVector3 y){
    
    FixedFloat resultX =  x.rawX - y.rawX;
    FixedFloat resultY =  x.rawY - y.rawY;
    FixedFloat resultZ =  x.rawZ - y.rawZ;
    
    FixedVector3 result = new FixedVector3(resultX, resultY, resultZ);
    
    return result;
    }
    
    public static FixedVector3 operator *(FixedVector3 a, FixedVector3 b){
    
    FixedFloat x = a.rawX * b.rawX;
    FixedFloat y = a.rawY * b.rawY;
    FixedFloat z = a.rawZ * b.rawZ;
    
    return new FixedVector3(x, y, z);
    }

    public static bool operator >(FixedVector3 a, FixedVector3 b) => a.rawX > b.rawX;
    public static bool operator <(FixedVector3 a, FixedVector3 b) => a.rawX < b.rawX;
    public static bool operator ==(FixedVector3 a, FixedVector3 b) => a.rawX == b.rawX && a.rawY == b.rawY && a.rawZ == b.rawZ;
    public static bool operator !=(FixedVector3 a, FixedVector3 b) => a.rawX != b.rawX;


    public override bool Equals(object obj) => obj is FixedVector3 other && rawX == other.rawX;
}

public static class MathFunctions
{
        public static FixedFloat GetDistance(FixedVector3 x, FixedVector3 y)
        {

            FixedFloat resultx = x.rawX - y.rawX;
            resultx = resultx * resultx;

            FixedFloat resulty = x.rawY - y.rawY;
            resulty = resulty * resulty;

            FixedFloat resultz = x.rawZ - y.rawZ;
            resultz = resultz * resultz;

            FixedFloat resultAll = resultx + resulty + resultz;
           

            if (resultAll <= (FixedFloat)0)
            {
                return (FixedFloat)0; //Se a soma for 0 ou negativa, a distancia eh zero
            }

            FixedFloat guess = resultAll / (FixedFloat)2;
            FixedFloat lastGuess;
            for (int i = 0; i < 8; i++)
            {
                lastGuess = guess;
                guess = (guess + (resultAll / guess)) / (FixedFloat)2;

                if (guess == lastGuess) break;
            }
            return guess;
        }
        
        public static FixedFloat GetDistanceSquared(FixedVector3 x, FixedVector3 y){
        
        FixedFloat resultx = x.rawX - y.rawX;
        resultx = resultx * resultx;

        FixedFloat resulty = x.rawY - y.rawY;
        resulty = resulty * resulty;

        FixedFloat resultz = x.rawZ - y.rawZ;
        resultz = resultz * resultz;

        FixedFloat resultAll = resultx + resulty + resultz;
        
        return resultAll;
        }
}
