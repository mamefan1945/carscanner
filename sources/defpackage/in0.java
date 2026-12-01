package defpackage;

import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract /* synthetic */ class in0 {
    public static hn0 a() {
        return new hn0(null);
    }

    public static final void b(CoroutineContext coroutineContext) {
        fn0 fn0Var = (fn0) coroutineContext.get(fn0.Key);
        if (fn0Var != null && !fn0Var.a()) {
            throw fn0Var.q();
        }
    }

    public static final b00 c(fn0 fn0Var, boolean z, jn0 jn0Var) {
        return fn0Var instanceof pn0 ? ((pn0) fn0Var).K(z, jn0Var) : fn0Var.l(jn0Var.m(), z, new qm0(1, jn0Var, jn0.class, "invoke", "invoke(Ljava/lang/Throwable;)V", 0, (byte) 1));
    }
}
