package androidx.constraintlayout.core.dsl;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class Guideline extends Helper {
    public int a;
    public int b;
    public float c;

    public Guideline(String str) {
        super(str, new Helper.HelperType(""));
        this.a = Integer.MIN_VALUE;
        this.b = Integer.MIN_VALUE;
        this.c = Float.NaN;
    }

    public int getEnd() {
        return this.b;
    }

    public float getPercent() {
        return this.c;
    }

    public int getStart() {
        return this.a;
    }

    public void setEnd(int i) {
        this.b = i;
        this.configMap.put("end", String.valueOf(i));
    }

    public void setPercent(float f) {
        this.c = f;
        this.configMap.put("percent", String.valueOf(f));
    }

    public void setStart(int i) {
        this.a = i;
        this.configMap.put("start", String.valueOf(i));
    }
}
