package defpackage;

import androidx.lifecycle.MediatorLiveData;
import java.lang.reflect.InvocationTargetException;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.f;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gt extends MediatorLiveData {
    public tf m;

    public gt(CoroutineContext coroutineContext, long j, Function2 function2) {
        lz1 lz1Var = new lz1((fn0) coroutineContext.get(fn0.Key));
        uz uzVar = uz.INSTANCE;
        zu0 immediate = av0.dispatcher.getImmediate();
        immediate.getClass();
        this.m = new tf(this, function2, j, pt.a(f.d(immediate, coroutineContext).plus(lz1Var)), new ob(this, (byte) 3));
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public final w82 d(ss ssVar) {
        ft ftVar;
        if (ssVar instanceof ft) {
            ftVar = (ft) ssVar;
            int i = ftVar.f;
            if ((i & Integer.MIN_VALUE) != 0) {
                ftVar.f = i - Integer.MIN_VALUE;
            } else {
                ftVar = new ft(this, ssVar);
            }
        } else {
            ftVar = new ft(this, ssVar);
        }
        Object obj = ftVar.d;
        int i2 = ftVar.f;
        if (i2 == 0 || i2 == 1) {
            d72.y(obj);
            return w82.INSTANCE;
        }
        my1.k("call to 'resume' before 'invoke' with coroutine");
        return null;
    }

    @Override // androidx.lifecycle.MediatorLiveData, androidx.lifecycle.LiveData
    public final void onActive() throws IllegalAccessException, InvocationTargetException {
        super.onActive();
        tf tfVar = this.m;
        if (tfVar != null) {
            rx1 rx1Var = tfVar.g;
            Continuation continuation = null;
            if (rx1Var != null) {
                int i = dn0.a;
                rx1Var.c(null);
            }
            tfVar.g = null;
            if (tfVar.f != null) {
                return;
            }
            tfVar.f = oh.a(tfVar.d, null, null, new hl((Object) tfVar, continuation, (byte) 2), 3);
        }
    }

    @Override // androidx.lifecycle.MediatorLiveData, androidx.lifecycle.LiveData
    public final void onInactive() {
        super.onInactive();
        tf tfVar = this.m;
        if (tfVar != null) {
            if (tfVar.g != null) {
                my1.k("Cancel call cannot happen without a maybeRun");
                return;
            }
            qs qsVar = tfVar.d;
            uz uzVar = uz.INSTANCE;
            tfVar.g = oh.a(qsVar, av0.dispatcher.getImmediate(), null, new dc(tfVar, null, (byte) 1), 2);
        }
    }
}
