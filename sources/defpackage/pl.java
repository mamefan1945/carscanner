package defpackage;

import java.lang.reflect.InvocationTargetException;
import java.util.concurrent.atomic.AtomicReferenceArray;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class pl extends js1 {
    public final ih f;
    public final /* synthetic */ AtomicReferenceArray g;

    public pl(long j, pl plVar, ih ihVar, int i) {
        super(j, plVar, i);
        this.f = ihVar;
        this.g = new AtomicReferenceArray(kh.SEGMENT_SIZE * 2);
    }

    @Override // defpackage.js1
    public final int g() {
        return kh.SEGMENT_SIZE;
    }

    @Override // defpackage.js1
    public final void h(int i, CoroutineContext coroutineContext) throws IllegalAccessException, InvocationTargetException {
        ih ihVar;
        int i2 = kh.SEGMENT_SIZE;
        boolean z = i >= i2;
        if (z) {
            i -= i2;
        }
        Object obj = this.g.get(i * 2);
        while (true) {
            Object objL = l(i);
            boolean z2 = objL instanceof ee2;
            ihVar = this.f;
            if (z2 || (objL instanceof fe2)) {
                if (k(i, objL, z ? kh.h : kh.i)) {
                    n(i, null);
                    m(i, !z);
                    if (z) {
                        ihVar.getClass();
                        Function1<Object, w82> function1 = ihVar.onUndeliveredElement;
                        if (function1 != null) {
                            ah2.b(function1, obj, coroutineContext);
                            return;
                        }
                        return;
                    }
                    return;
                }
            } else {
                if (objL == kh.h || objL == kh.i) {
                    break;
                }
                if (objL != kh.e && objL != kh.d) {
                    if (objL == kh.g || objL == kh.BUFFERED || objL == kh.j) {
                        return;
                    }
                    cs.j(objL, "unexpected state: ");
                    return;
                }
            }
        }
        n(i, null);
        if (z) {
            ihVar.getClass();
            Function1<Object, w82> function2 = ihVar.onUndeliveredElement;
            if (function2 != null) {
                ah2.b(function2, obj, coroutineContext);
            }
        }
    }

    public final boolean k(int i, Object obj, Object obj2) {
        AtomicReferenceArray atomicReferenceArray;
        int i2 = (i * 2) + 1;
        do {
            atomicReferenceArray = this.g;
            if (atomicReferenceArray.compareAndSet(i2, obj, obj2)) {
                return true;
            }
        } while (atomicReferenceArray.get(i2) == obj);
        return false;
    }

    public final Object l(int i) {
        return this.g.get((i * 2) + 1);
    }

    public final void m(int i, boolean z) {
        if (z) {
            ih ihVar = this.f;
            ihVar.getClass();
            ihVar.K((this.id * ((long) kh.SEGMENT_SIZE)) + ((long) i));
        }
        i();
    }

    public final void n(int i, Object obj) {
        this.g.set(i * 2, obj);
    }

    public final void o(int i, Object obj) {
        this.g.set((i * 2) + 1, obj);
    }
}
