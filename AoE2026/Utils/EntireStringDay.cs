namespace AoE2026.Utils;

public abstract class EntireStringDay : Day {
    public string Input { get; private set; } = null!;
    public override void LoadInput() {
        this.Input = this._inputLoader.LoadEntireString();
    }
}