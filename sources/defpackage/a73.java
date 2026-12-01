package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a73 extends ym3 {
    public final u53 c;

    public a73(u53 u53Var) {
        super("com.google.android.gms.location.ILocationListener", (byte) 3);
        this.c = u53Var;
    }

    public final void a() {
        this.c.a().notifyListener(new w63(this));
    }
}
