package defpackage;

import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sc1 extends qc1 {
    public final Function1 b;

    public sc1(ln lnVar, Function1 function1) {
        super(lnVar);
        this.b = function1;
    }

    @Override // defpackage.qc1
    public final boolean a(Object obj, Object obj2) {
        return ((Boolean) this.b.invoke(obj2)).booleanValue();
    }

    public final int hashCode() {
        return this.b.hashCode();
    }

    public final String toString() {
        tq0 tq0Var = (tq0) this.b;
        pj1.a.getClass();
        return uj1.a(tq0Var);
    }
}
