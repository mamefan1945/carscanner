package defpackage;

import java.lang.reflect.InvocationTargetException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.IdentityHashMap;
import java.util.Set;
import java.util.concurrent.CancellationException;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.f;
import kotlin.coroutines.g;
import kotlin.jvm.functions.Function2;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class pn0 implements fn0, bm, fa1 {
    public static final /* synthetic */ long a;
    public static final /* synthetic */ long b;
    private volatile /* synthetic */ Object _parentHandle$volatile;
    private volatile /* synthetic */ Object _state$volatile;

    static {
        Unsafe unsafe = qb.a;
        b = unsafe.objectFieldOffset(pn0.class.getDeclaredField("_state$volatile"));
        a = unsafe.objectFieldOffset(pn0.class.getDeclaredField("_parentHandle$volatile"));
    }

    public pn0(boolean z) {
        this._state$volatile = z ? qn0.f : qn0.e;
    }

    public static zl P(vt0 vt0Var) {
        while (vt0Var.k()) {
            vt0Var = vt0Var.j();
        }
        while (true) {
            vt0Var = vt0Var.i();
            if (!vt0Var.k()) {
                if (vt0Var instanceof zl) {
                    return (zl) vt0Var;
                }
                if (vt0Var instanceof y61) {
                    return null;
                }
            }
        }
    }

    public static String W(Object obj) {
        if (!(obj instanceof on0)) {
            if (obj instanceof qk0) {
                return ((qk0) obj).a() ? "Active" : "New";
            }
            return obj instanceof sp ? "Cancelled" : "Completed";
        }
        on0 on0Var = (on0) obj;
        if (on0Var.e()) {
            return "Cancelling";
        }
        return on0Var.f() ? "Completing" : "Active";
    }

    public final Throwable A(Object obj) {
        Throwable thD;
        if (obj instanceof Throwable) {
            return (Throwable) obj;
        }
        pn0 pn0Var = (pn0) ((fa1) obj);
        Object objG = pn0Var.G();
        if (objG instanceof on0) {
            thD = ((on0) objG).d();
        } else if (objG instanceof sp) {
            thD = ((sp) objG).cause;
        } else {
            if (objG instanceof qk0) {
                cs.j(objG, "Cannot be cancelling child in this state: ");
                return null;
            }
            thD = null;
        }
        CancellationException cancellationException = thD instanceof CancellationException ? (CancellationException) thD : null;
        return cancellationException == null ? new gn0("Parent job is ".concat(W(objG)), thD, pn0Var) : cancellationException;
    }

    public final Object B(on0 on0Var, Object obj) throws Throwable {
        Throwable th;
        pn0 pn0Var;
        on0 on0Var2;
        sp spVar = obj instanceof sp ? (sp) obj : null;
        Throwable th2 = spVar != null ? spVar.cause : null;
        synchronized (on0Var) {
            try {
                on0Var.e();
                ArrayList arrayListG = on0Var.g(th2);
                Throwable thC = C(on0Var, arrayListG);
                if (thC != null) {
                    try {
                        if (arrayListG.size() > 1) {
                            Set setNewSetFromMap = Collections.newSetFromMap(new IdentityHashMap(arrayListG.size()));
                            int size = arrayListG.size();
                            int i = 0;
                            while (i < size) {
                                Object obj2 = arrayListG.get(i);
                                i++;
                                Throwable th3 = (Throwable) obj2;
                                if (th3 != thC && th3 != thC && !(th3 instanceof CancellationException) && setNewSetFromMap.add(th3)) {
                                    e03.a(thC, th3);
                                }
                            }
                        }
                    } catch (Throwable th4) {
                        th = th4;
                        throw th;
                    }
                }
                if (thC != null && thC != th2) {
                    obj = new sp(thC, false);
                }
                if (thC != null && (v(thC) || H(thC))) {
                    obj.getClass();
                    qb.a.compareAndSwapInt((sp) obj, sp.a, 0, 1);
                }
                R(obj);
                Object rk0Var = obj instanceof qk0 ? new rk0((qk0) obj) : obj;
                while (true) {
                    Unsafe unsafe = qb.a;
                    long j = b;
                    pn0Var = this;
                    on0Var2 = on0Var;
                    if (unsafe.compareAndSwapObject(pn0Var, j, on0Var2, rk0Var) || unsafe.getObjectVolatile(pn0Var, j) != on0Var2) {
                        break;
                    }
                    this = pn0Var;
                    on0Var = on0Var2;
                }
                pn0Var.z(on0Var2, obj);
                return obj;
            } catch (Throwable th5) {
                th = th5;
            }
        }
    }

    public final Throwable C(on0 on0Var, ArrayList arrayList) {
        Object obj;
        Object obj2 = null;
        if (arrayList.isEmpty()) {
            if (on0Var.e()) {
                return new gn0(x(), null, this);
            }
            return null;
        }
        int size = arrayList.size();
        int i = 0;
        int i2 = 0;
        do {
            if (i2 >= size) {
                obj = null;
                break;
            }
            obj = arrayList.get(i2);
            i2++;
        } while (((Throwable) obj) instanceof CancellationException);
        Throwable th = (Throwable) obj;
        if (th != null) {
            return th;
        }
        Throwable th2 = (Throwable) arrayList.get(0);
        if (th2 instanceof v22) {
            int size2 = arrayList.size();
            while (i < size2) {
                Object obj3 = arrayList.get(i);
                i++;
                Throwable th3 = (Throwable) obj3;
                if (th3 != th2 && (th3 instanceof v22)) {
                    obj2 = obj3;
                    break;
                }
            }
            Throwable th4 = (Throwable) obj2;
            if (th4 != null) {
                return th4;
            }
        }
        return th2;
    }

    public boolean D() {
        return true;
    }

    public boolean E() {
        return this instanceof pp;
    }

    public final y61 F(qk0 qk0Var) {
        y61 y61VarC = qk0Var.c();
        if (y61VarC != null) {
            return y61VarC;
        }
        if (qk0Var instanceof s40) {
            return new y61();
        }
        if (qk0Var instanceof jn0) {
            U((jn0) qk0Var);
            return null;
        }
        cs.j(qk0Var, "State should have list: ");
        return null;
    }

    public final Object G() {
        return qb.a.getObjectVolatile(this, b);
    }

    public boolean H(Throwable th) {
        return false;
    }

    public final void J(fn0 fn0Var) {
        long j = a;
        if (fn0Var == null) {
            qb.a.putObjectVolatile(this, j, a71.INSTANCE);
            return;
        }
        fn0Var.start();
        yl ylVarM = fn0Var.m(this);
        Unsafe unsafe = qb.a;
        unsafe.putObjectVolatile(this, j, ylVarM);
        if (G() instanceof qk0) {
            return;
        }
        ylVarM.e();
        unsafe.putObjectVolatile(this, j, a71.INSTANCE);
    }

    public final b00 K(boolean z, jn0 jn0Var) {
        pn0 pn0Var;
        jn0 jn0Var2;
        boolean zD;
        jn0Var.job = this;
        loop0: while (true) {
            Object objG = this.G();
            if (objG instanceof s40) {
                s40 s40Var = (s40) objG;
                if (s40Var.a) {
                    while (true) {
                        Unsafe unsafe = qb.a;
                        long j = b;
                        pn0Var = this;
                        jn0Var2 = jn0Var;
                        if (unsafe.compareAndSwapObject(pn0Var, j, objG, jn0Var2)) {
                            break loop0;
                        }
                        if (unsafe.getObjectVolatile(pn0Var, j) != objG) {
                            break;
                        }
                        this = pn0Var;
                        jn0Var = jn0Var2;
                    }
                } else {
                    pn0Var = this;
                    jn0Var2 = jn0Var;
                    pn0Var.T(s40Var);
                }
                this = pn0Var;
                jn0Var = jn0Var2;
            } else {
                pn0Var = this;
                jn0Var2 = jn0Var;
                if (!(objG instanceof qk0)) {
                    if (z) {
                        Object objG2 = pn0Var.G();
                        sp spVar = objG2 instanceof sp ? (sp) objG2 : null;
                        jn0Var2.n(spVar != null ? spVar.cause : null);
                    }
                    return a71.INSTANCE;
                }
                qk0 qk0Var = (qk0) objG;
                y61 y61VarC = qk0Var.c();
                if (y61VarC == null) {
                    pn0Var.U((jn0) objG);
                } else {
                    if (jn0Var2.m()) {
                        on0 on0Var = qk0Var instanceof on0 ? (on0) qk0Var : null;
                        Throwable thD = on0Var != null ? on0Var.d() : null;
                        if (thD != null) {
                            if (z) {
                                jn0Var2.n(thD);
                            }
                            return a71.INSTANCE;
                        }
                        zD = y61VarC.d(jn0Var2, 5);
                    } else {
                        zD = y61VarC.d(jn0Var2, 1);
                    }
                    if (zD) {
                        break;
                    }
                }
                this = pn0Var;
                jn0Var = jn0Var2;
            }
        }
        return jn0Var2;
    }

    public boolean L() {
        return this instanceof uf;
    }

    public final boolean M(Object obj) {
        Object objX;
        do {
            objX = X(G(), obj);
            if (objX == qn0.a) {
                return false;
            }
            if (objX == qn0.COMPLETING_WAITING_CHILDREN) {
                return true;
            }
        } while (objX == qn0.b);
        p(objX);
        return true;
    }

    public final Object N(Object obj) throws IllegalAccessException, InvocationTargetException {
        Object objX;
        do {
            objX = X(G(), obj);
            if (objX == qn0.a) {
                String str = "Job " + this + " is already complete or completing, but is being completed with " + obj;
                sp spVar = obj instanceof sp ? (sp) obj : null;
                throw new IllegalStateException(str, spVar != null ? spVar.cause : null);
            }
        } while (objX == qn0.b);
        return objX;
    }

    public String O() {
        return getClass().getSimpleName();
    }

    public final void Q(y61 y61Var, Throwable th) throws IllegalAccessException, InvocationTargetException {
        y61Var.d(new qs0(4), 4);
        Object objH = y61Var.h();
        objH.getClass();
        tp tpVar = null;
        for (vt0 vt0VarI = (vt0) objH; !vt0VarI.equals(y61Var); vt0VarI = vt0VarI.i()) {
            if ((vt0VarI instanceof jn0) && ((jn0) vt0VarI).m()) {
                try {
                    ((jn0) vt0VarI).n(th);
                } catch (Throwable th2) {
                    if (tpVar != null) {
                        e03.a(tpVar, th2);
                    } else {
                        tpVar = new tp("Exception in completion handler " + vt0VarI + " for " + this, th2);
                    }
                }
            }
        }
        if (tpVar != null) {
            I(tpVar);
        }
        v(th);
    }

    public final void T(s40 s40Var) {
        y61 y61Var = new y61();
        Object pk0Var = s40Var.a ? y61Var : new pk0(y61Var);
        while (true) {
            Unsafe unsafe = qb.a;
            long j = b;
            pn0 pn0Var = this;
            s40 s40Var2 = s40Var;
            if (unsafe.compareAndSwapObject(pn0Var, j, s40Var2, pk0Var) || unsafe.getObjectVolatile(pn0Var, j) != s40Var2) {
                return;
            }
            this = pn0Var;
            s40Var = s40Var2;
        }
    }

    public final void U(jn0 jn0Var) {
        jn0 jn0Var2;
        pn0 pn0Var;
        y61 y61Var = new y61();
        Unsafe unsafe = qb.a;
        unsafe.putObjectVolatile(y61Var, vt0.b, jn0Var);
        long j = vt0.a;
        unsafe.putObjectVolatile(y61Var, j, jn0Var);
        loop0: while (true) {
            if (jn0Var.h() != jn0Var) {
                jn0Var2 = jn0Var;
                break;
            }
            while (true) {
                Unsafe unsafe2 = qb.a;
                jn0Var2 = jn0Var;
                if (unsafe2.compareAndSwapObject(jn0Var2, vt0.a, jn0Var, y61Var)) {
                    y61Var.g(jn0Var2);
                    break loop0;
                }
                pn0Var = this;
                jn0Var = jn0Var2;
                if (unsafe2.getObjectVolatile(jn0Var2, j) != jn0Var2) {
                    break;
                } else {
                    this = pn0Var;
                }
            }
            this = pn0Var;
        }
        vt0 vt0VarI = jn0Var2.i();
        while (true) {
            Unsafe unsafe3 = qb.a;
            long j2 = b;
            pn0 pn0Var2 = this;
            if (unsafe3.compareAndSwapObject(pn0Var2, j2, jn0Var2, vt0VarI) || unsafe3.getObjectVolatile(pn0Var2, j2) != jn0Var2) {
                return;
            } else {
                this = pn0Var2;
            }
        }
    }

    public final int V(Object obj) {
        Unsafe unsafe;
        boolean z = obj instanceof s40;
        long j = b;
        if (!z) {
            pn0 pn0Var = this;
            Object obj2 = obj;
            if (!(obj2 instanceof pk0)) {
                return 0;
            }
            y61 y61Var = ((pk0) obj2).a;
            do {
                pn0 pn0Var2 = pn0Var;
                unsafe = qb.a;
                Object obj3 = obj2;
                boolean zCompareAndSwapObject = unsafe.compareAndSwapObject(pn0Var2, b, obj3, y61Var);
                pn0Var = pn0Var2;
                obj2 = obj3;
                if (zCompareAndSwapObject) {
                    pn0Var.S();
                    return 1;
                }
            } while (unsafe.getObjectVolatile(pn0Var, j) == obj2);
            return -1;
        }
        if (((s40) obj).a) {
            return 0;
        }
        while (true) {
            Unsafe unsafe2 = qb.a;
            pn0 pn0Var3 = this;
            Object obj4 = obj;
            if (unsafe2.compareAndSwapObject(pn0Var3, b, obj4, qn0.f)) {
                pn0Var3.S();
                return 1;
            }
            if (unsafe2.getObjectVolatile(pn0Var3, j) != obj4) {
                return -1;
            }
            this = pn0Var3;
            obj = obj4;
        }
    }

    public final Object X(Object obj, Object obj2) throws IllegalAccessException, InvocationTargetException {
        if (!(obj instanceof qk0)) {
            return qn0.a;
        }
        if ((!(obj instanceof s40) && !(obj instanceof jn0)) || (obj instanceof zl) || (obj2 instanceof sp)) {
            pn0 pn0Var = this;
            qk0 qk0Var = (qk0) obj;
            y61 y61VarF = pn0Var.F(qk0Var);
            if (y61VarF == null) {
                return qn0.b;
            }
            on0 on0Var = qk0Var instanceof on0 ? (on0) qk0Var : null;
            if (on0Var == null) {
                on0Var = new on0(y61VarF, null);
            }
            on0 on0Var2 = on0Var;
            synchronized (on0Var2) {
                if (on0Var2.f()) {
                    return qn0.a;
                }
                qb.a.putIntVolatile(on0Var2, on0.c, 1);
                if (on0Var2 != qk0Var) {
                    while (true) {
                        Unsafe unsafe = qb.a;
                        long j = b;
                        pn0 pn0Var2 = pn0Var;
                        pn0Var = pn0Var2;
                        if (unsafe.compareAndSwapObject(pn0Var2, j, qk0Var, on0Var2)) {
                            break;
                        }
                        if (unsafe.getObjectVolatile(pn0Var, j) != qk0Var) {
                            return qn0.b;
                        }
                    }
                }
                boolean zE = on0Var2.e();
                sp spVar = obj2 instanceof sp ? (sp) obj2 : null;
                if (spVar != null) {
                    on0Var2.b(spVar.cause);
                }
                Throwable thD = zE ? null : on0Var2.d();
                if (thD != null) {
                    pn0Var.Q(y61VarF, thD);
                }
                zl zlVarP = P(y61VarF);
                if (zlVarP != null && pn0Var.Y(on0Var2, zlVarP, obj2)) {
                    return qn0.COMPLETING_WAITING_CHILDREN;
                }
                y61VarF.d(new qs0(2), 2);
                zl zlVarP2 = P(y61VarF);
                return (zlVarP2 == null || !pn0Var.Y(on0Var2, zlVarP2, obj2)) ? pn0Var.B(on0Var2, obj2) : qn0.COMPLETING_WAITING_CHILDREN;
            }
        }
        qk0 qk0Var2 = (qk0) obj;
        Object rk0Var = obj2 instanceof qk0 ? new rk0((qk0) obj2) : obj2;
        while (true) {
            Unsafe unsafe2 = qb.a;
            long j2 = b;
            pn0 pn0Var3 = this;
            if (unsafe2.compareAndSwapObject(pn0Var3, j2, qk0Var2, rk0Var)) {
                pn0Var3.R(obj2);
                pn0Var3.z(qk0Var2, obj2);
                return obj2;
            }
            if (unsafe2.getObjectVolatile(pn0Var3, j2) != qk0Var2) {
                return qn0.b;
            }
            this = pn0Var3;
        }
    }

    public final boolean Y(on0 on0Var, zl zlVar, Object obj) {
        while (in0.c(zlVar.childJob, false, new nn0(this, on0Var, zlVar, obj)) == a71.INSTANCE) {
            zlVar = P(zlVar);
            if (zlVar == null) {
                return false;
            }
        }
        return true;
    }

    @Override // defpackage.fn0
    public boolean a() {
        Object objG = G();
        return (objG instanceof qk0) && ((qk0) objG).a();
    }

    @Override // defpackage.fn0, defpackage.el
    public void c(CancellationException cancellationException) throws IllegalAccessException, InvocationTargetException {
        if (cancellationException == null) {
            cancellationException = new gn0(x(), null, this);
        }
        u(cancellationException);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final Object fold(Object obj, Function2 function2) {
        return f.a(this, obj, function2);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final g get(CoroutineContext.Key key) {
        return f.b(this, key);
    }

    @Override // kotlin.coroutines.g
    public final CoroutineContext.Key getKey() {
        return fn0.Key;
    }

    @Override // defpackage.fn0
    public final b00 i(uh2 uh2Var) {
        return K(true, new um0(uh2Var));
    }

    @Override // defpackage.fn0
    public final boolean isCancelled() {
        Object objG = G();
        if (objG instanceof sp) {
            return true;
        }
        return (objG instanceof on0) && ((on0) objG).e();
    }

    @Override // defpackage.fn0
    public final b00 l(boolean z, boolean z2, qm0 qm0Var) {
        return K(z2, z ? new tm0(qm0Var) : new um0(qm0Var));
    }

    @Override // defpackage.fn0
    public final yl m(pn0 pn0Var) {
        pn0 pn0Var2;
        zl zlVar = new zl(pn0Var);
        zlVar.job = this;
        loop0: while (true) {
            Object objG = this.G();
            if (objG instanceof s40) {
                s40 s40Var = (s40) objG;
                if (s40Var.a) {
                    while (true) {
                        Unsafe unsafe = qb.a;
                        long j = b;
                        pn0Var2 = this;
                        if (unsafe.compareAndSwapObject(pn0Var2, j, objG, zlVar)) {
                            break loop0;
                        }
                        if (unsafe.getObjectVolatile(pn0Var2, j) != objG) {
                            break;
                        }
                        this = pn0Var2;
                    }
                } else {
                    pn0Var2 = this;
                    pn0Var2.T(s40Var);
                }
                this = pn0Var2;
            } else {
                pn0Var2 = this;
                Throwable thD = null;
                if (!(objG instanceof qk0)) {
                    Object objG2 = pn0Var2.G();
                    sp spVar = objG2 instanceof sp ? (sp) objG2 : null;
                    zlVar.n(spVar != null ? spVar.cause : null);
                    return a71.INSTANCE;
                }
                y61 y61VarC = ((qk0) objG).c();
                if (y61VarC != null) {
                    if (!y61VarC.d(zlVar, 7)) {
                        boolean zD = y61VarC.d(zlVar, 3);
                        Object objG3 = pn0Var2.G();
                        if (objG3 instanceof on0) {
                            thD = ((on0) objG3).d();
                        } else {
                            sp spVar2 = objG3 instanceof sp ? (sp) objG3 : null;
                            if (spVar2 != null) {
                                thD = spVar2.cause;
                            }
                        }
                        zlVar.n(thD);
                        if (zD) {
                            break;
                        }
                        return a71.INSTANCE;
                    }
                    break;
                }
                pn0Var2.U((jn0) objG);
                this = pn0Var2;
            }
        }
        return zlVar;
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final CoroutineContext minusKey(CoroutineContext.Key key) {
        return f.c(this, key);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final CoroutineContext plus(CoroutineContext coroutineContext) {
        return f.d(this, coroutineContext);
    }

    @Override // defpackage.fn0
    public final CancellationException q() {
        CancellationException cancellationException;
        Object objG = G();
        if (objG instanceof on0) {
            Throwable thD = ((on0) objG).d();
            if (thD == null) {
                cs.j(this, "Job is still new or active: ");
                return null;
            }
            String strConcat = getClass().getSimpleName().concat(" is cancelling");
            cancellationException = thD instanceof CancellationException ? (CancellationException) thD : null;
            return cancellationException == null ? new gn0(strConcat, thD, this) : cancellationException;
        }
        if (objG instanceof qk0) {
            cs.j(this, "Job is still new or active: ");
            return null;
        }
        if (!(objG instanceof sp)) {
            return new gn0(getClass().getSimpleName().concat(" has completed normally"), null, this);
        }
        Throwable th = ((sp) objG).cause;
        cancellationException = th instanceof CancellationException ? (CancellationException) th : null;
        return cancellationException == null ? new gn0(x(), th, this) : cancellationException;
    }

    public void r(Object obj) {
        p(obj);
    }

    public final Object s(Continuation continuation) throws Throwable {
        Object objG;
        do {
            objG = G();
            if (!(objG instanceof qk0)) {
                if (objG instanceof sp) {
                    throw ((sp) objG).cause;
                }
                return qn0.a(objG);
            }
        } while (V(objG) < 0);
        mn0 mn0Var = new mn0(pl0.v(continuation), this);
        mn0Var.v();
        mn0Var.x(new zi(in0.c(this, true, new wl1(mn0Var)), (byte) 2));
        return mn0Var.u();
    }

    @Override // defpackage.fn0
    public final boolean start() {
        int iV;
        do {
            iV = V(G());
            if (iV == 0) {
                return false;
            }
        } while (iV != 1);
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:18:0x003a A[PHI: r0
  0x003a: PHI (r0v1 java.lang.Object) = (r0v0 java.lang.Object), (r0v10 java.lang.Object) binds: [B:3:0x0008, B:16:0x0036] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:20:0x003e  */
    /* JADX WARN: Code duplicated, block: B:26:0x0058 A[Catch: all -> 0x005f, TRY_LEAVE, TryCatch #0 {, blocks: (B:24:0x0049, B:26:0x0058, B:31:0x0062, B:33:0x006b, B:34:0x006f), top: B:82:0x0049 }] */
    /* JADX WARN: Code duplicated, block: B:31:0x0062 A[Catch: all -> 0x005f, TRY_ENTER, TryCatch #0 {, blocks: (B:24:0x0049, B:26:0x0058, B:31:0x0062, B:33:0x006b, B:34:0x006f), top: B:82:0x0049 }] */
    /* JADX WARN: Code duplicated, block: B:33:0x006b A[Catch: all -> 0x005f, TryCatch #0 {, blocks: (B:24:0x0049, B:26:0x0058, B:31:0x0062, B:33:0x006b, B:34:0x006f), top: B:82:0x0049 }] */
    /* JADX WARN: Code duplicated, block: B:36:0x007e  */
    /* JADX WARN: Code duplicated, block: B:39:0x0082  */
    /* JADX WARN: Code duplicated, block: B:43:0x008e  */
    /* JADX WARN: Code duplicated, block: B:45:0x0092 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:46:0x0094  */
    /* JADX WARN: Code duplicated, block: B:49:0x00a1  */
    /* JADX WARN: Code duplicated, block: B:51:0x00a7  */
    /* JADX WARN: Code duplicated, block: B:52:0x00a9  */
    /* JADX WARN: Code duplicated, block: B:57:0x00c0  */
    /* JADX WARN: Code duplicated, block: B:60:0x00c7 A[LOOP:2: B:53:0x00ae->B:60:0x00c7, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:61:0x00c9  */
    /* JADX WARN: Code duplicated, block: B:63:0x00d7  */
    /* JADX WARN: Code duplicated, block: B:70:0x00e9  */
    /* JADX WARN: Code duplicated, block: B:79:0x00f8 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:80:0x00f9  */
    /* JADX WARN: Code duplicated, block: B:82:0x0049 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:87:0x00be A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:88:0x00e5 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:89:0x0048 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:90:0x00b9 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:91:0x00df A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:93:0x00dc A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:94:0x00dc A[SYNTHETIC] */
    /* JADX WARN: Instruction removed from duplicated block: B:20:0x003e, please report this as an issue */
    public final boolean t(Object obj) throws IllegalAccessException, InvocationTargetException {
        pn0 pn0Var;
        Throwable thA;
        Object objG;
        Throwable thD;
        i02 i02Var;
        Object objX;
        qk0 qk0Var;
        y61 y61VarF;
        on0 on0Var;
        Unsafe unsafe;
        long j;
        Object objX2 = qn0.a;
        if (E()) {
            do {
                Object objG2 = G();
                if (!(objG2 instanceof qk0) || ((objG2 instanceof on0) && ((on0) objG2).f())) {
                    objX2 = qn0.a;
                    break;
                }
                objX2 = X(objG2, new sp(A(obj), false));
            } while (objX2 == qn0.b);
            if (objX2 != qn0.COMPLETING_WAITING_CHILDREN) {
                if (objX2 == qn0.a) {
                    thA = null;
                    loop1: while (true) {
                        objG = this.G();
                        if (objG instanceof on0) {
                            if (objG instanceof qk0) {
                                if (thA == null) {
                                    thA = this.A(obj);
                                }
                                qk0Var = (qk0) objG;
                                if (qk0Var.a()) {
                                    y61VarF = this.F(qk0Var);
                                    if (y61VarF == null) {
                                        pn0Var = this;
                                    } else {
                                        on0Var = new on0(y61VarF, thA);
                                        while (true) {
                                            unsafe = qb.a;
                                            j = b;
                                            pn0Var = this;
                                            if (unsafe.compareAndSwapObject(pn0Var, j, qk0Var, on0Var)) {
                                                pn0Var.Q(y61VarF, thA);
                                                objX = qn0.a;
                                            } else if (unsafe.getObjectVolatile(pn0Var, j) != qk0Var) {
                                                this = pn0Var;
                                            }
                                        }
                                    }
                                    this = pn0Var;
                                } else {
                                    pn0Var = this;
                                    objX = pn0Var.X(objG, new sp(thA, false));
                                    if (objX != qn0.a) {
                                        cs.j(objG, "Cannot happen in ");
                                        return false;
                                    }
                                    if (objX != qn0.b) {
                                        this = pn0Var;
                                    }
                                }
                            } else {
                                pn0Var = this;
                                objX = qn0.c;
                            }
                            objX2 = objX;
                            break;
                        }
                        synchronized (objG) {
                            if (qb.a.getObjectVolatile((on0) objG, on0.b) == qn0.d) {
                                i02Var = qn0.c;
                            } else {
                                boolean zE = ((on0) objG).e();
                                if (thA == null) {
                                    thA = this.A(obj);
                                }
                                ((on0) objG).b(thA);
                                thD = zE ? null : ((on0) objG).d();
                                if (thD != null) {
                                    this.Q(((on0) objG).a, thD);
                                }
                                i02Var = qn0.a;
                            }
                        }
                        pn0Var = this;
                        objX2 = i02Var;
                        break;
                    }
                }
                pn0Var = this;
                if (objX2 != qn0.a && objX2 != qn0.COMPLETING_WAITING_CHILDREN) {
                    if (objX2 == qn0.c) {
                        return false;
                    }
                    pn0Var.p(objX2);
                    return true;
                }
            }
        } else {
            if (objX2 == qn0.a) {
                thA = null;
                loop1: while (true) {
                    objG = this.G();
                    if (objG instanceof on0) {
                        if (objG instanceof qk0) {
                            if (thA == null) {
                                thA = this.A(obj);
                            }
                            qk0Var = (qk0) objG;
                            if (qk0Var.a()) {
                                y61VarF = this.F(qk0Var);
                                if (y61VarF == null) {
                                    pn0Var = this;
                                } else {
                                    on0Var = new on0(y61VarF, thA);
                                    while (true) {
                                        unsafe = qb.a;
                                        j = b;
                                        pn0Var = this;
                                        if (unsafe.compareAndSwapObject(pn0Var, j, qk0Var, on0Var)) {
                                            pn0Var.Q(y61VarF, thA);
                                            objX = qn0.a;
                                        } else if (unsafe.getObjectVolatile(pn0Var, j) != qk0Var) {
                                            this = pn0Var;
                                        }
                                    }
                                }
                                this = pn0Var;
                            } else {
                                pn0Var = this;
                                objX = pn0Var.X(objG, new sp(thA, false));
                                if (objX != qn0.a) {
                                    cs.j(objG, "Cannot happen in ");
                                    return false;
                                }
                                if (objX != qn0.b) {
                                    this = pn0Var;
                                }
                            }
                        } else {
                            pn0Var = this;
                            objX = qn0.c;
                        }
                        objX2 = objX;
                        break;
                    }
                    synchronized (objG) {
                        if (qb.a.getObjectVolatile((on0) objG, on0.b) == qn0.d) {
                            i02Var = qn0.c;
                        } else {
                            boolean zE2 = ((on0) objG).e();
                            if (thA == null) {
                                thA = this.A(obj);
                            }
                            ((on0) objG).b(thA);
                            if (zE2) {
                            }
                            if (thD != null) {
                                this.Q(((on0) objG).a, thD);
                            }
                            i02Var = qn0.a;
                        }
                        pn0Var = this;
                        objX2 = i02Var;
                        break;
                    }
                }
            }
            pn0Var = this;
            if (objX2 != qn0.a) {
                if (objX2 == qn0.c) {
                    return false;
                }
                pn0Var.p(objX2);
                return true;
            }
        }
        return true;
    }

    public final String toString() {
        return (O() + '{' + W(G()) + '}') + '@' + gw.f(this);
    }

    public void u(CancellationException cancellationException) throws IllegalAccessException, InvocationTargetException {
        t(cancellationException);
    }

    public final boolean v(Throwable th) {
        if (L()) {
            return true;
        }
        boolean z = th instanceof CancellationException;
        yl ylVar = (yl) qb.a.getObjectVolatile(this, a);
        if (ylVar == null || ylVar == a71.INSTANCE) {
            return z;
        }
        return ylVar.b(th) || z;
    }

    public String x() {
        return "Job was cancelled";
    }

    public boolean y(Throwable th) {
        if (th instanceof CancellationException) {
            return true;
        }
        return t(th) && D();
    }

    public final void z(qk0 qk0Var, Object obj) throws IllegalAccessException, InvocationTargetException {
        Unsafe unsafe = qb.a;
        long j = a;
        yl ylVar = (yl) unsafe.getObjectVolatile(this, j);
        if (ylVar != null) {
            ylVar.e();
            unsafe.putObjectVolatile(this, j, a71.INSTANCE);
        }
        tp tpVar = null;
        sp spVar = obj instanceof sp ? (sp) obj : null;
        Throwable th = spVar != null ? spVar.cause : null;
        if (qk0Var instanceof jn0) {
            try {
                ((jn0) qk0Var).n(th);
                return;
            } catch (Throwable th2) {
                I(new tp("Exception in completion handler " + qk0Var + " for " + this, th2));
                return;
            }
        }
        y61 y61VarC = qk0Var.c();
        if (y61VarC != null) {
            y61VarC.d(new qs0(1), 1);
            Object objH = y61VarC.h();
            objH.getClass();
            for (vt0 vt0VarI = (vt0) objH; !vt0VarI.equals(y61VarC); vt0VarI = vt0VarI.i()) {
                if (vt0VarI instanceof jn0) {
                    try {
                        ((jn0) vt0VarI).n(th);
                    } catch (Throwable th3) {
                        if (tpVar != null) {
                            e03.a(tpVar, th3);
                        } else {
                            tpVar = new tp("Exception in completion handler " + vt0VarI + " for " + this, th3);
                        }
                    }
                }
            }
            if (tpVar != null) {
                I(tpVar);
            }
        }
    }

    public void S() {
    }

    public void I(tp tpVar) {
        throw tpVar;
    }

    public void R(Object obj) {
    }

    public void p(Object obj) {
    }
}
