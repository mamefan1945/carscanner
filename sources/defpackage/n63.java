package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n63 extends lm3 {
    public final u53 c;

    public n63(u53 u53Var) {
        super("com.google.android.gms.location.ILocationCallback", (byte) 3);
        this.c = u53Var;
    }

    public final void d() {
        this.c.a().notifyListener(new i63(this));
    }
}
