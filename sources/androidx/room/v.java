package androidx.room;

import androidx.lifecycle.LiveData;
import androidx.room.util.DBUtil;
import defpackage.d72;
import defpackage.g9;
import defpackage.im0;
import defpackage.my1;
import defpackage.oh;
import defpackage.om1;
import defpackage.pm1;
import defpackage.qm1;
import defpackage.qt;
import defpackage.ss;
import defpackage.w82;
import java.util.Set;
import java.util.concurrent.atomic.AtomicBoolean;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class v extends LiveData {
    public final RoomDatabase l;
    public final g9 m;
    public final boolean n;
    public final u o;
    public final AtomicBoolean p = new AtomicBoolean(true);
    public final AtomicBoolean q = new AtomicBoolean(false);
    public final AtomicBoolean r = new AtomicBoolean(false);
    public final CoroutineContext s;

    public v(RoomDatabase roomDatabase, g9 g9Var, boolean z, String[] strArr) {
        CoroutineContext queryContext;
        this.l = roomDatabase;
        this.m = g9Var;
        this.n = z;
        this.o = new u(strArr, this);
        if (!roomDatabase.inCompatibilityMode()) {
            queryContext = kotlin.coroutines.h.INSTANCE;
        } else if (z) {
            queryContext = roomDatabase.c;
            if (queryContext == null) {
                im0.v("transactionContext");
                throw null;
            }
        } else {
            queryContext = roomDatabase.getQueryContext();
        }
        this.s = queryContext;
    }

    /* JADX WARN: Code duplicated, block: B:25:0x0058  */
    /* JADX WARN: Code duplicated, block: B:28:0x0060 A[Catch: all -> 0x0032, Exception -> 0x0034, TRY_ENTER, TRY_LEAVE, TryCatch #1 {Exception -> 0x0034, blocks: (B:12:0x002b, B:28:0x0060), top: B:46:0x002b, outer: #0 }] */
    /* JADX WARN: Code duplicated, block: B:31:0x0074 A[LOOP:0: B:26:0x005a->B:31:0x0074, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:35:0x0081 A[Catch: all -> 0x0032, TRY_LEAVE, TryCatch #0 {all -> 0x0032, blocks: (B:12:0x002b, B:26:0x005a, B:28:0x0060, B:35:0x0081, B:32:0x0077, B:33:0x007e), top: B:45:0x0025, inners: #1 }] */
    /* JADX WARN: Code duplicated, block: B:39:0x008c  */
    /* JADX WARN: Code duplicated, block: B:41:0x008f  */
    /* JADX WARN: Code duplicated, block: B:49:0x0073 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:25:0x0058 -> B:26:0x005a). Please report as a decompilation issue!!! */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:39:0x008c -> B:40:0x008d). Please report as a decompilation issue!!! */
    public final Object d(ss ssVar) {
        qm1 qm1Var;
        boolean z;
        Object obj;
        Object objPerformSuspending;
        if (ssVar instanceof qm1) {
            qm1Var = (qm1) ssVar;
            int i = qm1Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                qm1Var.g = i - Integer.MIN_VALUE;
            } else {
                qm1Var = new qm1(this, ssVar);
            }
        } else {
            qm1Var = new qm1(this, ssVar);
        }
        Object obj2 = qm1Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = qm1Var.g;
        AtomicBoolean atomicBoolean = this.p;
        AtomicBoolean atomicBoolean2 = this.q;
        try {
            if (i2 == 0) {
                d72.y(obj2);
                if (this.r.compareAndSet(false, true)) {
                    this.l.getInvalidationTracker().addWeakObserver(this.o);
                }
                if (atomicBoolean2.compareAndSet(false, true)) {
                    obj = null;
                    z = false;
                    while (atomicBoolean.compareAndSet(true, false)) {
                        qm1Var.d = true;
                        qm1Var.g = 1;
                        om1 om1Var = (om1) this;
                        objPerformSuspending = DBUtil.performSuspending(om1Var.l, true, om1Var.n, om1Var.t, qm1Var);
                        if (objPerformSuspending == qtVar) {
                            return qtVar;
                        }
                        obj = objPerformSuspending;
                        z = true;
                    }
                    if (z) {
                        postValue(obj);
                    }
                    atomicBoolean2.set(false);
                } else {
                    z = false;
                }
                if (z) {
                }
                return w82.INSTANCE;
            }
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            boolean z2 = qm1Var.d;
            try {
                d72.y(obj2);
                obj = obj2;
                z = z2;
                while (atomicBoolean.compareAndSet(true, false)) {
                    qm1Var.d = true;
                    qm1Var.g = 1;
                    om1 om1Var2 = (om1) this;
                    objPerformSuspending = DBUtil.performSuspending(om1Var2.l, true, om1Var2.n, om1Var2.t, qm1Var);
                    if (objPerformSuspending == qtVar) {
                        return qtVar;
                    }
                    obj = objPerformSuspending;
                    z = true;
                }
                if (z) {
                    postValue(obj);
                }
                atomicBoolean2.set(false);
                if (z || !atomicBoolean.get()) {
                    return w82.INSTANCE;
                }
                if (atomicBoolean2.compareAndSet(false, true)) {
                    obj = null;
                    z = false;
                    while (atomicBoolean.compareAndSet(true, false)) {
                        qm1Var.d = true;
                        qm1Var.g = 1;
                        om1 om1Var3 = (om1) this;
                        objPerformSuspending = DBUtil.performSuspending(om1Var3.l, true, om1Var3.n, om1Var3.t, qm1Var);
                        if (objPerformSuspending == qtVar) {
                            return qtVar;
                        }
                        obj = objPerformSuspending;
                        z = true;
                    }
                    if (z) {
                        postValue(obj);
                    }
                    atomicBoolean2.set(false);
                } else {
                    z = false;
                }
                if (z) {
                }
                return w82.INSTANCE;
            } catch (Exception e) {
                throw new RuntimeException("Exception while computing database live data.", e);
            }
        } catch (Throwable th) {
            atomicBoolean2.set(false);
            throw th;
        }
    }

    @Override // androidx.lifecycle.LiveData
    public final void onActive() {
        super.onActive();
        g9 g9Var = this.m;
        g9Var.getClass();
        ((Set) g9Var.c).add(this);
        oh.a(this.l.getCoroutineScope(), this.s, null, new pm1(this, null, (byte) 1), 2);
    }

    @Override // androidx.lifecycle.LiveData
    public final void onInactive() {
        super.onInactive();
        g9 g9Var = this.m;
        g9Var.getClass();
        ((Set) g9Var.c).remove(this);
    }
}
