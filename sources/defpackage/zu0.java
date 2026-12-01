package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class zu0 extends at {
    @Override // defpackage.at
    public final at H(int i) {
        uy1.b(1);
        return this;
    }

    public abstract zu0 getImmediate();

    @Override // defpackage.at
    public String toString() {
        zu0 immediate;
        String str;
        uz uzVar = uz.INSTANCE;
        zu0 zu0Var = av0.dispatcher;
        if (this == zu0Var) {
            str = "Dispatchers.Main";
        } else {
            try {
                immediate = zu0Var.getImmediate();
            } catch (UnsupportedOperationException unused) {
                immediate = null;
            }
            str = this == immediate ? "Dispatchers.Main.immediate" : null;
        }
        if (str != null) {
            return str;
        }
        return getClass().getSimpleName() + '@' + gw.f(this);
    }
}
