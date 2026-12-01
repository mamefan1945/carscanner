package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q23 implements x23 {
    public static final Object c = new Object();
    public volatile x23 a;
    public volatile Object b = c;

    public q23(x23 x23Var) {
        this.a = x23Var;
    }

    public static q23 b(x23 x23Var) {
        if (x23Var instanceof q23) {
            return (q23) x23Var;
        }
        x23Var.getClass();
        return new q23(x23Var);
    }

    public static x23 c(x23 x23Var) {
        return x23Var instanceof q23 ? x23Var : new q23(x23Var);
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public final Object mo70a() {
        Object objMo70a;
        Object obj = this.b;
        Object obj2 = c;
        if (obj != obj2) {
            return obj;
        }
        synchronized (this) {
            try {
                objMo70a = this.b;
                if (objMo70a == obj2) {
                    objMo70a = this.a.mo70a();
                    Object obj3 = this.b;
                    if (obj3 != obj2 && obj3 != objMo70a) {
                        String strValueOf = String.valueOf(obj3);
                        String strValueOf2 = String.valueOf(objMo70a);
                        StringBuilder sb = new StringBuilder(strValueOf.length() + 118 + strValueOf2.length());
                        sb.append("Scoped provider was invoked recursively returning different results: ");
                        sb.append(strValueOf);
                        sb.append(" & ");
                        sb.append(strValueOf2);
                        sb.append(". This is likely due to a circular dependency.");
                        throw new IllegalStateException(sb.toString());
                    }
                    this.b = objMo70a;
                    this.a = null;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return objMo70a;
    }
}
