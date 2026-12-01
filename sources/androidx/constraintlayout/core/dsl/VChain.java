package androidx.constraintlayout.core.dsl;

import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class VChain extends Chain {
    public final VAnchor b;
    public final VAnchor c;
    public final VAnchor d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public class VAnchor extends Chain.Anchor {
        public VAnchor(VChain vChain, Constraint.VSide vSide) {
            super(Constraint.Side.valueOf(vSide.name()));
        }
    }

    public VChain(String str, String str2) {
        super(str);
        this.b = new VAnchor(this, Constraint.VSide.TOP);
        this.c = new VAnchor(this, Constraint.VSide.BOTTOM);
        this.d = new VAnchor(this, Constraint.VSide.BASELINE);
        this.config = str2;
        this.type = new Helper.HelperType(Helper.typeMap.get(Helper.Type.VERTICAL_CHAIN));
        Map<String, String> mapConvertConfigToMap = convertConfigToMap();
        this.configMap = mapConvertConfigToMap;
        if (mapConvertConfigToMap.containsKey("contains")) {
            Ref.addStringToReferences(this.configMap.get("contains"), this.references);
        }
    }

    public VAnchor getBaseline() {
        return this.d;
    }

    public VAnchor getBottom() {
        return this.c;
    }

    public VAnchor getTop() {
        return this.b;
    }

    public void linkToBaseline(Constraint.VAnchor vAnchor, int i, int i2) {
        VAnchor vAnchor2 = this.d;
        vAnchor2.b = vAnchor;
        vAnchor2.c = i;
        vAnchor2.d = i2;
        this.configMap.put("baseline", vAnchor2.toString());
    }

    public void linkToBottom(Constraint.VAnchor vAnchor, int i, int i2) {
        VAnchor vAnchor2 = this.c;
        vAnchor2.b = vAnchor;
        vAnchor2.c = i;
        vAnchor2.d = i2;
        this.configMap.put("bottom", vAnchor2.toString());
    }

    public void linkToTop(Constraint.VAnchor vAnchor, int i, int i2) {
        VAnchor vAnchor2 = this.b;
        vAnchor2.b = vAnchor;
        vAnchor2.c = i;
        vAnchor2.d = i2;
        this.configMap.put("top", vAnchor2.toString());
    }

    public void linkToBaseline(Constraint.VAnchor vAnchor, int i) {
        linkToBaseline(vAnchor, i, Integer.MIN_VALUE);
    }

    public void linkToBottom(Constraint.VAnchor vAnchor, int i) {
        linkToBottom(vAnchor, i, Integer.MIN_VALUE);
    }

    public void linkToTop(Constraint.VAnchor vAnchor, int i) {
        linkToTop(vAnchor, i, Integer.MIN_VALUE);
    }

    public void linkToBaseline(Constraint.VAnchor vAnchor) {
        linkToBaseline(vAnchor, 0);
    }

    public void linkToBottom(Constraint.VAnchor vAnchor) {
        linkToBottom(vAnchor, 0);
    }

    public void linkToTop(Constraint.VAnchor vAnchor) {
        linkToTop(vAnchor, 0);
    }

    public VChain(String str) {
        super(str);
        this.b = new VAnchor(this, Constraint.VSide.TOP);
        this.c = new VAnchor(this, Constraint.VSide.BOTTOM);
        this.d = new VAnchor(this, Constraint.VSide.BASELINE);
        this.type = new Helper.HelperType(Helper.typeMap.get(Helper.Type.VERTICAL_CHAIN));
    }
}
