package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class q90 {
    public final zi1 a;
    public final int b;
    public final int c;

    public q90(zi1 zi1Var, int i, int i2) {
        this.a = zi1Var;
        this.b = i;
        this.c = i2;
    }

    public abstract StringBuilder a(StringBuilder sb);

    public String toString() {
        return a(new StringBuilder(128)).toString();
    }
}
