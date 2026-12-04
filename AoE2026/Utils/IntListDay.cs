namespace AoE2026.Utils;

public abstract class IntListDay : Day {
    public List<int> Input { get; private set; } = null!;
    public override void LoadInput() {
        this.Input = this._inputLoader.LoadIntListInput();
    }
}