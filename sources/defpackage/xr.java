package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class xr implements Flow {
    public final /* synthetic */ byte a;
    public final Object b;

    public /* synthetic */ xr(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    /* JADX WARN: Code duplicated, block: B:17:0x004c  */
    @Override // kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) throws Throwable {
        l lVar;
        rp1 rp1Var;
        Throwable th;
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                Object objCollect = ((pa0) obj).collect(new wr(flowCollector, (byte) 0), continuation);
                return objCollect == qt.COROUTINE_SUSPENDED ? objCollect : w82.INSTANCE;
            case 1:
                Object objEmit = flowCollector.emit(obj, continuation);
                return objEmit == qt.COROUTINE_SUSPENDED ? objEmit : w82.INSTANCE;
            case 2:
                if (continuation instanceof l) {
                    lVar = (l) continuation;
                    int i = lVar.g;
                    if ((i & Integer.MIN_VALUE) != 0) {
                        lVar.g = i - Integer.MIN_VALUE;
                    } else {
                        lVar = new l(this, continuation);
                    }
                } else {
                    lVar = new l(this, continuation);
                }
                Object obj2 = lVar.e;
                qt qtVar = qt.COROUTINE_SUSPENDED;
                int i2 = lVar.g;
                if (i2 != 0) {
                    if (i2 != 1) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    rp1Var = lVar.d;
                    try {
                        d72.y(obj2);
                        rp1Var.l();
                        return w82.INSTANCE;
                    } catch (Throwable th2) {
                        th = th2;
                        rp1Var.l();
                        throw th;
                    }
                }
                d72.y(obj2);
                CoroutineContext coroutineContext = lVar.b;
                coroutineContext.getClass();
                rp1 rp1Var2 = new rp1(flowCollector, coroutineContext);
                try {
                    lVar.d = rp1Var2;
                    lVar.g = 1;
                    Object objInvoke = ((k52) obj).invoke(rp1Var2, lVar);
                    if (objInvoke != qtVar) {
                        objInvoke = w82.INSTANCE;
                        break;
                    }
                    if (objInvoke == qtVar) {
                        return qtVar;
                    }
                    rp1Var = rp1Var2;
                    rp1Var.l();
                    return w82.INSTANCE;
                } catch (Throwable th3) {
                    rp1Var = rp1Var2;
                    th = th3;
                    rp1Var.l();
                    throw th;
                }
            default:
                Flow[] flowArr = (Flow[]) obj;
                hp hpVar = new hp(flowArr, new kg2(flowArr), new lg2(3, null), flowCollector, null);
                ia0 ia0Var = new ia0(continuation, continuation.getContext());
                Object objP = vo.p(ia0Var, true, ia0Var, hpVar);
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                if (objP != qtVar2) {
                    objP = w82.INSTANCE;
                }
                return objP == qtVar2 ? objP : w82.INSTANCE;
        }
    }
}
