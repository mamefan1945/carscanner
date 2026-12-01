package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b13 implements Runnable {
    public final r43 a;
    public final t33 b;

    public b13(r43 r43Var, t33 t33Var) {
        this.a = r43Var;
        this.b = t33Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        if (this.a.a != this) {
            return;
        }
        t33 t33Var = this.b;
        if (p13.g.z(this.a, this, r43.g(t33Var))) {
            r43.i(this.a);
        }
    }
}
