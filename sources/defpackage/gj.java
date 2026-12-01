package defpackage;

import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import java.util.concurrent.CancellationException;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class gj extends rz implements ej, rt, ee2 {
    public static final /* synthetic */ long c;
    public static final /* synthetic */ long d;
    public static final /* synthetic */ long e;
    private volatile /* synthetic */ int _decisionAndIndex$volatile;
    private volatile /* synthetic */ Object _parentHandle$volatile;
    private volatile /* synthetic */ Object _state$volatile;
    public final Continuation a;
    public final CoroutineContext b;

    static {
        Unsafe unsafe = qb.a;
        c = unsafe.objectFieldOffset(gj.class.getDeclaredField("_decisionAndIndex$volatile"));
        e = unsafe.objectFieldOffset(gj.class.getDeclaredField("_state$volatile"));
        d = unsafe.objectFieldOffset(gj.class.getDeclaredField("_parentHandle$volatile"));
    }

    public gj(int i, Continuation continuation) {
        super(i);
        this.a = continuation;
        this.b = continuation.getContext();
        this._decisionAndIndex$volatile = 536870911;
        this._state$volatile = e2.INSTANCE;
    }

    public static Object D(e71 e71Var, Object obj, int i, hf0 hf0Var) {
        if (obj instanceof sp) {
            return obj;
        }
        if (i != 1 && i != 2) {
            return obj;
        }
        if (hf0Var != null || (e71Var instanceof aj)) {
            return new qp(obj, e71Var instanceof aj ? (aj) e71Var : null, hf0Var, (Throwable) null, 16);
        }
        return obj;
    }

    public static void z(e71 e71Var, Object obj) {
        throw new IllegalStateException(("It's prohibited to register multiple handlers, tried to register " + e71Var + ", already has " + obj).toString());
    }

    public String A() {
        return "CancellableContinuation";
    }

    public final void B() {
        gj gjVar;
        Continuation continuation = this.a;
        Throwable th = null;
        oz ozVar = continuation instanceof oz ? (oz) continuation : null;
        if (ozVar != null) {
            long j = oz.a;
            loop0: while (true) {
                Object objectVolatile = qb.a.getObjectVolatile(ozVar, j);
                i02 i02Var = pz.REUSABLE_CLAIMED;
                if (objectVolatile == i02Var) {
                    while (true) {
                        Unsafe unsafe = qb.a;
                        gj gjVar2 = this;
                        gjVar = gjVar2;
                        if (unsafe.compareAndSwapObject(ozVar, oz.a, i02Var, gjVar2)) {
                            break loop0;
                        } else if (unsafe.getObjectVolatile(ozVar, j) != i02Var) {
                            break;
                        } else {
                            this = gjVar;
                        }
                    }
                    this = gjVar;
                } else {
                    gjVar = this;
                    if (!(objectVolatile instanceof Throwable)) {
                        cs.j(objectVolatile, "Inconsistent state ");
                        return;
                    }
                    while (true) {
                        Unsafe unsafe2 = qb.a;
                        if (unsafe2.compareAndSwapObject(ozVar, oz.a, objectVolatile, (Object) null)) {
                            th = (Throwable) objectVolatile;
                            break;
                        } else if (unsafe2.getObjectVolatile(ozVar, j) != objectVolatile) {
                            jj1.h("Failed requirement.");
                            return;
                        }
                    }
                }
            }
            if (th == null) {
                return;
            }
            gjVar.r();
            gjVar.q(th);
        }
    }

    public final void C(Object obj, int i, hf0 hf0Var) {
        gj gjVar;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = e;
            Object objectVolatile = unsafe.getObjectVolatile(this, j);
            if (!(objectVolatile instanceof e71)) {
                gj gjVar2 = this;
                if (objectVolatile instanceof jj) {
                    jj jjVar = (jj) objectVolatile;
                    if (unsafe.compareAndSwapInt(jjVar, jj.b, 0, 1)) {
                        if (hf0Var != null) {
                            gjVar2.n(hf0Var, jjVar.cause, obj);
                            return;
                        }
                        return;
                    }
                }
                cs.j(obj, "Already resumed, but proposed with update ");
                return;
            }
            Object objD = D((e71) objectVolatile, obj, i, hf0Var);
            while (true) {
                Unsafe unsafe2 = qb.a;
                gjVar = this;
                if (unsafe2.compareAndSwapObject(gjVar, e, objectVolatile, objD)) {
                    if (!gjVar.y()) {
                        gjVar.r();
                    }
                    gjVar.s(i);
                    return;
                } else if (unsafe2.getObjectVolatile(gjVar, j) != objectVolatile) {
                    break;
                } else {
                    this = gjVar;
                }
            }
            this = gjVar;
        }
    }

    @Override // defpackage.ee2
    public final void a(js1 js1Var, int i) {
        while (true) {
            Unsafe unsafe = qb.a;
            long j = c;
            int intVolatile = unsafe.getIntVolatile(this, j);
            if ((intVolatile & 536870911) != 536870911) {
                my1.k("invokeOnCancellation should be called at most once");
                return;
            }
            gj gjVar = this;
            if (unsafe.compareAndSwapInt(gjVar, j, intVolatile, ((intVolatile >> 29) << 29) + i)) {
                gjVar.x(js1Var);
                return;
            }
            this = gjVar;
        }
    }

    @Override // defpackage.rt
    public final rt b() {
        Continuation continuation = this.a;
        if (continuation instanceof rt) {
            return (rt) continuation;
        }
        return null;
    }

    @Override // defpackage.rz
    public final void c(CancellationException cancellationException) {
        CancellationException cancellationException2;
        gj gjVar;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = e;
            Object objectVolatile = unsafe.getObjectVolatile(this, j);
            if (objectVolatile instanceof e71) {
                my1.k("Not completed");
                return;
            }
            if (objectVolatile instanceof sp) {
                return;
            }
            if (objectVolatile instanceof qp) {
                qp qpVar = (qp) objectVolatile;
                if (qpVar.cancelCause != null) {
                    my1.k("Must be called at most once");
                    return;
                }
                qp qpVarA = qp.a(qpVar, null, cancellationException, 15);
                while (true) {
                    Unsafe unsafe2 = qb.a;
                    gj gjVar2 = this;
                    if (unsafe2.compareAndSwapObject(gjVar2, e, objectVolatile, qpVarA)) {
                        aj ajVar = qpVar.cancelHandler;
                        if (ajVar != null) {
                            gjVar2.m(ajVar, cancellationException);
                        }
                        hf0 hf0Var = qpVar.onCancellation;
                        if (hf0Var != null) {
                            gjVar2.n(hf0Var, cancellationException, qpVar.result);
                            return;
                        }
                        return;
                    }
                    if (unsafe2.getObjectVolatile(gjVar2, j) != objectVolatile) {
                        cancellationException2 = cancellationException;
                        gjVar = gjVar2;
                        break;
                    }
                    this = gjVar2;
                }
            } else {
                gj gjVar3 = this;
                CancellationException cancellationException3 = cancellationException;
                qp qpVar2 = new qp(objectVolatile, (aj) null, (hf0) null, cancellationException3, 14);
                cancellationException2 = cancellationException3;
                while (true) {
                    qp qpVar3 = qpVar2;
                    Unsafe unsafe3 = qb.a;
                    gjVar = gjVar3;
                    boolean zCompareAndSwapObject = unsafe3.compareAndSwapObject(gjVar, e, objectVolatile, qpVar3);
                    qpVar2 = qpVar3;
                    if (zCompareAndSwapObject) {
                        return;
                    }
                    if (unsafe3.getObjectVolatile(gjVar, j) != objectVolatile) {
                        break;
                    } else {
                        gjVar3 = gjVar;
                    }
                }
            }
            cancellationException = cancellationException2;
            this = gjVar;
        }
    }

    @Override // defpackage.ej
    public final i02 d(Object obj, hf0 hf0Var) {
        gj gjVar;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = e;
            Object objectVolatile = unsafe.getObjectVolatile(this, j);
            if (!(objectVolatile instanceof e71)) {
                return null;
            }
            Object objD = D((e71) objectVolatile, obj, this.resumeMode, hf0Var);
            while (true) {
                Unsafe unsafe2 = qb.a;
                gjVar = this;
                if (unsafe2.compareAndSwapObject(gjVar, e, objectVolatile, objD)) {
                    if (!gjVar.y()) {
                        gjVar.r();
                    }
                    return hj.RESUME_TOKEN;
                }
                if (unsafe2.getObjectVolatile(gjVar, j) != objectVolatile) {
                    break;
                }
                this = gjVar;
            }
            this = gjVar;
        }
    }

    @Override // defpackage.rz
    public final Continuation e() {
        return this.a;
    }

    @Override // defpackage.ej
    public final void f(at atVar, Object obj) {
        Continuation continuation = this.a;
        oz ozVar = continuation instanceof oz ? (oz) continuation : null;
        C(obj, (ozVar != null ? ozVar.dispatcher : null) == atVar ? 4 : this.resumeMode, null);
    }

    @Override // defpackage.ej
    public final void g(Function1 function1) {
        x(new zi(function1, (byte) 1));
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return this.b;
    }

    @Override // defpackage.ej
    public final void h(Object obj, hf0 hf0Var) {
        C(obj, this.resumeMode, hf0Var);
    }

    @Override // defpackage.rz
    public final Throwable i(Object obj) {
        Throwable thI = super.i(obj);
        if (thI != null) {
            return thI;
        }
        return null;
    }

    @Override // defpackage.rz
    public final Object j(Object obj) {
        return obj instanceof qp ? ((qp) obj).result : obj;
    }

    public final void m(aj ajVar, Throwable th) {
        try {
            ajVar.a(th);
        } catch (Throwable th2) {
            et.a(new tp("Exception in invokeOnCancellation handler for " + this, th2), this.b);
        }
    }

    public final void n(hf0 hf0Var, Throwable th, Object obj) {
        CoroutineContext coroutineContext = this.b;
        try {
            hf0Var.c(th, obj, coroutineContext);
        } catch (Throwable th2) {
            et.a(new tp("Exception in resume onCancellation handler for " + this, th2), coroutineContext);
        }
    }

    @Override // defpackage.ej
    public final void o(Object obj) {
        s(this.resumeMode);
    }

    public final void p(js1 js1Var, Throwable th) {
        CoroutineContext coroutineContext = this.b;
        int intVolatile = qb.a.getIntVolatile(this, c) & 536870911;
        if (intVolatile == 536870911) {
            my1.k("The index for Segment.onCancellation(..) is broken");
            return;
        }
        try {
            js1Var.h(intVolatile, coroutineContext);
        } catch (Throwable th2) {
            et.a(new tp("Exception in invokeOnCancellation handler for " + this, th2), coroutineContext);
        }
    }

    public final boolean q(Throwable th) {
        Throwable cancellationException;
        gj gjVar;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = e;
            Object objectVolatile = unsafe.getObjectVolatile(this, j);
            if (!(objectVolatile instanceof e71)) {
                return false;
            }
            boolean z = (objectVolatile instanceof aj) || (objectVolatile instanceof js1);
            if (th == null) {
                cancellationException = new CancellationException("Continuation " + this + " was cancelled normally");
            } else {
                cancellationException = th;
            }
            jj jjVar = new jj(cancellationException, z);
            while (true) {
                Unsafe unsafe2 = qb.a;
                gjVar = this;
                if (unsafe2.compareAndSwapObject(gjVar, e, objectVolatile, jjVar)) {
                    e71 e71Var = (e71) objectVolatile;
                    if (e71Var instanceof aj) {
                        gjVar.m((aj) objectVolatile, th);
                    } else if (e71Var instanceof js1) {
                        gjVar.p((js1) objectVolatile, th);
                    }
                    if (!gjVar.y()) {
                        gjVar.r();
                    }
                    gjVar.s(gjVar.resumeMode);
                    return true;
                }
                if (unsafe2.getObjectVolatile(gjVar, j) != objectVolatile) {
                    break;
                }
                this = gjVar;
            }
            this = gjVar;
        }
    }

    public final void r() {
        Unsafe unsafe = qb.a;
        long j = d;
        b00 b00Var = (b00) unsafe.getObjectVolatile(this, j);
        if (b00Var == null) {
            return;
        }
        b00Var.e();
        unsafe.putObjectVolatile(this, j, a71.INSTANCE);
    }

    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        Throwable thA = sl1.a(obj);
        if (thA != null) {
            obj = new sp(thA, false);
        }
        C(obj, this.resumeMode, null);
    }

    public final void s(int i) {
        while (true) {
            Unsafe unsafe = qb.a;
            long j = c;
            int intVolatile = unsafe.getIntVolatile(this, j);
            int i2 = intVolatile >> 29;
            if (i2 != 0) {
                if (i2 != 1) {
                    my1.k("Already resumed");
                    return;
                }
                boolean z = i == 4;
                Continuation continuation = this.a;
                if (!z && (continuation instanceof oz)) {
                    boolean z2 = i == 1 || i == 2;
                    int i3 = this.resumeMode;
                    if (z2 == (i3 == 1 || i3 == 2)) {
                        oz ozVar = (oz) continuation;
                        at atVar = ozVar.dispatcher;
                        CoroutineContext context = ozVar.continuation.getContext();
                        if (pz.c(atVar, context)) {
                            pz.b(atVar, context, this);
                            return;
                        }
                        d22.INSTANCE.getClass();
                        m60 m60VarA = d22.a();
                        if (m60VarA.b >= 4294967296L) {
                            m60VarA.J(this);
                            return;
                        }
                        m60VarA.K(true);
                        try {
                            sz.a(this, continuation, true);
                            do {
                            } while (m60VarA.M());
                        } catch (Throwable th) {
                            try {
                                this.k(th);
                            } finally {
                                m60VarA.I(true);
                            }
                        }
                        return;
                    }
                }
                sz.a(this, continuation, z);
                return;
            }
            gj gjVar = this;
            if (unsafe.compareAndSwapInt(gjVar, j, intVolatile, BasicMeasure.EXACTLY + (536870911 & intVolatile))) {
                return;
            } else {
                this = gjVar;
            }
        }
    }

    public Throwable t(pn0 pn0Var) {
        return pn0Var.q();
    }

    public final String toString() {
        String str;
        StringBuilder sb = new StringBuilder(A());
        sb.append('(');
        sb.append(gw.s(this.a));
        sb.append("){");
        Object objectVolatile = qb.a.getObjectVolatile(this, e);
        if (objectVolatile instanceof e71) {
            str = "Active";
        } else {
            str = objectVolatile instanceof jj ? "Cancelled" : "Completed";
        }
        sb.append(str);
        sb.append("}@");
        sb.append(gw.f(this));
        return sb.toString();
    }

    public final Object u() {
        fn0 fn0Var;
        boolean zY = y();
        while (true) {
            Unsafe unsafe = qb.a;
            long j = c;
            int intVolatile = unsafe.getIntVolatile(this, j);
            int i = intVolatile >> 29;
            if (i != 0) {
                if (i != 2) {
                    my1.k("Already suspended");
                    return null;
                }
                if (zY) {
                    this.B();
                }
                Object objectVolatile = unsafe.getObjectVolatile(this, e);
                if (objectVolatile instanceof sp) {
                    throw ((sp) objectVolatile).cause;
                }
                int i2 = this.resumeMode;
                if ((i2 != 1 && i2 != 2) || (fn0Var = (fn0) this.b.get(fn0.Key)) == null || fn0Var.a()) {
                    return this.j(objectVolatile);
                }
                CancellationException cancellationExceptionQ = fn0Var.q();
                this.c(cancellationExceptionQ);
                throw cancellationExceptionQ;
            }
            gj gjVar = this;
            if (unsafe.compareAndSwapInt(gjVar, j, intVolatile, 536870912 + (536870911 & intVolatile))) {
                if (((b00) unsafe.getObjectVolatile(gjVar, d)) == null) {
                    gjVar.w();
                }
                if (zY) {
                    gjVar.B();
                }
                return qt.COROUTINE_SUSPENDED;
            }
            this = gjVar;
        }
    }

    public final void v() {
        b00 b00VarW = w();
        if (b00VarW == null) {
            return;
        }
        Unsafe unsafe = qb.a;
        if (unsafe.getObjectVolatile(this, e) instanceof e71) {
            return;
        }
        b00VarW.e();
        unsafe.putObjectVolatile(this, d, a71.INSTANCE);
    }

    public final b00 w() {
        fn0 fn0Var = (fn0) this.b.get(fn0.Key);
        if (fn0Var == null) {
            return null;
        }
        b00 b00VarC = in0.c(fn0Var, true, new xl(this));
        while (true) {
            Unsafe unsafe = qb.a;
            long j = d;
            gj gjVar = this;
            if (unsafe.compareAndSwapObject(gjVar, j, (Object) null, b00VarC) || unsafe.getObjectVolatile(gjVar, j) != null) {
                break;
            }
            this = gjVar;
        }
        return b00VarC;
    }

    public final void x(e71 e71Var) {
        e71 e71Var2;
        gj gjVar;
        gj gjVar2;
        Unsafe unsafe;
        while (true) {
            Unsafe unsafe2 = qb.a;
            long j = e;
            Object objectVolatile = unsafe2.getObjectVolatile(this, j);
            if (objectVolatile instanceof e2) {
                while (true) {
                    Unsafe unsafe3 = qb.a;
                    gj gjVar3 = this;
                    e71 e71Var3 = e71Var;
                    gjVar = gjVar3;
                    e71Var2 = e71Var3;
                    if (unsafe3.compareAndSwapObject(gjVar3, e, objectVolatile, e71Var3)) {
                        return;
                    }
                    if (unsafe3.getObjectVolatile(gjVar, j) != objectVolatile) {
                        break;
                    }
                    this = gjVar;
                    e71Var = e71Var2;
                }
            } else {
                e71Var2 = e71Var;
                gjVar = this;
                if ((objectVolatile instanceof aj) || (objectVolatile instanceof js1)) {
                    z(e71Var2, objectVolatile);
                    throw null;
                }
                if (objectVolatile instanceof sp) {
                    sp spVar = (sp) objectVolatile;
                    if (!unsafe2.compareAndSwapInt(spVar, sp.a, 0, 1)) {
                        z(e71Var2, objectVolatile);
                        throw null;
                    }
                    if (objectVolatile instanceof jj) {
                        Throwable th = spVar.cause;
                        if (e71Var2 instanceof aj) {
                            gjVar.m((aj) e71Var2, th);
                            return;
                        } else {
                            gjVar.p((js1) e71Var2, th);
                            return;
                        }
                    }
                    return;
                }
                if (objectVolatile instanceof qp) {
                    qp qpVar = (qp) objectVolatile;
                    if (qpVar.cancelHandler != null) {
                        z(e71Var2, objectVolatile);
                        throw null;
                    }
                    if (e71Var2 instanceof js1) {
                        return;
                    }
                    aj ajVar = (aj) e71Var2;
                    Throwable th2 = qpVar.cancelCause;
                    if (th2 != null) {
                        gjVar.m(ajVar, th2);
                        return;
                    }
                    qp qpVarA = qp.a(qpVar, ajVar, null, 29);
                    do {
                        unsafe = qb.a;
                        if (unsafe.compareAndSwapObject(gjVar, e, objectVolatile, qpVarA)) {
                            return;
                        }
                    } while (unsafe.getObjectVolatile(gjVar, j) == objectVolatile);
                } else {
                    if (e71Var2 instanceof js1) {
                        return;
                    }
                    qp qpVar2 = new qp(objectVolatile, (aj) e71Var2, (hf0) null, (Throwable) null, 28);
                    while (true) {
                        qp qpVar3 = qpVar2;
                        Unsafe unsafe4 = qb.a;
                        gjVar2 = gjVar;
                        boolean zCompareAndSwapObject = unsafe4.compareAndSwapObject(gjVar2, e, objectVolatile, qpVar3);
                        qpVar2 = qpVar3;
                        if (zCompareAndSwapObject) {
                            return;
                        }
                        if (unsafe4.getObjectVolatile(gjVar2, j) != objectVolatile) {
                            break;
                        } else {
                            gjVar = gjVar2;
                        }
                    }
                }
                this = gjVar2;
                e71Var = e71Var2;
            }
            gjVar2 = gjVar;
            this = gjVar2;
            e71Var = e71Var2;
        }
    }

    public final boolean y() {
        if (this.resumeMode == 2) {
            return qb.a.getObjectVolatile((oz) this.a, oz.a) != null;
        }
        return false;
    }
}
