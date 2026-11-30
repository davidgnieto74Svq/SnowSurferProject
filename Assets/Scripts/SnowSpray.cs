using UnityEngine;

// Ajustes de las partículas de nieve (la tabla del jugador y las bolas de nieve).
// El sistema de partículas se configura por código, así todos los sprays se ven igual
// y no hay que cambiar muchos valores a mano en el Inspector.
public static class SnowSpray
{
    // size: número más grande = copos más grandes y más rápidos
    // rate: partículas por segundo
    public static void Setup(ParticleSystem particles, float size, float rate)
    {
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = particles.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f * size, 6f * size);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f * size, 0.42f * size);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(Color.white, new Color(0.78f, 0.9f, 1f));
        // La nieve cae haciendo un arco
        main.gravityModifier = 1.2f;
        // Las partículas se quedan atrás cuando el jugador avanza
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        // La escala del padre no cambia el tamaño de los copos
        main.scalingMode = ParticleSystemScalingMode.Shape;
        main.maxParticles = 500;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = true;
        emission.rateOverTime = rate;

        // Cono pequeño hacia atrás y un poco hacia arriba
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 28f;
        shape.radius = 0.25f * size;

        // Se desvanecen al final de su vida
        ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
        color.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.85f, 0.93f, 1f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.5f), new GradientAlphaKey(0f, 1f) });
        color.color = fade;

        // Crecen un poco al principio (como un soplo de nieve en polvo) y encogen al final
        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.6f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0.3f)));

        // Un poco de movimiento al azar para que parezca nieve en polvo y no bolitas
        ParticleSystem.NoiseModule noise = particles.noise;
        noise.enabled = true;
        noise.strength = 0.6f * size;
        noise.frequency = 1.2f;

        // Copos redondos y suaves (en vez de cuadrados): dibujo de Assets/Resources/SnowParticle.png
        Sprite flake = Resources.Load<Sprite>("SnowParticle");
        if (flake != null)
        {
            ParticleSystem.TextureSheetAnimationModule sheet = particles.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Sprites;
            while (sheet.spriteCount > 0) sheet.RemoveSprite(0);
            sheet.AddSprite(flake);
        }
    }

    // Una explosión de nieve (una roca o una bola que se rompe, un destello al coger un copo).
    // El objeto se borra solo cuando terminan las partículas.
    public static void Burst(Vector3 position, int amount, float size, Color color)
    {
        ParticleSystem particles = Create("Snow Burst", size, 0f);
        particles.transform.position = position;

        ParticleSystem.MainModule main = particles.main;
        main.loop = false;
        main.startColor = color;
        main.gravityModifier = 0.6f;

        // En todas las direcciones
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.5f * size;

        particles.Emit(amount);
        Object.Destroy(particles.gameObject, 2f);
    }

    // Crea un objeto nuevo de spray (lo usan las bolas de nieve, que no tienen uno en la escena).
    // Coge el material de las partículas de otro sistema de partículas de la escena.
    public static ParticleSystem Create(string name, float size, float rate)
    {
        GameObject spray = new GameObject(name);
        ParticleSystem particles = spray.AddComponent<ParticleSystem>();
        ParticleSystemRenderer renderer = spray.GetComponent<ParticleSystemRenderer>();

        foreach (ParticleSystemRenderer other in Object.FindObjectsByType<ParticleSystemRenderer>())
        {
            if (other != renderer && other.sharedMaterial != null)
            {
                renderer.sharedMaterial = other.sharedMaterial;
                renderer.sortingLayerID = other.sortingLayerID;
                break;
            }
        }
        // Delante del terreno
        renderer.sortingOrder = 7;

        Setup(particles, size, rate);
        return particles;
    }
}
