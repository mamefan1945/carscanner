package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class rp1 extends ss implements FlowCollector {
    public final CoroutineContext collectContext;
    public final int collectContextSize;
    public final FlowCollector<Object> collector;
    public CoroutineContext d;
    public Continuation e;

    public rp1(FlowCollector flowCollector, CoroutineContext coroutineContext) {
        super(w61.INSTANCE, h.INSTANCE);
        this.collector = flowCollector;
        this.collectContext = coroutineContext;
        this.collectContextSize = ((Number) coroutineContext.fold(0, new ip((byte) 6))).intValue();
    }

    @Override // defpackage.je, defpackage.rt
    public final rt b() {
        Continuation continuation = this.e;
        if (continuation instanceof rt) {
            return (rt) continuation;
        }
        return null;
    }

    @Override // kotlinx.coroutines.flow.FlowCollector
    public final Object emit(Object obj, Continuation continuation) {
        try {
            Object objM = m(continuation, obj);
            return objM == qt.COROUTINE_SUSPENDED ? objM : w82.INSTANCE;
        } catch (Throwable th) {
            this.d = new m00(th, continuation.getContext());
            throw th;
        }
    }

    @Override // defpackage.ss, kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        CoroutineContext coroutineContext = this.d;
        return coroutineContext == null ? h.INSTANCE : coroutineContext;
    }

    @Override // defpackage.je
    public final StackTraceElement j() {
        return null;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        Throwable thA = sl1.a(obj);
        if (thA != null) {
            this.d = new m00(thA, getContext());
        }
        Continuation continuation = this.e;
        if (continuation != null) {
            continuation.resumeWith(obj);
        }
        return qt.COROUTINE_SUSPENDED;
    }

    public final Object m(Continuation continuation, Object obj) {
        CoroutineContext context = continuation.getContext();
        in0.b(context);
        CoroutineContext coroutineContext = this.d;
        if (coroutineContext != context) {
            if (coroutineContext instanceof m00) {
                throw new IllegalStateException(uy1.j("\n            Flow exception transparency is violated:\n                Previous 'emit' call has thrown exception " + ((m00) coroutineContext).e + ", but then emission attempt of value '" + obj + "' has been detected.\n                Emissions from 'catch' blocks are prohibited in order to avoid unspecified behaviour, 'Flow.catch' operator can be used instead.\n                For a more detailed explanation, please refer to Flow documentation.\n            ").toString());
            }
            if (((Number) context.fold(0, new up1(this, (byte) 0))).intValue() != this.collectContextSize) {
                throw new IllegalStateException(("Flow invariant is violated:\n\t\tFlow was collected in " + this.collectContext + ",\n\t\tbut emission happened in " + context + ".\n\t\tPlease refer to 'flow' documentation or use 'flowOn' instead").toString());
            }
            this.d = context;
        }
        this.e = continuation;
        sp1 sp1Var = tp1.a;
        FlowCollector<Object> flowCollector = this.collector;
        flowCollector.getClass();
        sp1Var.getClass();
        Object objEmit = flowCollector.emit(obj, this);
        if (!im0.c(objEmit, qt.COROUTINE_SUSPENDED)) {
            this.e = null;
        }
        return objEmit;
    }
}
