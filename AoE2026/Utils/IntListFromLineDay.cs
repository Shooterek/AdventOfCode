namespace AoE2026.Utils;

public abstract class IntListFromLineDay : Day {
    public List<int> Input { get; private set; } = null!;

    public virtual string Separator { private get; set; } = ",";
    public override void LoadInput() {
        this.Input = this._inputLoader.LoadIntListFromOneLine(this.Separator);
    }
}