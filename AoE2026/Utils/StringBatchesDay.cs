namespace AoE2026.Utils;

public abstract class StringBatchesDay : Day {
    public List<string> Input { get; private set; } = null!;
    public override void LoadInput() {
        this.Input = this._inputLoader.LoadStringBatches();
    }
}