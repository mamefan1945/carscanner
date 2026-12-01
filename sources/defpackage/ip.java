package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.c;
import kotlin.coroutines.d;
import kotlin.coroutines.e;
import kotlin.coroutines.g;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final /* synthetic */ class ip implements Function2 {
    public final /* synthetic */ byte a;

    public /* synthetic */ ip(byte b) {
        this.a = b;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        c cVar;
        switch (this.a) {
            case 0:
                String str = (String) obj;
                g gVar = (g) obj2;
                str.getClass();
                gVar.getClass();
                if (str.length() == 0) {
                    return gVar.toString();
                }
                return str + ", " + gVar;
            case 1:
                CoroutineContext coroutineContext = (CoroutineContext) obj;
                g gVar2 = (g) obj2;
                coroutineContext.getClass();
                gVar2.getClass();
                CoroutineContext coroutineContextMinusKey = coroutineContext.minusKey(gVar2.getKey());
                h hVar = h.INSTANCE;
                if (coroutineContextMinusKey == hVar) {
                    return gVar2;
                }
                d dVar = e.Key;
                e eVar = (e) coroutineContextMinusKey.get(dVar);
                if (eVar == null) {
                    cVar = new c(gVar2, coroutineContextMinusKey);
                } else {
                    CoroutineContext coroutineContextMinusKey2 = coroutineContextMinusKey.minusKey(dVar);
                    if (coroutineContextMinusKey2 == hVar) {
                        return new c(eVar, gVar2);
                    }
                    cVar = new c(eVar, new c(gVar2, coroutineContextMinusKey2));
                }
                return cVar;
            case 2:
                return Boolean.valueOf(((Boolean) obj).booleanValue());
            case 3:
                return ((CoroutineContext) obj).plus((g) obj2);
            case 4:
                return ((CoroutineContext) obj).plus((g) obj2);
            case 5:
                return Boolean.valueOf(im0.c(obj, obj2));
            case 6:
                return Integer.valueOf(((Integer) obj).intValue() + 1);
            case 7:
                g gVar3 = (g) obj2;
                if (!(gVar3 instanceof a22)) {
                    return obj;
                }
                Integer num = obj instanceof Integer ? (Integer) obj : null;
                int iIntValue = num != null ? num.intValue() : 1;
                return iIntValue == 0 ? gVar3 : Integer.valueOf(iIntValue + 1);
            case 8:
                a22 a22Var = (a22) obj;
                g gVar4 = (g) obj2;
                if (a22Var != null) {
                    return a22Var;
                }
                if (gVar4 instanceof a22) {
                    return (a22) gVar4;
                }
                return null;
            default:
                g22 g22Var = (g22) obj;
                g gVar5 = (g) obj2;
                if (gVar5 instanceof a22) {
                    a22 a22Var2 = (a22) gVar5;
                    CoroutineContext coroutineContext2 = g22Var.context;
                    c22 c22Var = (c22) a22Var2;
                    ThreadLocal threadLocal = c22Var.b;
                    Object obj3 = threadLocal.get();
                    threadLocal.set(c22Var.a);
                    Object[] objArr = g22Var.a;
                    int i = g22Var.c;
                    objArr[i] = obj3;
                    a22[] a22VarArr = g22Var.b;
                    g22Var.c = i + 1;
                    a22VarArr[i] = a22Var2;
                }
                return g22Var;
        }
    }
}
