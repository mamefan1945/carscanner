package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bj3 {
    public Object a;
    public rl3 b;
    public km3 c;
    public boolean d;

    public final void a(Object obj) {
        this.d = true;
        rl3 rl3Var = this.b;
        if (rl3Var != null) {
            zk3 zk3Var = rl3Var.b;
            zk3Var.getClass();
            if (obj == null) {
                obj = pi3.g;
            }
            if (pi3.f.t(zk3Var, null, obj)) {
                pi3.c(zk3Var);
                this.a = null;
                this.b = null;
                this.c = null;
            }
        }
    }

    public final void finalize() {
        km3 km3Var;
        rl3 rl3Var = this.b;
        if (rl3Var != null && !rl3Var.b.isDone()) {
            rl3Var.b(new n("The completer object was garbage collected - this future would otherwise never complete. The tag was: ".concat(String.valueOf(this.a)), (byte) 4));
        }
        if (this.d || (km3Var = this.c) == null) {
            return;
        }
        km3Var.h(null);
    }
}
