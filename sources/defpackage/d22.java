package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class d22 {
    public static final d22 INSTANCE = new d22();
    public static final ThreadLocal a = new ThreadLocal();

    public static m60 a() {
        ThreadLocal threadLocal = a;
        m60 m60Var = (m60) threadLocal.get();
        if (m60Var != null) {
            return m60Var;
        }
        vf vfVar = new vf(Thread.currentThread());
        threadLocal.set(vfVar);
        return vfVar;
    }
}
