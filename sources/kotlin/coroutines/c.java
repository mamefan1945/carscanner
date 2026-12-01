package kotlin.coroutines;

import defpackage.im0;
import defpackage.ip;
import java.io.Serializable;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class c implements CoroutineContext, Serializable {
    public final CoroutineContext a;
    public final g b;

    public c(g gVar, CoroutineContext coroutineContext) {
        coroutineContext.getClass();
        this.a = coroutineContext;
        this.b = gVar;
    }

    public final boolean equals(Object obj) {
        boolean zC;
        if (this == obj) {
            return true;
        }
        if (obj instanceof c) {
            c cVar = (c) obj;
            int i = 2;
            c cVar2 = cVar;
            int i2 = 2;
            while (true) {
                CoroutineContext coroutineContext = cVar2.a;
                cVar2 = coroutineContext instanceof c ? (c) coroutineContext : null;
                if (cVar2 == null) {
                    break;
                }
                i2++;
            }
            c cVar3 = this;
            while (true) {
                CoroutineContext coroutineContext2 = cVar3.a;
                cVar3 = coroutineContext2 instanceof c ? (c) coroutineContext2 : null;
                if (cVar3 == null) {
                    break;
                }
                i++;
            }
            if (i2 == i) {
                while (true) {
                    g gVar = this.b;
                    if (!im0.c(cVar.get(gVar.getKey()), gVar)) {
                        zC = false;
                        break;
                    }
                    CoroutineContext coroutineContext3 = this.a;
                    if (!(coroutineContext3 instanceof c)) {
                        coroutineContext3.getClass();
                        g gVar2 = (g) coroutineContext3;
                        zC = im0.c(cVar.get(gVar2.getKey()), gVar2);
                        break;
                    }
                    this = (c) coroutineContext3;
                }
                if (zC) {
                    return true;
                }
            }
        }
        return false;
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final Object fold(Object obj, Function2 function2) {
        function2.getClass();
        return function2.invoke(this.a.fold(obj, function2), this.b);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final g get(CoroutineContext.Key key) {
        key.getClass();
        while (true) {
            g gVar = this.b.get(key);
            if (gVar != null) {
                return gVar;
            }
            CoroutineContext coroutineContext = this.a;
            if (!(coroutineContext instanceof c)) {
                return coroutineContext.get(key);
            }
            this = (c) coroutineContext;
        }
    }

    public final int hashCode() {
        return this.b.hashCode() + this.a.hashCode();
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final CoroutineContext minusKey(CoroutineContext.Key key) {
        key.getClass();
        g gVar = this.b;
        g gVar2 = gVar.get(key);
        CoroutineContext coroutineContext = this.a;
        if (gVar2 != null) {
            return coroutineContext;
        }
        CoroutineContext coroutineContextMinusKey = coroutineContext.minusKey(key);
        if (coroutineContextMinusKey == coroutineContext) {
            return this;
        }
        return coroutineContextMinusKey == h.INSTANCE ? gVar : new c(gVar, coroutineContextMinusKey);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final CoroutineContext plus(CoroutineContext coroutineContext) {
        coroutineContext.getClass();
        return coroutineContext == h.INSTANCE ? this : (CoroutineContext) coroutineContext.fold(this, new ip((byte) 1));
    }

    public final String toString() {
        return "[" + ((String) fold("", new ip((byte) 0))) + ']';
    }
}
