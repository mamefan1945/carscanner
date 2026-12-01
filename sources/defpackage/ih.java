package defpackage;

import java.lang.reflect.InvocationTargetException;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.NoSuchElementException;
import java.util.concurrent.CancellationException;
import java.util.concurrent.atomic.AtomicLongFieldUpdater;
import java.util.concurrent.atomic.AtomicReferenceArray;
import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ih implements el {
    public static final /* synthetic */ AtomicLongFieldUpdater b = AtomicLongFieldUpdater.newUpdater(ih.class, "sendersAndCloseStatus$volatile");
    public static final /* synthetic */ AtomicLongFieldUpdater c;
    public static final /* synthetic */ AtomicLongFieldUpdater d;
    public static final /* synthetic */ AtomicLongFieldUpdater e;
    public static final /* synthetic */ AtomicReferenceFieldUpdater f;
    public static final /* synthetic */ AtomicReferenceFieldUpdater g;
    public static final /* synthetic */ long h;
    public static final /* synthetic */ long i;
    public static final /* synthetic */ long j;
    public static final /* synthetic */ long k;
    public static final /* synthetic */ long l;
    public static final /* synthetic */ long m;
    public static final /* synthetic */ long n;
    public static final /* synthetic */ long o;
    public static final /* synthetic */ long p;
    private volatile /* synthetic */ Object _closeCause$volatile;
    public final int a;
    private volatile /* synthetic */ long bufferEnd$volatile;
    private volatile /* synthetic */ Object bufferEndSegment$volatile;
    private volatile /* synthetic */ Object closeHandler$volatile;
    private volatile /* synthetic */ long completedExpandBuffersAndPauseFlag$volatile;
    public final Function1<Object, w82> onUndeliveredElement = null;
    private volatile /* synthetic */ Object receiveSegment$volatile;
    private volatile /* synthetic */ long receivers$volatile;
    private volatile /* synthetic */ Object sendSegment$volatile;
    private volatile /* synthetic */ long sendersAndCloseStatus$volatile;

    static {
        Unsafe unsafe = qb.a;
        p = unsafe.objectFieldOffset(ih.class.getDeclaredField("sendersAndCloseStatus$volatile"));
        c = AtomicLongFieldUpdater.newUpdater(ih.class, "receivers$volatile");
        n = unsafe.objectFieldOffset(ih.class.getDeclaredField("receivers$volatile"));
        d = AtomicLongFieldUpdater.newUpdater(ih.class, "bufferEnd$volatile");
        i = unsafe.objectFieldOffset(ih.class.getDeclaredField("bufferEnd$volatile"));
        e = AtomicLongFieldUpdater.newUpdater(ih.class, "completedExpandBuffersAndPauseFlag$volatile");
        l = unsafe.objectFieldOffset(ih.class.getDeclaredField("completedExpandBuffersAndPauseFlag$volatile"));
        f = AtomicReferenceFieldUpdater.newUpdater(ih.class, Object.class, "sendSegment$volatile");
        o = unsafe.objectFieldOffset(ih.class.getDeclaredField("sendSegment$volatile"));
        g = AtomicReferenceFieldUpdater.newUpdater(ih.class, Object.class, "receiveSegment$volatile");
        m = unsafe.objectFieldOffset(ih.class.getDeclaredField("receiveSegment$volatile"));
        j = unsafe.objectFieldOffset(ih.class.getDeclaredField("bufferEndSegment$volatile"));
        h = unsafe.objectFieldOffset(ih.class.getDeclaredField("_closeCause$volatile"));
        k = unsafe.objectFieldOffset(ih.class.getDeclaredField("closeHandler$volatile"));
    }

    public ih(int i2) {
        this.a = i2;
        if (i2 < 0) {
            p5.i(b2.k(i2, "Invalid channel capacity: ", ", should be >=0"));
            throw null;
        }
        pl plVar = kh.a;
        this.bufferEnd$volatile = i2 != 0 ? i2 != Integer.MAX_VALUE ? i2 : hu0.MAX_VALUE : 0L;
        this.completedExpandBuffersAndPauseFlag$volatile = m();
        pl plVar2 = new pl(0L, null, this, 3);
        this.sendSegment$volatile = plVar2;
        this.receiveSegment$volatile = plVar2;
        if (y()) {
            plVar2 = kh.a;
            plVar2.getClass();
        }
        this.bufferEndSegment$volatile = plVar2;
        this._closeCause$volatile = kh.q;
    }

    /* JADX WARN: Code duplicated, block: B:8:0x0014  */
    public static Object C(ih ihVar, ss ssVar) {
        gh ghVar;
        pl plVar;
        if (ssVar instanceof gh) {
            ghVar = (gh) ssVar;
            int i2 = ghVar.f;
            if ((i2 & Integer.MIN_VALUE) != 0) {
                ghVar.f = i2 - Integer.MIN_VALUE;
            } else {
                ghVar = new gh(ihVar, ssVar);
            }
        } else {
            ghVar = new gh(ihVar, ssVar);
        }
        gh ghVar2 = ghVar;
        Object obj = ghVar2.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i3 = ghVar2.f;
        if (i3 != 0) {
            if (i3 == 1) {
                d72.y(obj);
                return ((ol) obj).a;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        d72.y(obj);
        pl plVar2 = (pl) qb.a.getObjectVolatile(ihVar, m);
        while (!ihVar.v()) {
            long andIncrement = c.getAndIncrement(ihVar);
            long j2 = kh.SEGMENT_SIZE;
            long j3 = andIncrement / j2;
            int i4 = (int) (andIncrement % j2);
            if (plVar2.id != j3) {
                pl plVarI = ihVar.i(j3, plVar2);
                if (plVarI == null) {
                    continue;
                } else {
                    plVar = plVarI;
                }
            } else {
                plVar = plVar2;
            }
            ih ihVar2 = ihVar;
            Object objH = ihVar2.H(plVar, i4, andIncrement, null);
            if (objH == kh.k) {
                my1.k("unexpected");
                return null;
            }
            if (objH != kh.m) {
                if (objH == kh.l) {
                    ghVar2.f = 1;
                    Object objD = ihVar2.D(plVar, i4, andIncrement, ghVar2);
                    return objD == qtVar ? qtVar : objD;
                }
                plVar.b();
                ol.Companion.getClass();
                return objH;
            }
            if (andIncrement < ihVar2.r()) {
                plVar.b();
            }
            ihVar = ihVar2;
            plVar2 = plVar;
        }
        ml mlVar = ol.Companion;
        Throwable thO = ihVar.o();
        mlVar.getClass();
        return new ll(thO);
    }

    public static boolean G(Object obj) {
        if (!(obj instanceof ej)) {
            cs.j(obj, "Unexpected waiter: ");
            return false;
        }
        ej ejVar = (ej) obj;
        w82 w82Var = w82.INSTANCE;
        pl plVar = kh.a;
        i02 i02VarD = ejVar.d(w82Var, null);
        if (i02VarD == null) {
            return false;
        }
        ejVar.o(i02VarD);
        return true;
    }

    public final Object A(Object obj, Continuation continuation) throws IllegalAccessException, InvocationTargetException {
        tp tpVarC;
        gj gjVar = new gj(1, pl0.v(continuation));
        gjVar.v();
        Function1<Object, w82> function1 = this.onUndeliveredElement;
        if (function1 == null || (tpVarC = ah2.c(function1, obj, null)) == null) {
            gjVar.resumeWith(new rl1(q()));
        } else {
            e03.a(tpVarC, q());
            gjVar.resumeWith(new rl1(tpVarC));
        }
        Object objU = gjVar.u();
        return objU == qt.COROUTINE_SUSPENDED ? objU : w82.INSTANCE;
    }

    public final void B(Object obj, gj gjVar) throws IllegalAccessException, InvocationTargetException {
        Function1<Object, w82> function1 = this.onUndeliveredElement;
        if (function1 != null) {
            ah2.b(function1, obj, gjVar.b);
        }
        gjVar.resumeWith(new rl1(q()));
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0015  */
    public final Object D(pl plVar, int i2, long j2, ss ssVar) {
        hh hhVar;
        ol olVar;
        fh fhVar;
        if (ssVar instanceof hh) {
            hhVar = (hh) ssVar;
            int i3 = hhVar.f;
            if ((i3 & Integer.MIN_VALUE) != 0) {
                hhVar.f = i3 - Integer.MIN_VALUE;
            } else {
                hhVar = new hh(this, ssVar);
            }
        } else {
            hhVar = new hh(this, ssVar);
        }
        Object objU = hhVar.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i4 = hhVar.f;
        fh fhVar2 = null;
        if (i4 == 0) {
            d72.y(objU);
            hhVar.f = 1;
            gj gjVarH = aj2.h(pl0.v(hhVar));
            try {
                ej1 ej1Var = new ej1(gjVarH);
                Object objH = H(plVar, i2, j2, ej1Var);
                if (objH == kh.k) {
                    ej1Var.a(plVar, i2);
                } else if (objH == kh.m) {
                    if (j2 < r()) {
                        plVar.b();
                    }
                    pl plVar2 = (pl) qb.a.getObjectVolatile(this, m);
                    while (true) {
                        if (v()) {
                            ml mlVar = ol.Companion;
                            Throwable thO = o();
                            mlVar.getClass();
                            gjVarH.resumeWith(new ol(new ll(thO)));
                        } else {
                            long andIncrement = c.getAndIncrement(this);
                            long j3 = kh.SEGMENT_SIZE;
                            long j4 = andIncrement / j3;
                            int i5 = (int) (andIncrement % j3);
                            if (plVar2.id != j4) {
                                pl plVarI = i(j4, plVar2);
                                if (plVarI != null) {
                                    plVar2 = plVarI;
                                }
                            }
                            Object objH2 = H(plVar2, i5, andIncrement, ej1Var);
                            if (objH2 == kh.k) {
                                ej1Var.a(plVar2, i5);
                            } else if (objH2 == kh.m) {
                                if (andIncrement < r()) {
                                    plVar2.b();
                                }
                            } else {
                                if (objH2 == kh.l) {
                                    throw new IllegalStateException("unexpected");
                                }
                                plVar2.b();
                                ol.Companion.getClass();
                                olVar = new ol(objH2);
                                if (this.onUndeliveredElement != null) {
                                    fhVar = new fh(3, this, ih.class, "onCancellationChannelResultImplDoNotCall", "onCancellationChannelResultImplDoNotCall-5_sEAP8(Ljava/lang/Throwable;Ljava/lang/Object;Lkotlin/coroutines/CoroutineContext;)V", 0, (byte) 1);
                                    fhVar2 = fhVar;
                                }
                                gjVarH.h(olVar, fhVar2);
                            }
                        }
                    }
                } else {
                    plVar.b();
                    ol.Companion.getClass();
                    olVar = new ol(objH);
                    if (this.onUndeliveredElement != null) {
                        fhVar = new fh(3, this, ih.class, "onCancellationChannelResultImplDoNotCall", "onCancellationChannelResultImplDoNotCall-5_sEAP8(Ljava/lang/Throwable;Ljava/lang/Object;Lkotlin/coroutines/CoroutineContext;)V", 0, (byte) 1);
                        fhVar2 = fhVar;
                    }
                    gjVarH.h(olVar, fhVar2);
                }
                objU = gjVarH.u();
                if (objU == qtVar) {
                    return qtVar;
                }
            } catch (Throwable th) {
                gjVarH.B();
                throw th;
            }
        } else {
            if (i4 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(objU);
        }
        return ((ol) objU).a;
    }

    public final void E(ee2 ee2Var, boolean z) {
        Throwable thQ;
        if (ee2Var instanceof ej) {
            Continuation continuation = (Continuation) ee2Var;
            if (z) {
                thQ = o();
                if (thQ == null) {
                    thQ = new co("Channel was closed");
                }
            } else {
                thQ = q();
            }
            continuation.resumeWith(new rl1(thQ));
            return;
        }
        if (ee2Var instanceof ej1) {
            gj gjVar = ((ej1) ee2Var).cont;
            ml mlVar = ol.Companion;
            Throwable thO = o();
            mlVar.getClass();
            gjVar.resumeWith(new ol(new ll(thO)));
            return;
        }
        if (!(ee2Var instanceof eh)) {
            cs.j(ee2Var, "Unexpected waiter: ");
            return;
        }
        eh ehVar = (eh) ee2Var;
        gj gjVar2 = ehVar.b;
        gjVar2.getClass();
        ehVar.b = null;
        ehVar.a = kh.j;
        Throwable thO2 = ehVar.c.o();
        if (thO2 == null) {
            gjVar2.resumeWith(Boolean.FALSE);
        } else {
            gjVar2.resumeWith(new rl1(thO2));
        }
    }

    public final boolean F(Object obj, Object obj2) {
        byte b2 = 0;
        hf0 fhVar = null;
        if (obj instanceof ej1) {
            gj gjVar = ((ej1) obj).cont;
            ol.Companion.getClass();
            ol olVar = new ol(obj2);
            if (this.onUndeliveredElement != null) {
                fhVar = new fh(3, this, ih.class, "onCancellationChannelResultImplDoNotCall", "onCancellationChannelResultImplDoNotCall-5_sEAP8(Ljava/lang/Throwable;Ljava/lang/Object;Lkotlin/coroutines/CoroutineContext;)V", 0, (byte) 1);
            }
            pl plVar = kh.a;
            i02 i02VarD = gjVar.d(olVar, fhVar);
            if (i02VarD == null) {
                return false;
            }
            gjVar.o(i02VarD);
            return true;
        }
        if (!(obj instanceof eh)) {
            if (!(obj instanceof ej)) {
                cs.j(obj, "Unexpected receiver type: ");
                return false;
            }
            ej ejVar = (ej) obj;
            fhVar = this.onUndeliveredElement != null ? new fh(3, this, ih.class, "onCancellationImplDoNotCall", "onCancellationImplDoNotCall(Ljava/lang/Throwable;Ljava/lang/Object;Lkotlin/coroutines/CoroutineContext;)V", 0, (byte) 0) : null;
            pl plVar2 = kh.a;
            i02 i02VarD2 = ejVar.d(obj2, fhVar);
            if (i02VarD2 == null) {
                return false;
            }
            ejVar.o(i02VarD2);
            return true;
        }
        eh ehVar = (eh) obj;
        gj gjVar2 = ehVar.b;
        gjVar2.getClass();
        ehVar.b = null;
        ehVar.a = obj2;
        Boolean bool = Boolean.TRUE;
        Function1<Object, w82> function1 = ehVar.c.onUndeliveredElement;
        fhVar = function1 != null ? new dh(function1, obj2, b2) : null;
        pl plVar3 = kh.a;
        i02 i02VarD3 = gjVar2.d(bool, fhVar);
        if (i02VarD3 == null) {
            return false;
        }
        gjVar2.o(i02VarD3);
        return true;
    }

    public final Object H(pl plVar, int i2, long j2, Object obj) {
        Object objL = plVar.l(i2);
        AtomicReferenceArray atomicReferenceArray = plVar.g;
        long j3 = p;
        if (objL == null) {
            if (j2 >= (qb.a.getLongVolatile(this, j3) & 1152921504606846975L)) {
                if (obj == null) {
                    return kh.l;
                }
                if (plVar.k(i2, objL, obj)) {
                    h();
                    return kh.k;
                }
            }
        } else if (objL == kh.BUFFERED && plVar.k(i2, objL, kh.g)) {
            h();
            Object obj2 = atomicReferenceArray.get(i2 * 2);
            plVar.n(i2, null);
            return obj2;
        }
        while (true) {
            Object objL2 = plVar.l(i2);
            if (objL2 == null || objL2 == kh.c) {
                if (j2 < (qb.a.getLongVolatile(this, j3) & 1152921504606846975L)) {
                    if (plVar.k(i2, objL2, kh.f)) {
                        h();
                        return kh.m;
                    }
                } else {
                    if (obj == null) {
                        return kh.l;
                    }
                    if (plVar.k(i2, objL2, obj)) {
                        h();
                        return kh.k;
                    }
                }
            } else if (objL2 != kh.BUFFERED) {
                i02 i02Var = kh.h;
                if (objL2 == i02Var) {
                    return kh.m;
                }
                if (objL2 == kh.f) {
                    return kh.m;
                }
                if (objL2 == kh.j) {
                    h();
                    return kh.m;
                }
                if (objL2 != kh.e && plVar.k(i2, objL2, kh.d)) {
                    boolean z = objL2 instanceof fe2;
                    if (z) {
                        objL2 = ((fe2) objL2).waiter;
                    }
                    if (G(objL2)) {
                        plVar.o(i2, kh.g);
                        h();
                        Object obj3 = atomicReferenceArray.get(i2 * 2);
                        plVar.n(i2, null);
                        return obj3;
                    }
                    plVar.o(i2, i02Var);
                    plVar.i();
                    if (z) {
                        h();
                    }
                    return kh.m;
                }
            } else if (plVar.k(i2, objL2, kh.g)) {
                h();
                Object obj4 = atomicReferenceArray.get(i2 * 2);
                plVar.n(i2, null);
                return obj4;
            }
        }
    }

    public final int I(pl plVar, int i2, Object obj, long j2, Object obj2, boolean z) {
        plVar.n(i2, obj);
        if (z) {
            return J(plVar, i2, obj, j2, obj2, z);
        }
        Object objL = plVar.l(i2);
        if (objL == null) {
            if (a(j2)) {
                if (plVar.k(i2, null, kh.BUFFERED)) {
                    return 1;
                }
            } else {
                if (obj2 == null) {
                    return 3;
                }
                if (plVar.k(i2, null, obj2)) {
                    return 2;
                }
            }
        } else if (objL instanceof ee2) {
            plVar.n(i2, null);
            if (F(objL, obj)) {
                plVar.o(i2, kh.g);
                return 0;
            }
            i02 i02Var = kh.i;
            if (plVar.g.getAndSet((i2 * 2) + 1, i02Var) == i02Var) {
                return 5;
            }
            plVar.m(i2, true);
            return 5;
        }
        return J(plVar, i2, obj, j2, obj2, z);
    }

    public final int J(pl plVar, int i2, Object obj, long j2, Object obj2, boolean z) {
        while (true) {
            Object objL = plVar.l(i2);
            if (objL == null) {
                if (!a(j2) || z) {
                    if (z) {
                        if (plVar.k(i2, null, kh.h)) {
                            plVar.i();
                            return 4;
                        }
                    } else {
                        if (obj2 == null) {
                            return 3;
                        }
                        if (plVar.k(i2, null, obj2)) {
                            return 2;
                        }
                    }
                } else if (plVar.k(i2, null, kh.BUFFERED)) {
                    break;
                }
            } else {
                if (objL != kh.c) {
                    i02 i02Var = kh.i;
                    if (objL == i02Var) {
                        plVar.n(i2, null);
                        return 5;
                    }
                    if (objL == kh.f) {
                        plVar.n(i2, null);
                        return 5;
                    }
                    if (objL == kh.j) {
                        plVar.n(i2, null);
                        w();
                        return 4;
                    }
                    plVar.n(i2, null);
                    if (objL instanceof fe2) {
                        objL = ((fe2) objL).waiter;
                    }
                    if (F(objL, obj)) {
                        plVar.o(i2, kh.g);
                        return 0;
                    }
                    if (plVar.g.getAndSet((i2 * 2) + 1, i02Var) != i02Var) {
                        plVar.m(i2, true);
                    }
                    return 5;
                }
                if (plVar.k(i2, objL, kh.BUFFERED)) {
                    break;
                }
            }
        }
        return 1;
    }

    public final void K(long j2) {
        ih ihVar = this;
        if (ihVar.y()) {
            return;
        }
        while (ihVar.m() <= j2) {
            ihVar = this;
        }
        int i2 = kh.b;
        int i3 = 0;
        while (true) {
            long j3 = l;
            if (i3 < i2) {
                long jM = ihVar.m();
                if (jM == (qb.a.getLongVolatile(ihVar, j3) & 4611686018427387903L) && jM == ihVar.m()) {
                    return;
                } else {
                    i3++;
                }
            } else {
                while (true) {
                    Unsafe unsafe = qb.a;
                    long longVolatile = unsafe.getLongVolatile(ihVar, j3);
                    if (unsafe.compareAndSwapLong(ihVar, l, longVolatile, hv1.NodeVisitedBit + (longVolatile & 4611686018427387903L))) {
                        break;
                    } else {
                        ihVar = this;
                    }
                }
                while (true) {
                    long jM2 = ihVar.m();
                    Unsafe unsafe2 = qb.a;
                    long longVolatile2 = unsafe2.getLongVolatile(ihVar, j3);
                    long j4 = longVolatile2 & 4611686018427387903L;
                    boolean z = (longVolatile2 & hv1.NodeVisitedBit) != 0;
                    if (jM2 == j4 && jM2 == ihVar.m()) {
                        break;
                    }
                    if (z) {
                        ihVar = this;
                    } else {
                        ihVar = this;
                        unsafe2.compareAndSwapLong(ihVar, l, longVolatile2, j4 + hv1.NodeVisitedBit);
                    }
                }
                while (true) {
                    Unsafe unsafe3 = qb.a;
                    long longVolatile3 = unsafe3.getLongVolatile(ihVar, j3);
                    if (unsafe3.compareAndSwapLong(ihVar, l, longVolatile3, longVolatile3 & 4611686018427387903L)) {
                        return;
                    } else {
                        ihVar = this;
                    }
                }
            }
        }
    }

    public final boolean a(long j2) {
        return j2 < m() || j2 < p() + ((long) this.a);
    }

    public final boolean b(Throwable th) {
        return d(th, false);
    }

    @Override // defpackage.el
    public final void c(CancellationException cancellationException) {
        if (cancellationException == null) {
            cancellationException = new CancellationException("Channel was cancelled");
        }
        d(cancellationException, true);
    }

    public final boolean d(Throwable th, boolean z) {
        boolean z2;
        Unsafe unsafe;
        long j2;
        long longVolatile;
        long j3;
        Object objectVolatile;
        Unsafe unsafe2;
        Unsafe unsafe3;
        long j4;
        long longVolatile2;
        Unsafe unsafe4;
        long j5;
        long longVolatile3;
        if (z) {
            do {
                unsafe4 = qb.a;
                j5 = p;
                longVolatile3 = unsafe4.getLongVolatile(this, j5);
                if (((int) (longVolatile3 >> 60)) != 0) {
                    break;
                }
                pl plVar = kh.a;
            } while (!unsafe4.compareAndSwapLong(this, j5, longVolatile3, (longVolatile3 & 1152921504606846975L) + zt0.FROZEN_MASK));
        }
        i02 i02Var = kh.q;
        while (true) {
            Unsafe unsafe5 = qb.a;
            long j6 = h;
            if (unsafe5.compareAndSwapObject(this, j6, i02Var, th)) {
                z2 = true;
                break;
            }
            if (unsafe5.getObjectVolatile(this, j6) != i02Var) {
                z2 = false;
                break;
            }
        }
        if (z) {
            do {
                unsafe3 = qb.a;
                j4 = p;
                longVolatile2 = unsafe3.getLongVolatile(this, j4);
            } while (!unsafe3.compareAndSwapLong(this, j4, longVolatile2, (longVolatile2 & 1152921504606846975L) + 3458764513820540928L));
        } else {
            do {
                unsafe = qb.a;
                j2 = p;
                longVolatile = unsafe.getLongVolatile(this, j2);
                int i2 = (int) (longVolatile >> 60);
                if (i2 == 0) {
                    j3 = (longVolatile & 1152921504606846975L) + zt0.CLOSED_MASK;
                } else {
                    if (i2 != 1) {
                        break;
                    }
                    j3 = (longVolatile & 1152921504606846975L) + 3458764513820540928L;
                }
            } while (!unsafe.compareAndSwapLong(this, j2, longVolatile, j3));
        }
        w();
        if (z2) {
            loop3: while (true) {
                Unsafe unsafe6 = qb.a;
                long j7 = k;
                objectVolatile = unsafe6.getObjectVolatile(this, j7);
                i02 i02Var2 = objectVolatile == null ? kh.o : kh.p;
                do {
                    unsafe2 = qb.a;
                    if (unsafe2.compareAndSwapObject(this, k, objectVolatile, i02Var2)) {
                        break loop3;
                    }
                } while (unsafe2.getObjectVolatile(this, j7) == objectVolatile);
            }
            if (objectVolatile != null) {
                d72.e(1, objectVolatile);
                ((Function1) objectVolatile).invoke(o());
                return z2;
            }
        }
        return z2;
    }

    @Override // defpackage.el
    public final Object e() {
        pl plVar;
        Unsafe unsafe = qb.a;
        long longVolatile = unsafe.getLongVolatile(this, n);
        long longVolatile2 = unsafe.getLongVolatile(this, p);
        if (u(longVolatile2, true)) {
            ml mlVar = ol.Companion;
            Throwable thO = o();
            mlVar.getClass();
            return new ll(thO);
        }
        long j2 = longVolatile2 & 1152921504606846975L;
        nl nlVar = ol.b;
        if (longVolatile >= j2) {
            ol.Companion.getClass();
            return nlVar;
        }
        Object obj = kh.i;
        pl plVar2 = (pl) unsafe.getObjectVolatile(this, m);
        while (!this.v()) {
            long andIncrement = c.getAndIncrement(this);
            long j3 = kh.SEGMENT_SIZE;
            long j4 = andIncrement / j3;
            int i2 = (int) (andIncrement % j3);
            if (plVar2.id != j4) {
                pl plVarI = this.i(j4, plVar2);
                if (plVarI == null) {
                    continue;
                } else {
                    plVar = plVarI;
                }
            } else {
                plVar = plVar2;
            }
            ih ihVar = this;
            Object objH = ihVar.H(plVar, i2, andIncrement, obj);
            plVar2 = plVar;
            if (objH == kh.k) {
                ee2 ee2Var = obj instanceof ee2 ? (ee2) obj : null;
                if (ee2Var != null) {
                    ee2Var.a(plVar2, i2);
                }
                ihVar.K(andIncrement);
                plVar2.i();
                ol.Companion.getClass();
                return nlVar;
            }
            if (objH != kh.m) {
                if (objH == kh.l) {
                    my1.k("unexpected");
                    return null;
                }
                plVar2.b();
                ol.Companion.getClass();
                return objH;
            }
            if (andIncrement < ihVar.r()) {
                plVar2.b();
            }
            this = ihVar;
        }
        ml mlVar2 = ol.Companion;
        Throwable thO2 = this.o();
        mlVar2.getClass();
        return new ll(thO2);
    }

    public final pl f(long j2) {
        oq oqVar;
        long j3;
        Unsafe unsafe;
        long j4;
        Unsafe unsafe2 = qb.a;
        Object objectVolatile = unsafe2.getObjectVolatile(this, j);
        pl plVar = (pl) unsafe2.getObjectVolatile(this, o);
        if (plVar.id > ((pl) objectVolatile).id) {
            objectVolatile = plVar;
        }
        pl plVar2 = (pl) unsafe2.getObjectVolatile(this, m);
        if (plVar2.id > ((pl) objectVolatile).id) {
            objectVolatile = plVar2;
        }
        oq oqVar2 = (oq) objectVolatile;
        loop0: while (true) {
            oqVar = oqVar2;
            while (true) {
                int i2 = oq.c;
                oqVar.getClass();
                Object objectVolatile2 = qb.a.getObjectVolatile(oqVar, oq.a);
                i02 i02Var = im0.a;
                if (objectVolatile2 == i02Var) {
                    break loop0;
                }
                oqVar2 = (oq) objectVolatile2;
                if (oqVar2 == null) {
                    do {
                        unsafe = qb.a;
                        j4 = oq.a;
                        if (unsafe.compareAndSwapObject(oqVar, j4, (Object) null, i02Var)) {
                            break loop0;
                        }
                    } while (unsafe.getObjectVolatile(oqVar, j4) == null);
                }
            }
        }
        pl plVar3 = (pl) oqVar;
        if (x()) {
            pl plVar4 = plVar3;
            loop3: while (true) {
                int i3 = kh.SEGMENT_SIZE - 1;
                while (true) {
                    if (-1 < i3) {
                        j3 = (plVar4.id * ((long) kh.SEGMENT_SIZE)) + ((long) i3);
                        if (j3 >= p()) {
                            while (true) {
                                Object objL = plVar4.l(i3);
                                if (objL != null && objL != kh.c) {
                                    if (objL != kh.BUFFERED) {
                                        break;
                                    }
                                    break loop3;
                                }
                                if (plVar4.k(i3, objL, kh.j)) {
                                    plVar4.i();
                                    break;
                                }
                            }
                            i3--;
                        }
                    } else {
                        plVar4 = (pl) ((oq) qb.a.getObjectVolatile(plVar4, oq.b));
                        if (plVar4 == null) {
                        }
                    }
                    j3 = -1;
                    break;
                }
            }
            if (j3 != -1) {
                g(j3);
            }
        }
        Object objQ = null;
        loop6: for (pl plVar5 = plVar3; plVar5 != null; plVar5 = (pl) ((oq) qb.a.getObjectVolatile(plVar5, oq.b))) {
            for (int i4 = kh.SEGMENT_SIZE - 1; -1 < i4; i4--) {
                if ((plVar5.id * ((long) kh.SEGMENT_SIZE)) + ((long) i4) < j2) {
                    break loop6;
                }
                while (true) {
                    Object objL2 = plVar5.l(i4);
                    if (objL2 != null && objL2 != kh.c) {
                        if (!(objL2 instanceof fe2)) {
                            if (!(objL2 instanceof ee2)) {
                                break;
                            }
                            if (plVar5.k(i4, objL2, kh.j)) {
                                objQ = gw.q(objQ, objL2);
                                plVar5.m(i4, true);
                                break;
                            }
                        } else {
                            if (plVar5.k(i4, objL2, kh.j)) {
                                objQ = gw.q(objQ, ((fe2) objL2).waiter);
                                plVar5.m(i4, true);
                                break;
                            }
                        }
                    } else {
                        if (plVar5.k(i4, objL2, kh.j)) {
                            plVar5.i();
                            break;
                        }
                    }
                }
            }
        }
        if (objQ != null) {
            if (!(objQ instanceof ArrayList)) {
                E((ee2) objQ, true);
                return plVar3;
            }
            ArrayList arrayList = (ArrayList) objQ;
            for (int size = arrayList.size() - 1; -1 < size; size--) {
                E((ee2) arrayList.get(size), true);
            }
        }
        return plVar3;
    }

    public final void g(long j2) {
        tp tpVarC;
        pl plVar = (pl) qb.a.getObjectVolatile(this, m);
        while (true) {
            Unsafe unsafe = qb.a;
            long j3 = n;
            long longVolatile = unsafe.getLongVolatile(this, j3);
            if (j2 < Math.max(((long) this.a) + longVolatile, this.m())) {
                return;
            }
            this = this;
            if (unsafe.compareAndSwapLong(this, j3, longVolatile, 1 + longVolatile)) {
                long j4 = kh.SEGMENT_SIZE;
                long j5 = longVolatile / j4;
                int i2 = (int) (longVolatile % j4);
                if (plVar.id != j5) {
                    pl plVarI = this.i(j5, plVar);
                    if (plVarI != null) {
                        plVar = plVarI;
                    }
                }
                pl plVar2 = plVar;
                Object objH = this.H(plVar2, i2, longVolatile, null);
                if (objH != kh.m) {
                    plVar2.b();
                    Function1<Object, w82> function1 = this.onUndeliveredElement;
                    if (function1 != null && (tpVarC = ah2.c(function1, objH, null)) != null) {
                        throw tpVarC;
                    }
                } else if (longVolatile < this.r()) {
                    plVar2.b();
                }
                plVar = plVar2;
            }
        }
    }

    public final void h() {
        Object objJ;
        Unsafe unsafe;
        ih ihVar = this;
        if (ihVar.y()) {
            return;
        }
        Unsafe unsafe2 = qb.a;
        long j2 = j;
        pl plVar = (pl) unsafe2.getObjectVolatile(ihVar, j2);
        while (true) {
            long andIncrement = d.getAndIncrement(ihVar);
            long j3 = andIncrement / ((long) kh.SEGMENT_SIZE);
            if (ihVar.r() <= andIncrement) {
                if (plVar.id < j3 && plVar.c() != null) {
                    ihVar.z(j3, plVar);
                }
                ihVar.s(1L);
                return;
            }
            if (plVar.id != j3) {
                jh jhVar = jh.INSTANCE;
                while (true) {
                    objJ = im0.j(plVar, j3, jhVar);
                    if (y23.m(objJ)) {
                        break;
                    }
                    js1 js1VarL = y23.l(objJ);
                    while (true) {
                        js1 js1Var = (js1) qb.a.getObjectVolatile(ihVar, j2);
                        if (js1Var.id >= js1VarL.id) {
                            ihVar = this;
                            break;
                        }
                        if (!js1VarL.j()) {
                            break;
                        }
                        do {
                            unsafe = qb.a;
                            ihVar = this;
                            if (unsafe.compareAndSwapObject(ihVar, j, js1Var, js1VarL)) {
                                if (!js1Var.f()) {
                                    break;
                                }
                                js1Var.e();
                                break;
                            }
                        } while (unsafe.getObjectVolatile(ihVar, j2) == js1Var);
                        if (js1VarL.f()) {
                            js1VarL.e();
                        }
                    }
                    ihVar = this;
                }
                pl plVar2 = null;
                if (y23.m(objJ)) {
                    ihVar.w();
                    ihVar.z(j3, plVar);
                    ihVar.s(1L);
                } else {
                    pl plVar3 = (pl) y23.l(objJ);
                    long j4 = plVar3.id;
                    if (j4 > j3) {
                        long j5 = kh.SEGMENT_SIZE;
                        if (qb.a.compareAndSwapLong(ihVar, i, 1 + andIncrement, j4 * j5)) {
                            ihVar.s((plVar3.id * j5) - andIncrement);
                        } else {
                            ihVar.s(1L);
                        }
                    } else {
                        plVar2 = plVar3;
                    }
                }
                if (plVar2 == null) {
                    continue;
                } else {
                    plVar = plVar2;
                }
            }
            int i2 = (int) (andIncrement % ((long) kh.SEGMENT_SIZE));
            Object objL = plVar.l(i2);
            boolean z = objL instanceof ee2;
            long j6 = n;
            if (!z || andIncrement < qb.a.getLongVolatile(ihVar, j6) || !plVar.k(i2, objL, kh.e)) {
                while (true) {
                    Object objL2 = plVar.l(i2);
                    if (objL2 instanceof ee2) {
                        if (andIncrement < qb.a.getLongVolatile(ihVar, j6)) {
                            if (plVar.k(i2, objL2, new fe2((ee2) objL2))) {
                                ihVar.s(1L);
                                return;
                            }
                        } else if (plVar.k(i2, objL2, kh.e)) {
                            if (!G(objL2)) {
                                plVar.o(i2, kh.h);
                                plVar.i();
                                break;
                            } else {
                                plVar.o(i2, kh.BUFFERED);
                                ihVar.s(1L);
                                return;
                            }
                        }
                    } else {
                        if (objL2 == kh.h) {
                            break;
                        }
                        if (objL2 == null) {
                            if (plVar.k(i2, objL2, kh.c)) {
                                ihVar.s(1L);
                                return;
                            }
                        } else if (objL2 == kh.BUFFERED || objL2 == kh.f || objL2 == kh.g || objL2 == kh.i || objL2 == kh.j) {
                            ihVar.s(1L);
                            return;
                        } else if (objL2 != kh.d) {
                            cs.j(objL2, "Unexpected cell state: ");
                            return;
                        }
                    }
                }
                ihVar.s(1L);
            } else if (G(objL)) {
                plVar.o(i2, kh.BUFFERED);
                ihVar.s(1L);
                return;
            } else {
                plVar.o(i2, kh.h);
                plVar.i();
                ihVar.s(1L);
            }
        }
    }

    public final pl i(long j2, pl plVar) {
        Object objJ;
        pl plVar2;
        Unsafe unsafe;
        long j3;
        long longVolatile;
        Unsafe unsafe2;
        pl plVar3 = kh.a;
        jh jhVar = jh.INSTANCE;
        loop0: while (true) {
            objJ = im0.j(plVar, j2, jhVar);
            if (!y23.m(objJ)) {
                js1 js1VarL = y23.l(objJ);
                while (true) {
                    Unsafe unsafe3 = qb.a;
                    long j4 = m;
                    js1 js1Var = (js1) unsafe3.getObjectVolatile(this, j4);
                    if (js1Var.id >= js1VarL.id) {
                        break loop0;
                    }
                    if (!js1VarL.j()) {
                        break;
                    }
                    do {
                        unsafe2 = qb.a;
                        if (unsafe2.compareAndSwapObject(this, m, js1Var, js1VarL)) {
                            if (!js1Var.f()) {
                                break loop0;
                            }
                            js1Var.e();
                            break loop0;
                        }
                    } while (unsafe2.getObjectVolatile(this, j4) == js1Var);
                    if (js1VarL.f()) {
                        js1VarL.e();
                    }
                }
            } else {
                break;
            }
        }
        if (y23.m(objJ)) {
            w();
            if (plVar.id * ((long) kh.SEGMENT_SIZE) < r()) {
                plVar.b();
                return null;
            }
        } else {
            pl plVar4 = (pl) y23.l(objJ);
            if (y() || j2 > m() / ((long) kh.SEGMENT_SIZE)) {
                plVar2 = plVar4;
                break;
            }
            loop3: while (true) {
                Unsafe unsafe4 = qb.a;
                long j5 = j;
                js1 js1Var2 = (js1) unsafe4.getObjectVolatile(this, j5);
                if (js1Var2.id >= plVar4.id || !plVar4.j()) {
                    plVar2 = plVar4;
                    break;
                }
                while (true) {
                    Unsafe unsafe5 = qb.a;
                    plVar2 = plVar4;
                    if (unsafe5.compareAndSwapObject(this, j, js1Var2, plVar4)) {
                        if (!js1Var2.f()) {
                            break loop3;
                        }
                        js1Var2.e();
                        break loop3;
                    }
                    if (unsafe5.getObjectVolatile(this, j5) != js1Var2) {
                        break;
                    }
                    plVar4 = plVar2;
                }
                if (plVar2.f()) {
                    plVar2.e();
                }
                plVar4 = plVar2;
            }
            long j6 = plVar2.id;
            if (j6 <= j2) {
                return plVar2;
            }
            long j7 = j6 * ((long) kh.SEGMENT_SIZE);
            do {
                unsafe = qb.a;
                j3 = n;
                longVolatile = unsafe.getLongVolatile(this, j3);
                if (longVolatile >= j7) {
                    break;
                }
            } while (!unsafe.compareAndSwapLong(this, j3, longVolatile, j7));
            if (plVar2.id * ((long) kh.SEGMENT_SIZE) < r()) {
                plVar2.b();
            }
        }
        return null;
    }

    @Override // defpackage.el
    public final eh iterator() {
        return new eh(this);
    }

    @Override // defpackage.qs1
    public Object j(Object obj) throws IllegalAccessException, InvocationTargetException {
        ih ihVar = this;
        Unsafe unsafe = qb.a;
        long longVolatile = unsafe.getLongVolatile(ihVar, p);
        long j2 = 1152921504606846975L;
        boolean z = ihVar.u(longVolatile, false) ? false : !ihVar.a(longVolatile & 1152921504606846975L);
        nl nlVar = ol.b;
        if (z) {
            ol.Companion.getClass();
            return nlVar;
        }
        Object obj2 = kh.h;
        pl plVar = (pl) unsafe.getObjectVolatile(ihVar, o);
        while (true) {
            long andIncrement = b.getAndIncrement(ihVar);
            long j3 = andIncrement & j2;
            boolean zU = ihVar.u(andIncrement, false);
            int i2 = kh.SEGMENT_SIZE;
            long j4 = i2;
            long j5 = j3 / j4;
            int i3 = (int) (j3 % j4);
            if (plVar.id != j5) {
                pl plVarL = ihVar.l(j5, plVar);
                if (plVarL != null) {
                    plVar = plVarL;
                } else {
                    if (zU) {
                        ml mlVar = ol.Companion;
                        Throwable thQ = ihVar.q();
                        mlVar.getClass();
                        return new ll(thQ);
                    }
                    j2 = 1152921504606846975L;
                }
            }
            int I = ihVar.I(plVar, i3, obj, j3, obj2, zU);
            if (I == 0) {
                plVar.b();
                ml mlVar2 = ol.Companion;
                w82 w82Var = w82.INSTANCE;
                mlVar2.getClass();
                return w82Var;
            }
            if (I == 1) {
                ml mlVar3 = ol.Companion;
                w82 w82Var2 = w82.INSTANCE;
                mlVar3.getClass();
                return w82Var2;
            }
            if (I == 2) {
                if (zU) {
                    plVar.i();
                    ml mlVar4 = ol.Companion;
                    Throwable thQ2 = q();
                    mlVar4.getClass();
                    return new ll(thQ2);
                }
                ee2 ee2Var = obj2 instanceof ee2 ? (ee2) obj2 : null;
                if (ee2Var != null) {
                    ee2Var.a(plVar, i3 + i2);
                }
                plVar.i();
                ol.Companion.getClass();
                return nlVar;
            }
            if (I == 3) {
                my1.k("unexpected");
                return null;
            }
            if (I == 4) {
                if (j3 < p()) {
                    plVar.b();
                }
                ml mlVar5 = ol.Companion;
                Throwable thQ3 = q();
                mlVar5.getClass();
                return new ll(thQ3);
            }
            if (I == 5) {
                plVar.b();
            }
            j2 = 1152921504606846975L;
            ihVar = this;
        }
    }

    /* JADX WARN: Code duplicated, block: B:87:0x014f  */
    /* JADX WARN: Code duplicated, block: B:89:0x0153 A[RETURN] */
    @Override // defpackage.qs1
    public Object k(Object obj, Continuation continuation) throws IllegalAccessException, InvocationTargetException {
        Object objU;
        qt qtVar;
        int i2;
        ih ihVar = this;
        Unsafe unsafe = qb.a;
        long j2 = o;
        pl plVar = (pl) unsafe.getObjectVolatile(ihVar, j2);
        while (true) {
            AtomicLongFieldUpdater atomicLongFieldUpdater = b;
            long andIncrement = atomicLongFieldUpdater.getAndIncrement(ihVar);
            long j3 = andIncrement & 1152921504606846975L;
            boolean zU = ihVar.u(andIncrement, false);
            int i3 = kh.SEGMENT_SIZE;
            long j4 = i3;
            long j5 = j3 / j4;
            int i4 = (int) (j3 % j4);
            if (plVar.id != j5) {
                pl plVarL = ihVar.l(j5, plVar);
                if (plVarL != null) {
                    plVar = plVarL;
                } else if (zU) {
                    Object objA = A(obj, continuation);
                    if (objA != qt.COROUTINE_SUSPENDED) {
                        break;
                    }
                    return objA;
                }
            }
            int I = ihVar.I(plVar, i4, obj, j3, null, zU);
            if (I == 0) {
                plVar.b();
                break;
            }
            if (I != 1) {
                if (I == 2) {
                    if (!zU) {
                        break;
                    }
                    plVar.i();
                    Object objA2 = A(obj, continuation);
                    if (objA2 != qt.COROUTINE_SUSPENDED) {
                        break;
                    }
                    return objA2;
                }
                if (I == 3) {
                    gj gjVarH = aj2.h(pl0.v(continuation));
                    try {
                        int I2 = I(plVar, i4, obj, j3, gjVarH, false);
                        if (I2 != 0) {
                            if (I2 != 1) {
                                if (I2 != 2) {
                                    if (I2 != 4) {
                                        String str = "unexpected";
                                        if (I2 != 5) {
                                            throw new IllegalStateException("unexpected");
                                        }
                                        plVar.b();
                                        pl plVar2 = (pl) qb.a.getObjectVolatile(this, j2);
                                        while (true) {
                                            long andIncrement2 = atomicLongFieldUpdater.getAndIncrement(this);
                                            long j6 = andIncrement2 & 1152921504606846975L;
                                            boolean zU2 = u(andIncrement2, false);
                                            int i5 = kh.SEGMENT_SIZE;
                                            atomicLongFieldUpdater = atomicLongFieldUpdater;
                                            long j7 = i5;
                                            long j8 = j6 / j7;
                                            int i6 = (int) (j6 % j7);
                                            if (plVar2.id != j8) {
                                                pl plVarL2 = l(j8, plVar2);
                                                if (plVarL2 != null) {
                                                    i2 = i6;
                                                    plVar2 = plVarL2;
                                                } else if (zU2) {
                                                }
                                            } else {
                                                i2 = i6;
                                            }
                                            int I3 = I(plVar2, i2, obj, j6, gjVarH, zU2);
                                            if (I3 == 0) {
                                                plVar2.b();
                                            } else if (I3 != 1) {
                                                if (I3 == 2) {
                                                    if (!zU2) {
                                                        gjVarH.a(plVar2, i2 + i5);
                                                        break;
                                                    }
                                                    plVar2.i();
                                                } else {
                                                    if (I3 == 3) {
                                                        throw new IllegalStateException(str);
                                                    }
                                                    if (I3 != 4) {
                                                        if (I3 == 5) {
                                                            plVar2.b();
                                                        }
                                                        str = str;
                                                    } else if (j6 < p()) {
                                                        plVar2.b();
                                                    }
                                                }
                                            }
                                        }
                                    } else if (j3 < p()) {
                                        plVar.b();
                                    }
                                    B(obj, gjVarH);
                                    break;
                                } else {
                                    gjVarH.a(plVar, i4 + i3);
                                }
                            }
                            objU = gjVarH.u();
                            qtVar = qt.COROUTINE_SUSPENDED;
                            if (objU != qtVar) {
                                objU = w82.INSTANCE;
                            }
                            if (objU == qtVar) {
                                break;
                            }
                            return objU;
                        }
                        plVar.b();
                        gjVarH.resumeWith(w82.INSTANCE);
                        objU = gjVarH.u();
                        qtVar = qt.COROUTINE_SUSPENDED;
                        if (objU != qtVar) {
                            objU = w82.INSTANCE;
                        }
                        if (objU == qtVar) {
                            break;
                        }
                        return objU;
                    } catch (Throwable th) {
                        gjVarH.B();
                        throw th;
                    }
                }
                if (I == 4) {
                    if (j3 < p()) {
                        plVar.b();
                    }
                    Object objA3 = A(obj, continuation);
                    if (objA3 != qt.COROUTINE_SUSPENDED) {
                        break;
                    }
                    return objA3;
                }
                if (I == 5) {
                    plVar.b();
                }
                ihVar = this;
            } else {
                break;
            }
        }
        return w82.INSTANCE;
    }

    public final pl l(long j2, pl plVar) {
        Object objJ;
        Unsafe unsafe;
        long j3;
        long longVolatile;
        long j4;
        Unsafe unsafe2;
        pl plVar2 = kh.a;
        jh jhVar = jh.INSTANCE;
        loop0: while (true) {
            objJ = im0.j(plVar, j2, jhVar);
            if (!y23.m(objJ)) {
                js1 js1VarL = y23.l(objJ);
                while (true) {
                    Unsafe unsafe3 = qb.a;
                    long j5 = o;
                    js1 js1Var = (js1) unsafe3.getObjectVolatile(this, j5);
                    if (js1Var.id >= js1VarL.id) {
                        break loop0;
                    }
                    if (!js1VarL.j()) {
                        break;
                    }
                    do {
                        unsafe2 = qb.a;
                        if (unsafe2.compareAndSwapObject(this, o, js1Var, js1VarL)) {
                            if (!js1Var.f()) {
                                break loop0;
                            }
                            js1Var.e();
                            break loop0;
                        }
                    } while (unsafe2.getObjectVolatile(this, j5) == js1Var);
                    if (js1VarL.f()) {
                        js1VarL.e();
                    }
                }
            } else {
                break;
            }
        }
        if (y23.m(objJ)) {
            w();
            if (plVar.id * ((long) kh.SEGMENT_SIZE) < p()) {
                plVar.b();
                return null;
            }
        } else {
            pl plVar3 = (pl) y23.l(objJ);
            long j6 = plVar3.id;
            if (j6 <= j2) {
                return plVar3;
            }
            long j7 = j6 * ((long) kh.SEGMENT_SIZE);
            do {
                unsafe = qb.a;
                j3 = p;
                longVolatile = unsafe.getLongVolatile(this, j3);
                j4 = 1152921504606846975L & longVolatile;
                if (j4 >= j7) {
                    break;
                }
            } while (!unsafe.compareAndSwapLong(this, j3, longVolatile, j4 + (((long) ((int) (longVolatile >> 60))) << 60)));
            if (plVar3.id * ((long) kh.SEGMENT_SIZE) < p()) {
                plVar3.b();
            }
        }
        return null;
    }

    public final long m() {
        return qb.a.getLongVolatile(this, i);
    }

    @Override // defpackage.el
    public final Object n(hp hpVar) {
        return C(this, hpVar);
    }

    public final Throwable o() {
        return (Throwable) qb.a.getObjectVolatile(this, h);
    }

    public final long p() {
        return qb.a.getLongVolatile(this, n);
    }

    public final Throwable q() {
        Throwable thO = o();
        return thO == null ? new eo("Channel was closed") : thO;
    }

    public final long r() {
        return qb.a.getLongVolatile(this, p) & 1152921504606846975L;
    }

    public final void s(long j2) {
        if ((e.addAndGet(this, j2) & hv1.NodeVisitedBit) != 0) {
            while ((qb.a.getLongVolatile(this, l) & hv1.NodeVisitedBit) != 0) {
            }
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final String toString() {
        String string;
        StringBuilder sb = new StringBuilder();
        Unsafe unsafe = qb.a;
        int longVolatile = (int) (unsafe.getLongVolatile(this, p) >> 60);
        if (longVolatile == 2) {
            sb.append("closed,");
        } else if (longVolatile == 3) {
            sb.append("cancelled,");
        }
        sb.append("capacity=" + this.a + ',');
        sb.append("data=[");
        int i2 = 0;
        List listI = vo.i(unsafe.getObjectVolatile(this, m), unsafe.getObjectVolatile(this, o), unsafe.getObjectVolatile(this, j));
        ArrayList arrayList = new ArrayList();
        for (Object obj : listI) {
            if (((pl) obj) != kh.a) {
                arrayList.add(obj);
            }
        }
        Iterator it = arrayList.iterator();
        if (!it.hasNext()) {
            kq0.p();
            return null;
        }
        Object next = it.next();
        if (it.hasNext()) {
            long j2 = ((pl) next).id;
            do {
                Object next2 = it.next();
                long j3 = ((pl) next2).id;
                if (j2 > j3) {
                    next = next2;
                    j2 = j3;
                }
            } while (it.hasNext());
        }
        pl plVar = (pl) next;
        long jP = p();
        long jR = r();
        loop2: while (true) {
            int i3 = kh.SEGMENT_SIZE;
            for (int i4 = i2; i4 < i3; i4++) {
                long j4 = (plVar.id * ((long) kh.SEGMENT_SIZE)) + ((long) i4);
                if (j4 >= jR && j4 >= jP) {
                    break loop2;
                }
                Object objL = plVar.l(i4);
                Object obj2 = plVar.g.get(i4 * 2);
                if (objL instanceof ej) {
                    string = (jR > j4 || j4 >= jP) ? (jP > j4 || j4 >= jR) ? "cont" : "send" : "receive";
                } else if (objL instanceof ej1) {
                    string = "receiveCatching";
                } else if (objL instanceof fe2) {
                    string = "EB(" + objL + ')';
                } else if (im0.c(objL, kh.d) || im0.c(objL, kh.e)) {
                    string = "resuming_sender";
                } else {
                    if (objL != null && !objL.equals(kh.c) && !objL.equals(kh.g) && !objL.equals(kh.f) && !objL.equals(kh.i) && !objL.equals(kh.h) && !objL.equals(kh.j)) {
                        string = objL.toString();
                    }
                }
                if (obj2 != null) {
                    sb.append("(" + string + ',' + obj2 + "),");
                } else {
                    sb.append(string + ',');
                }
            }
            plVar = (pl) plVar.c();
            if (plVar == null) {
                break;
            }
            i2 = 0;
        }
        if (sb.length() == 0) {
            throw new NoSuchElementException("Char sequence is empty.");
        }
        if (sb.charAt(sb.length() - 1) == ',') {
            sb.deleteCharAt(sb.length() - 1).getClass();
        }
        sb.append("]");
        return sb.toString();
    }

    public final boolean u(long j2, boolean z) throws IllegalAccessException, InvocationTargetException {
        int i2 = (int) (j2 >> 60);
        if (i2 != 0 && i2 != 1) {
            if (i2 == 2) {
                f(j2 & 1152921504606846975L);
                if (z) {
                    while (true) {
                        Unsafe unsafe = qb.a;
                        long j3 = m;
                        pl plVarI = (pl) unsafe.getObjectVolatile(this, j3);
                        long jP = p();
                        if (r() <= jP) {
                            break;
                        }
                        long j4 = kh.SEGMENT_SIZE;
                        long j5 = jP / j4;
                        if (plVarI.id != j5 && (plVarI = i(j5, plVarI)) == null) {
                            if (((pl) unsafe.getObjectVolatile(this, j3)).id < j5) {
                                break;
                            }
                        } else {
                            plVarI.b();
                            int i3 = (int) (jP % j4);
                            while (true) {
                                Object objL = plVarI.l(i3);
                                if (objL != null && objL != kh.c) {
                                    if (objL != kh.BUFFERED && (objL == kh.h || objL == kh.j || objL == kh.g || objL == kh.f || (objL != kh.e && (objL == kh.d || jP != p())))) {
                                        break;
                                        break;
                                        break;
                                        break;
                                        break;
                                        break;
                                    }
                                } else if (plVarI.k(i3, objL, kh.f)) {
                                    h();
                                    break;
                                }
                            }
                            qb.a.compareAndSwapLong(this, n, jP, jP + 1);
                        }
                    }
                }
            } else {
                if (i2 != 3) {
                    throw new IllegalStateException(b2.j(i2, "unexpected close status: ").toString());
                }
                pl plVarF = f(j2 & 1152921504606846975L);
                Function1<Object, w82> function1 = this.onUndeliveredElement;
                tp tpVarC = null;
                Object objQ = null;
                loop0: do {
                    AtomicReferenceArray atomicReferenceArray = plVarF.g;
                    for (int i4 = kh.SEGMENT_SIZE - 1; -1 < i4; i4--) {
                        long j6 = (plVarF.id * ((long) kh.SEGMENT_SIZE)) + ((long) i4);
                        while (true) {
                            Object objL2 = plVarF.l(i4);
                            if (objL2 == kh.g) {
                                break loop0;
                            }
                            if (objL2 != kh.BUFFERED) {
                                if (objL2 != kh.c && objL2 != null) {
                                    if (!(objL2 instanceof ee2) && !(objL2 instanceof fe2)) {
                                        i02 i02Var = kh.e;
                                        if (objL2 == i02Var || objL2 == kh.d) {
                                            break loop0;
                                        }
                                        if (objL2 != i02Var) {
                                            break;
                                        }
                                    } else {
                                        if (j6 < p()) {
                                            break loop0;
                                        }
                                        ee2 ee2Var = objL2 instanceof fe2 ? ((fe2) objL2).waiter : (ee2) objL2;
                                        if (plVarF.k(i4, objL2, kh.j)) {
                                            if (function1 != null) {
                                                tpVarC = ah2.c(function1, atomicReferenceArray.get(i4 * 2), tpVarC);
                                            }
                                            objQ = gw.q(objQ, ee2Var);
                                            plVarF.n(i4, null);
                                            plVarF.i();
                                            break;
                                        }
                                    }
                                } else {
                                    if (plVarF.k(i4, objL2, kh.j)) {
                                        plVarF.i();
                                        break;
                                    }
                                }
                            } else {
                                if (j6 < p()) {
                                    break loop0;
                                }
                                if (plVarF.k(i4, objL2, kh.j)) {
                                    if (function1 != null) {
                                        tpVarC = ah2.c(function1, atomicReferenceArray.get(i4 * 2), tpVarC);
                                    }
                                    plVarF.n(i4, null);
                                    plVarF.i();
                                    break;
                                }
                            }
                        }
                    }
                    plVarF = (pl) ((oq) qb.a.getObjectVolatile(plVarF, oq.b));
                } while (plVarF != null);
                if (objQ != null) {
                    if (objQ instanceof ArrayList) {
                        ArrayList arrayList = (ArrayList) objQ;
                        for (int size = arrayList.size() - 1; -1 < size; size--) {
                            E((ee2) arrayList.get(size), false);
                        }
                    } else {
                        E((ee2) objQ, false);
                    }
                }
                if (tpVarC != null) {
                    throw tpVarC;
                }
            }
            return true;
        }
        return false;
    }

    public final boolean v() {
        return u(qb.a.getLongVolatile(this, p), true);
    }

    public final boolean w() {
        return u(qb.a.getLongVolatile(this, p), false);
    }

    public boolean x() {
        return false;
    }

    public final boolean y() {
        long jM = m();
        return jM == 0 || jM == hu0.MAX_VALUE;
    }

    public final void z(long j2, pl plVar) {
        ih ihVar;
        pl plVar2;
        pl plVar3;
        while (plVar.id < j2 && (plVar3 = (pl) plVar.c()) != null) {
            plVar = plVar3;
        }
        while (true) {
            pl plVar4 = plVar;
            while (plVar4.d() && (plVar2 = (pl) plVar4.c()) != null) {
                plVar4 = plVar2;
            }
            while (true) {
                Unsafe unsafe = qb.a;
                long j3 = j;
                js1 js1Var = (js1) unsafe.getObjectVolatile(this, j3);
                if (js1Var.id >= plVar4.id) {
                    return;
                }
                if (!plVar4.j()) {
                    break;
                }
                while (true) {
                    Unsafe unsafe2 = qb.a;
                    ihVar = this;
                    if (unsafe2.compareAndSwapObject(ihVar, j, js1Var, plVar4)) {
                        if (js1Var.f()) {
                            js1Var.e();
                            return;
                        }
                        return;
                    } else if (unsafe2.getObjectVolatile(ihVar, j3) != js1Var) {
                        break;
                    } else {
                        this = ihVar;
                    }
                }
                if (plVar4.f()) {
                    plVar4.e();
                }
                this = ihVar;
            }
            plVar = plVar4;
        }
    }
}
