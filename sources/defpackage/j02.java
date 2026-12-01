package defpackage;

import java.io.Serializable;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j02 implements vq0, Serializable {
    public Function0 a;
    public volatile Object b;
    public final Object c;

    public j02(Function0 function0) {
        function0.getClass();
        this.a = function0;
        this.b = i82.INSTANCE;
        this.c = this;
    }

    @Override // defpackage.vq0
    public final Object getValue() {
        Object objInvoke;
        Object obj = this.b;
        i82 i82Var = i82.INSTANCE;
        if (obj != i82Var) {
            return obj;
        }
        synchronized (this.c) {
            objInvoke = this.b;
            if (objInvoke == i82Var) {
                Function0 function0 = this.a;
                function0.getClass();
                objInvoke = function0.invoke();
                this.b = objInvoke;
                this.a = null;
            }
        }
        return objInvoke;
    }

    public final String toString() {
        return this.b != i82.INSTANCE ? String.valueOf(getValue()) : "Lazy value not initialized yet.";
    }
}
