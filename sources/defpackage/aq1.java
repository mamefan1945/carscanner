package defpackage;

import java.io.Serializable;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class aq1 implements vq0, Serializable {
    public static final zp1 Companion = new zp1();
    public static final /* synthetic */ long c = qb.a.objectFieldOffset(aq1.class.getDeclaredField("b"));
    public volatile Function0 a;
    public volatile Object b;

    @Override // defpackage.vq0
    public final Object getValue() {
        aq1 aq1Var;
        Object obj = this.b;
        i82 i82Var = i82.INSTANCE;
        if (obj != i82Var) {
            return obj;
        }
        Function0 function0 = this.a;
        if (function0 != null) {
            Object objInvoke = function0.invoke();
            while (true) {
                aq1Var = this;
                if (qb.a.compareAndSwapObject(aq1Var, c, i82Var, objInvoke)) {
                    aq1Var.a = null;
                    return objInvoke;
                }
                if (qb.a.getObjectVolatile(aq1Var, c) == i82Var) {
                    this = aq1Var;
                }
            }
        } else {
            aq1Var = this;
        }
        return aq1Var.b;
    }

    public final String toString() {
        return this.b != i82.INSTANCE ? String.valueOf(getValue()) : "Lazy value not initialized yet.";
    }
}
