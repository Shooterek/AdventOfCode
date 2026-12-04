namespace AoE2026.Utils;

public abstract class LongListDay : Day {
    public List<long> Input { get; private set; } = null!;
    public override void LoadInput() {
        this.Input = this._inputLoader.LoadLongListInput();
    }
}