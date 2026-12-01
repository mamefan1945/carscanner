package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class e00 implements FlowCollector {
    public final /* synthetic */ byte a = 0;
    public final Object b;
    public final Object c;
    public final Object d;

    public e00(FlowCollector flowCollector, CoroutineContext coroutineContext) {
        this.b = coroutineContext;
        this.c = b22.b(coroutineContext);
        this.d = new hl((Object) flowCollector, (Continuation) null, (byte) 15);
    }

    /* JADX WARN: Code duplicated, block: B:14:0x0032  */
    @Override // kotlinx.coroutines.flow.FlowCollector
    public final Object emit(Object obj, Continuation continuation) throws Throwable {
        d00 d00Var;
        byte b = this.a;
        Object obj2 = this.d;
        Object obj3 = this.c;
        Object obj4 = this.b;
        switch (b) {
            case 0:
                oj1 oj1Var = (oj1) obj3;
                f00 f00Var = (f00) obj4;
                if (continuation instanceof d00) {
                    d00Var = (d00) continuation;
                    int i = d00Var.f;
                    if ((i & Integer.MIN_VALUE) != 0) {
                        d00Var.f = i - Integer.MIN_VALUE;
                    } else {
                        d00Var = new d00(this, continuation);
                    }
                } else {
                    d00Var = new d00(this, continuation);
                }
                Object obj5 = d00Var.d;
                qt qtVar = qt.COROUTINE_SUSPENDED;
                int i2 = d00Var.f;
                if (i2 == 0) {
                    d72.y(obj5);
                    Object objInvoke = f00Var.keySelector.invoke(obj);
                    Object obj6 = oj1Var.element;
                    if (obj6 == e81.NULL || !f00Var.areEquivalent.invoke(obj6, objInvoke).booleanValue()) {
                        oj1Var.element = objInvoke;
                        d00Var.f = 1;
                        if (((FlowCollector) obj2).emit(obj, d00Var) == qtVar) {
                            return qtVar;
                        }
                    }
                } else {
                    if (i2 != 1) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    d72.y(obj5);
                }
                return w82.INSTANCE;
            default:
                Object objL = uy1.l((CoroutineContext) obj4, obj, obj3, (hl) obj2, continuation);
                return objL == qt.COROUTINE_SUSPENDED ? objL : w82.INSTANCE;
        }
    }

    public e00(f00 f00Var, oj1 oj1Var, FlowCollector flowCollector) {
        this.b = f00Var;
        this.c = oj1Var;
        this.d = flowCollector;
    }
}
