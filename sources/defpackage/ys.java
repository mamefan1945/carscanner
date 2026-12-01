package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;
import kotlin.coroutines.h;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class ys {
    public static final CoroutineContext a(CoroutineContext coroutineContext, CoroutineContext coroutineContext2, boolean z) {
        Boolean bool = Boolean.FALSE;
        boolean zBooleanValue = ((Boolean) coroutineContext.fold(bool, new ip((byte) 2))).booleanValue();
        boolean zBooleanValue2 = ((Boolean) coroutineContext2.fold(bool, new ip((byte) 2))).booleanValue();
        if (!zBooleanValue && !zBooleanValue2) {
            return coroutineContext.plus(coroutineContext2);
        }
        h hVar = h.INSTANCE;
        CoroutineContext coroutineContext3 = (CoroutineContext) coroutineContext.fold(hVar, new ip((byte) 3));
        Object objFold = coroutineContext2;
        if (zBooleanValue2) {
            objFold = coroutineContext2.fold(hVar, new ip((byte) 4));
        }
        return coroutineContext3.plus((CoroutineContext) objFold);
    }

    public static final CoroutineContext b(CoroutineScope coroutineScope, CoroutineContext coroutineContext) {
        CoroutineContext coroutineContextA = a(coroutineScope.getCoroutineContext(), coroutineContext, true);
        hx hxVar = uz.a;
        return (coroutineContextA == hxVar || coroutineContextA.get(e.Key) != null) ? coroutineContextA : coroutineContextA.plus(hxVar);
    }

    public static final s82 c(Continuation continuation, CoroutineContext coroutineContext, Object obj) {
        s82 s82Var = null;
        if ((continuation instanceof rt) && coroutineContext.get(t82.INSTANCE) != null) {
            rt rtVarB = (rt) continuation;
            while (!(rtVarB instanceof qz) && (rtVarB = rtVarB.b()) != null) {
                if (rtVarB instanceof s82) {
                    s82Var = (s82) rtVarB;
                    break;
                }
            }
            if (s82Var != null) {
                s82Var.f0(coroutineContext, obj);
            }
        }
        return s82Var;
    }
}
