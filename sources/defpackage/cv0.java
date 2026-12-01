package defpackage;

import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cv0 {
    public final HashMap a = new HashMap();
    public final HashMap b = new HashMap();
    public final HashMap c = new HashMap();
    public final HashMap d = new HashMap();
    public final HashMap e = new HashMap();

    public final void a(Class cls, String str, dv0 dv0Var) {
        this.c.put(cls, dv0Var);
        if (str != null) {
            this.d.put(str, cls);
            this.e.put(cls, str);
        }
    }

    public final bv0 b(Class cls) {
        HashMap map = this.b;
        RuntimeException runtimeException = (RuntimeException) map.get(cls);
        if (runtimeException != null) {
            throw runtimeException;
        }
        HashMap map2 = this.a;
        bv0 bv0Var = (bv0) map2.get(cls);
        if (bv0Var != null) {
            return bv0Var;
        }
        dv0 dv0Var = (dv0) this.c.get(cls);
        if (dv0Var == null) {
            jj1.g(cls, "The class '", "' does not correspond to a car service");
            return null;
        }
        try {
            bv0 bv0VarA = dv0Var.a();
            map2.put(cls, bv0VarA);
            return bv0VarA;
        } catch (RuntimeException e) {
            map.put(cls, e);
            throw e;
        }
    }
}
