package defpackage;

import java.io.Serializable;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k92 implements vq0, Serializable {
    public Function0 a;
    public Object b;

    @Override // defpackage.vq0
    public final Object getValue() {
        Object obj = this.b;
        if (obj != i82.INSTANCE) {
            return obj;
        }
        Function0 function0 = this.a;
        function0.getClass();
        Object objInvoke = function0.invoke();
        this.b = objInvoke;
        this.a = null;
        return objInvoke;
    }

    public final String toString() {
        return this.b != i82.INSTANCE ? String.valueOf(getValue()) : "Lazy value not initialized yet.";
    }
}
