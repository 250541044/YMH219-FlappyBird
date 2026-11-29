namespace BeeEscape.Game;

/// <summary>
/// Demo modu: oyunu kendi kendine oynatan basit yapay zekâ.
/// Arının alt kenarı, sıradaki engelin boşluğundaki hedef çizginin altına
/// düştüğünde kanat çırpar. Demo modunda yapılan skorlar rekor sayılmaz.
/// </summary>
public sealed class AutoPilot
{
    private const float FlapCooldown = 0.18f;
    private float _cooldown;

    public bool IsEnabled { get; set; }

    public void Update(GameEngine engine, float deltaTime)
    {
        if (!IsEnabled) return;

        if (engine.State == GameState.Ready)
        {
            engine.Flap();
            return;
        }

        if (engine.State != GameState.Running) return;

        _cooldown -= deltaTime;

        Bee bee = engine.Bee;
        PillarPair? next = engine.Pillars
            .Where(p => p.X + p.Width > bee.X)
            .OrderBy(p => p.X)
            .FirstOrDefault();

        float targetY = next is null
            ? engine.FieldSize.Height * 0.45f
            : next.GapTop + Math.Min(Math.Max(next.GapHeight * 0.62f, bee.Height + 70f), next.GapHeight - 12f);

        float distanceBelow = bee.Y + bee.Height - targetY;

        // Hedefin altındaysa ve düşüyorsa kanat çırp; hedefin çok altındaysa
        // yükselirken de çırparak daha hızlı tırman.
        bool shouldFlap = distanceBelow > 0 && (bee.VelocityY > 0 || distanceBelow > 45f);
        if (_cooldown <= 0 && shouldFlap)
        {
            engine.Flap();
            _cooldown = FlapCooldown;
        }
    }
}
