package defpackage;

import android.util.Pair;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rc1 extends qc1 {
    public final ln b;
    public final ln c;
    public final Function2 d;

    public rc1(ln lnVar, ln lnVar2, Function2 function2) {
        super(pj1.a(Pair.class));
        this.b = lnVar;
        this.c = lnVar2;
        this.d = function2;
    }

    @Override // defpackage.qc1
    public final boolean a(Object obj, Object obj2) {
        Pair pair = (Pair) obj2;
        Object obj3 = pair.first;
        aj2.c(this.b, obj3);
        Object obj4 = pair.second;
        aj2.c(this.c, obj4);
        return ((Boolean) this.d.invoke(obj3, obj4)).booleanValue();
    }

    public final int hashCode() {
        return this.d.hashCode();
    }

    public final String toString() {
        tq0 tq0Var = (tq0) this.d;
        pj1.a.getClass();
        return uj1.a(tq0Var);
    }
}
