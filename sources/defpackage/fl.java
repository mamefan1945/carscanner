package defpackage;

import java.util.ArrayList;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class fl implements pf0 {
    public final int capacity;
    public final CoroutineContext context;
    public final ch onBufferOverflow;

    public fl(CoroutineContext coroutineContext, int i, ch chVar) {
        this.context = coroutineContext;
        this.capacity = i;
        this.onBufferOverflow = chVar;
    }

    /* JADX WARN: Code duplicated, block: B:9:0x0013  */
    @Override // defpackage.pf0
    public final Flow a(CoroutineContext coroutineContext, int i, ch chVar) {
        CoroutineContext coroutineContextPlus = coroutineContext.plus(this.context);
        if (chVar == ch.SUSPEND) {
            int i2 = this.capacity;
            if (i2 != -3) {
                if (i == -3) {
                    i = i2;
                } else if (i2 != -2) {
                    if (i == -2) {
                        i = i2;
                    } else {
                        i += i2;
                        if (i < 0) {
                            i = Integer.MAX_VALUE;
                        }
                    }
                }
            }
            chVar = this.onBufferOverflow;
        }
        return (im0.c(coroutineContextPlus, this.context) && i == this.capacity && chVar == this.onBufferOverflow) ? this : c(coroutineContextPlus, i, chVar);
    }

    public Object b(ae1 ae1Var, Continuation continuation) {
        Object objCollect = ((jl) this).flow.collect(new rs1(ae1Var), continuation);
        qt qtVar = qt.COROUTINE_SUSPENDED;
        if (objCollect != qtVar) {
            objCollect = w82.INSTANCE;
        }
        return objCollect == qtVar ? objCollect : w82.INSTANCE;
    }

    public abstract fl c(CoroutineContext coroutineContext, int i, ch chVar);

    @Override // kotlinx.coroutines.flow.Flow
    public Object collect(FlowCollector flowCollector, Continuation continuation) {
        t2 t2Var = new t2((Object) flowCollector, (Object) this, (Continuation) null, (byte) 1);
        er1 er1Var = new er1(continuation, continuation.getContext());
        Object objP = vo.p(er1Var, true, er1Var, t2Var);
        return objP == qt.COROUTINE_SUSPENDED ? objP : w82.INSTANCE;
    }

    public ae1 d(CoroutineScope coroutineScope) {
        CoroutineContext coroutineContext = this.context;
        int i = this.capacity;
        if (i == -3) {
            i = -2;
        }
        ch chVar = this.onBufferOverflow;
        tt ttVar = tt.ATOMIC;
        Function2 hlVar = new hl((Object) this, (Continuation) null, (byte) 3);
        ae1 ae1Var = new ae1(ys.b(coroutineScope, coroutineContext), pw2.a(i, 4, chVar));
        ae1Var.b0(ttVar, ae1Var, hlVar);
        return ae1Var;
    }

    public String toString() {
        ArrayList arrayList = new ArrayList(4);
        if (this.context != h.INSTANCE) {
            arrayList.add("context=" + this.context);
        }
        if (this.capacity != -3) {
            arrayList.add("capacity=" + this.capacity);
        }
        if (this.onBufferOverflow != ch.SUSPEND) {
            arrayList.add("onBufferOverflow=" + this.onBufferOverflow);
        }
        return getClass().getSimpleName() + '[' + uo.L(arrayList, ", ", null, null, null, 62) + ']';
    }
}
