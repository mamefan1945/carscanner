package defpackage;

import java.util.List;
import java.util.concurrent.atomic.AtomicReference;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.MutableStateFlow;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class xx1 extends k0 implements MutableStateFlow, Flow, pf0 {
    public static final /* synthetic */ long f = qb.a.objectFieldOffset(xx1.class.getDeclaredField("_state$volatile"));
    private volatile /* synthetic */ Object _state$volatile;
    public int e;

    public xx1(Object obj) {
        this._state$volatile = obj;
    }

    @Override // defpackage.pf0
    public final Flow a(CoroutineContext coroutineContext, int i, ch chVar) {
        return (((i < 0 || i >= 2) && i != -2) || chVar != ch.DROP_OLDEST) ? ju1.b(this, coroutineContext, i, chVar) : this;
    }

    @Override // defpackage.k0
    public final m0 c() {
        return new yx1();
    }

    /* JADX WARN: Code duplicated, block: B:53:0x00d7 A[Catch: all -> 0x0036, TryCatch #0 {all -> 0x0036, blocks: (B:14:0x0032, B:28:0x006d, B:30:0x0077, B:33:0x007e, B:34:0x0082, B:36:0x0085, B:46:0x00a6, B:49:0x00b6, B:50:0x00d0, B:56:0x00e2, B:59:0x00eb, B:53:0x00d7, B:55:0x00dd, B:38:0x008b, B:42:0x0092, B:21:0x0047, B:24:0x004f, B:27:0x005d), top: B:64:0x0022 }] */
    /* JADX WARN: Code duplicated, block: B:68:0x00dd A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:69:? A[LOOP:0: B:50:0x00d0->B:69:?, LOOP_END, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:48:0x00b5 -> B:28:0x006d). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions stack size limit reached
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    @Override // kotlinx.coroutines.flow.SharedFlow, kotlinx.coroutines.flow.Flow
    public final java.lang.Object collect(kotlinx.coroutines.flow.FlowCollector r13, kotlin.coroutines.Continuation r14) {
        /*
            Method dump skipped, instruction units count: 244
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.xx1.collect(kotlinx.coroutines.flow.FlowCollector, kotlin.coroutines.Continuation):java.lang.Object");
    }

    @Override // kotlinx.coroutines.flow.MutableStateFlow
    public final boolean compareAndSet(Object obj, Object obj2) {
        if (obj == null) {
            obj = e81.NULL;
        }
        if (obj2 == null) {
            obj2 = e81.NULL;
        }
        return f(obj, obj2);
    }

    @Override // defpackage.k0
    public final m0[] d() {
        return new yx1[2];
    }

    @Override // kotlinx.coroutines.flow.MutableSharedFlow, kotlinx.coroutines.flow.FlowCollector
    public final Object emit(Object obj, Continuation continuation) {
        setValue(obj);
        return w82.INSTANCE;
    }

    public final boolean f(Object obj, Object obj2) {
        int i;
        m0[] m0VarArr;
        i02 i02Var;
        synchronized (this) {
            Unsafe unsafe = qb.a;
            long j = f;
            Object objectVolatile = unsafe.getObjectVolatile(this, j);
            if (obj != null && !im0.c(objectVolatile, obj)) {
                return false;
            }
            if (im0.c(objectVolatile, obj2)) {
                return true;
            }
            unsafe.putObjectVolatile(this, j, obj2);
            int i2 = this.e;
            if ((i2 & 1) != 0) {
                this.e = i2 + 2;
                return true;
            }
            int i3 = i2 + 1;
            this.e = i3;
            m0[] m0VarArr2 = this.a;
            while (true) {
                yx1[] yx1VarArr = (yx1[]) m0VarArr2;
                if (yx1VarArr != null) {
                    for (yx1 yx1Var : yx1VarArr) {
                        if (yx1Var != null) {
                            AtomicReference atomicReference = yx1Var.a;
                            while (true) {
                                Object obj3 = atomicReference.get();
                                if (obj3 == null || obj3 == (i02Var = ia3.b)) {
                                    break;
                                }
                                i02 i02Var2 = ia3.a;
                                if (obj3 != i02Var2) {
                                    do {
                                        if (atomicReference.compareAndSet(obj3, i02Var2)) {
                                            ((gj) obj3).resumeWith(w82.INSTANCE);
                                            break;
                                        }
                                    } while (atomicReference.get() == obj3);
                                } else {
                                    do {
                                        if (atomicReference.compareAndSet(obj3, i02Var)) {
                                            break;
                                        }
                                    } while (atomicReference.get() == obj3);
                                }
                            }
                        }
                    }
                }
                synchronized (this) {
                    i = this.e;
                    if (i == i3) {
                        this.e = i3 + 1;
                        return true;
                    }
                    m0VarArr = this.a;
                }
                m0VarArr2 = m0VarArr;
                i3 = i;
            }
        }
    }

    @Override // kotlinx.coroutines.flow.SharedFlow
    public final List getReplayCache() {
        return vo.h(getValue());
    }

    @Override // kotlinx.coroutines.flow.MutableStateFlow, kotlinx.coroutines.flow.StateFlow
    public final Object getValue() {
        i02 i02Var = e81.NULL;
        Object objectVolatile = qb.a.getObjectVolatile(this, f);
        if (objectVolatile == i02Var) {
            return null;
        }
        return objectVolatile;
    }

    @Override // kotlinx.coroutines.flow.MutableSharedFlow
    public final void resetReplayCache() {
        throw new UnsupportedOperationException("MutableStateFlow.resetReplayCache is not supported");
    }

    @Override // kotlinx.coroutines.flow.MutableStateFlow
    public final void setValue(Object obj) {
        if (obj == null) {
            obj = e81.NULL;
        }
        f(null, obj);
    }

    @Override // kotlinx.coroutines.flow.MutableSharedFlow
    public final boolean tryEmit(Object obj) {
        setValue(obj);
        return true;
    }
}
