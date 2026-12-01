package androidx.work.impl.utils.futures;

import com.google.common.util.concurrent.ListenableFuture;
import defpackage.b2;
import defpackage.dz;
import defpackage.m;
import defpackage.o;
import defpackage.p;
import defpackage.px2;
import defpackage.q;
import defpackage.r;
import defpackage.s;
import defpackage.t;
import java.util.concurrent.CancellationException;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.Executor;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import java.util.concurrent.locks.LockSupport;
import java.util.logging.Level;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class AbstractFuture<V> implements ListenableFuture<V> {
    public static final boolean d = Boolean.parseBoolean(System.getProperty("guava.concurrent.generate_cancellation_cause", "false"));
    public static final Logger e = Logger.getLogger(AbstractFuture.class.getName());
    public static final px2 f;
    public static final Object g;
    public volatile Object a;
    public volatile p b;
    public volatile t c;

    static {
        px2 sVar;
        try {
            sVar = new q(AtomicReferenceFieldUpdater.newUpdater(t.class, Thread.class, "a"), AtomicReferenceFieldUpdater.newUpdater(t.class, t.class, "b"), AtomicReferenceFieldUpdater.newUpdater(AbstractFuture.class, t.class, "c"), AtomicReferenceFieldUpdater.newUpdater(AbstractFuture.class, p.class, "b"), AtomicReferenceFieldUpdater.newUpdater(AbstractFuture.class, Object.class, "a"));
            th = null;
        } catch (Throwable th) {
            th = th;
            sVar = new s();
        }
        f = sVar;
        if (th != null) {
            e.log(Level.SEVERE, "SafeAtomicHelper is broken!", th);
        }
        g = new Object();
    }

    public static void c(AbstractFuture abstractFuture) {
        p pVar;
        p pVar2;
        p pVar3 = null;
        while (true) {
            t tVar = abstractFuture.c;
            if (f.d(abstractFuture, tVar, t.c)) {
                while (tVar != null) {
                    Thread thread = tVar.a;
                    if (thread != null) {
                        tVar.a = null;
                        LockSupport.unpark(thread);
                    }
                    tVar = tVar.b;
                }
                abstractFuture.afterDone();
                do {
                    pVar = abstractFuture.b;
                } while (!f.b(abstractFuture, pVar, p.d));
                while (true) {
                    pVar2 = pVar3;
                    pVar3 = pVar;
                    if (pVar3 == null) {
                        break;
                    }
                    pVar = pVar3.c;
                    pVar3.c = pVar2;
                }
                while (pVar2 != null) {
                    pVar3 = pVar2.c;
                    Runnable runnable = pVar2.a;
                    if (runnable instanceof r) {
                        r rVar = (r) runnable;
                        abstractFuture = rVar.a;
                        if (abstractFuture.a == rVar) {
                            if (f.c(abstractFuture, rVar, f(rVar.b))) {
                            }
                        } else {
                            continue;
                        }
                    } else {
                        d(runnable, pVar2.b);
                    }
                    pVar2 = pVar3;
                }
                return;
            }
        }
    }

    public static void d(Runnable runnable, Executor executor) {
        try {
            executor.execute(runnable);
        } catch (RuntimeException e2) {
            e.log(Level.SEVERE, "RuntimeException while executing runnable " + runnable + " with executor " + executor, (Throwable) e2);
        }
    }

    public static Object e(Object obj) throws ExecutionException {
        if (obj instanceof m) {
            Throwable th = ((m) obj).b;
            CancellationException cancellationException = new CancellationException("Task was cancelled.");
            cancellationException.initCause(th);
            throw cancellationException;
        }
        if (obj instanceof o) {
            throw new ExecutionException(((o) obj).a);
        }
        if (obj == g) {
            return null;
        }
        return obj;
    }

    public static Object f(ListenableFuture listenableFuture) {
        V v;
        if (listenableFuture instanceof AbstractFuture) {
            Object obj = ((AbstractFuture) listenableFuture).a;
            if (!(obj instanceof m)) {
                return obj;
            }
            m mVar = (m) obj;
            if (mVar.a) {
                return mVar.b != null ? new m(mVar.b, false) : m.d;
            }
            return obj;
        }
        boolean zIsCancelled = listenableFuture.isCancelled();
        boolean z = true;
        if ((!d) && zIsCancelled) {
            return m.d;
        }
        boolean z2 = false;
        while (true) {
            try {
                try {
                    v = listenableFuture.get();
                    break;
                } catch (CancellationException e2) {
                    if (zIsCancelled) {
                        return new m(e2, false);
                    }
                    return new o(new IllegalArgumentException("get() threw CancellationException, despite reporting isCancelled() == false: " + listenableFuture, e2));
                } catch (ExecutionException e3) {
                    return new o(e3.getCause());
                } catch (Throwable th) {
                    return new o(th);
                }
            } catch (InterruptedException unused) {
                z2 = z;
            } catch (Throwable th2) {
                if (z2) {
                    Thread.currentThread().interrupt();
                }
                throw th2;
            }
        }
        if (z2) {
            Thread.currentThread().interrupt();
        }
        return v == null ? g : v;
    }

    @Override // com.google.common.util.concurrent.ListenableFuture
    public final void addListener(Runnable runnable, Executor executor) {
        runnable.getClass();
        executor.getClass();
        p pVar = this.b;
        p pVar2 = p.d;
        if (pVar != pVar2) {
            p pVar3 = new p(runnable, executor);
            do {
                pVar3.c = pVar;
                if (f.b(this, pVar, pVar3)) {
                    return;
                } else {
                    pVar = this.b;
                }
            } while (pVar != pVar2);
        }
        d(runnable, executor);
    }

    public final void b(StringBuilder sb) {
        V v;
        boolean z = false;
        while (true) {
            try {
                try {
                    v = get();
                    break;
                } catch (CancellationException unused) {
                    sb.append("CANCELLED");
                    return;
                } catch (RuntimeException e2) {
                    sb.append("UNKNOWN, cause=[");
                    sb.append(e2.getClass());
                    sb.append(" thrown from get()]");
                    return;
                } catch (ExecutionException e3) {
                    sb.append("FAILURE, cause=[");
                    sb.append(e3.getCause());
                    sb.append("]");
                    return;
                }
            } catch (InterruptedException unused2) {
                z = true;
            } catch (Throwable th) {
                if (z) {
                    Thread.currentThread().interrupt();
                }
                throw th;
            }
        }
        if (z) {
            Thread.currentThread().interrupt();
        }
        sb.append("SUCCESS, result=[");
        sb.append(v == this ? "this future" : String.valueOf(v));
        sb.append("]");
    }

    @Override // java.util.concurrent.Future
    public final boolean cancel(boolean z) {
        m mVar;
        Object obj = this.a;
        if (!(obj == null) && !(obj instanceof r)) {
            return false;
        }
        if (d) {
            mVar = new m(new CancellationException("Future.cancel() was called."), z);
        } else {
            mVar = z ? m.c : m.d;
        }
        boolean z2 = false;
        while (true) {
            if (f.c(this, obj, mVar)) {
                if (z) {
                    this.interruptTask();
                }
                c(this);
                if (obj instanceof r) {
                    ListenableFuture listenableFuture = ((r) obj).b;
                    if (listenableFuture instanceof AbstractFuture) {
                        this = (AbstractFuture) listenableFuture;
                        obj = this.a;
                        if ((obj == null) | (obj instanceof r)) {
                            z2 = true;
                        }
                    } else {
                        listenableFuture.cancel(z);
                    }
                }
                return true;
            }
            obj = this.a;
            if (!(obj instanceof r)) {
                return z2;
            }
        }
    }

    public final void g(t tVar) {
        tVar.a = null;
        while (true) {
            t tVar2 = this.c;
            if (tVar2 == t.c) {
                return;
            }
            t tVar3 = null;
            while (tVar2 != null) {
                t tVar4 = tVar2.b;
                if (tVar2.a != null) {
                    tVar3 = tVar2;
                } else if (tVar3 != null) {
                    tVar3.b = tVar4;
                    if (tVar3.a == null) {
                    }
                } else if (!f.d(this, tVar2, tVar4)) {
                }
                tVar2 = tVar4;
            }
            return;
        }
    }

    /* JADX WARN: Code duplicated, block: B:47:0x0096  */
    /* JADX WARN: Code duplicated, block: B:49:0x009a  */
    /* JADX WARN: Code duplicated, block: B:50:0x009d  */
    /* JADX WARN: Code duplicated, block: B:55:0x00aa  */
    /* JADX WARN: Code duplicated, block: B:57:0x00b0 A[EDGE_INSN: B:57:0x00b0->B:36:0x0078 BREAK  A[LOOP:0: B:21:0x0043->B:87:?]] */
    /* JADX WARN: Code duplicated, block: B:60:0x00bd  */
    /* JADX WARN: Code duplicated, block: B:62:0x00ef  */
    /* JADX WARN: Code duplicated, block: B:64:0x0105  */
    /* JADX WARN: Code duplicated, block: B:68:0x010d  */
    /* JADX WARN: Code duplicated, block: B:70:0x0111  */
    /* JADX WARN: Code duplicated, block: B:72:0x0125  */
    /* JADX WARN: Code duplicated, block: B:75:0x0131  */
    /* JADX WARN: Code duplicated, block: B:79:0x014e  */
    /* JADX WARN: Code duplicated, block: B:81:0x015a  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:57:0x00b0 -> B:36:0x0078). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions stack size limit reached
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    @Override // java.util.concurrent.Future
    public final V get(long r19, java.util.concurrent.TimeUnit r21) {
        /*
            Method dump skipped, instruction units count: 364
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.work.impl.utils.futures.AbstractFuture.get(long, java.util.concurrent.TimeUnit):java.lang.Object");
    }

    @Override // java.util.concurrent.Future
    public final boolean isCancelled() {
        return this.a instanceof m;
    }

    @Override // java.util.concurrent.Future
    public final boolean isDone() {
        Object obj = this.a;
        return (!(obj instanceof r)) & (obj != null);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public String pendingToString() {
        Object obj = this.a;
        if (obj instanceof r) {
            StringBuilder sb = new StringBuilder("setFuture=[");
            ListenableFuture listenableFuture = ((r) obj).b;
            return b2.s(sb, listenableFuture == this ? "this future" : String.valueOf(listenableFuture), "]");
        }
        if (!(this instanceof ScheduledFuture)) {
            return null;
        }
        return "remaining delay=[" + ((ScheduledFuture) this).getDelay(TimeUnit.MILLISECONDS) + " ms]";
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public boolean set(V v) {
        if (v == null) {
            v = (V) g;
        }
        if (!f.c(this, null, v)) {
            return false;
        }
        c(this);
        return true;
    }

    public boolean setException(Throwable th) {
        th.getClass();
        if (!f.c(this, null, new o(th))) {
            return false;
        }
        c(this);
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:23:0x0048  */
    public boolean setFuture(ListenableFuture<? extends V> listenableFuture) {
        o oVar;
        listenableFuture.getClass();
        Object obj = this.a;
        if (obj != null) {
            if (obj instanceof m) {
                listenableFuture.cancel(((m) obj).a);
            }
        } else if (listenableFuture.isDone()) {
            if (f.c(this, null, f(listenableFuture))) {
                c(this);
                return true;
            }
        } else {
            r rVar = new r(this, listenableFuture);
            if (f.c(this, null, rVar)) {
                try {
                    listenableFuture.addListener(rVar, dz.INSTANCE);
                    return true;
                } catch (Throwable th) {
                    try {
                        oVar = new o(th);
                    } catch (Throwable unused) {
                        oVar = o.b;
                    }
                    f.c(this, rVar, oVar);
                    return true;
                }
            }
            obj = this.a;
            if (obj instanceof m) {
                listenableFuture.cancel(((m) obj).a);
            }
        }
        return false;
    }

    public final String toString() {
        String strPendingToString;
        StringBuilder sb = new StringBuilder();
        sb.append(super.toString());
        sb.append("[status=");
        if (isCancelled()) {
            sb.append("CANCELLED");
        } else if (isDone()) {
            b(sb);
        } else {
            try {
                strPendingToString = pendingToString();
            } catch (RuntimeException e2) {
                strPendingToString = "Exception thrown from implementation: " + e2.getClass();
            }
            if (strPendingToString != null && !strPendingToString.isEmpty()) {
                sb.append("PENDING, info=[");
                sb.append(strPendingToString);
                sb.append("]");
            } else if (isDone()) {
                b(sb);
            } else {
                sb.append("PENDING");
            }
        }
        sb.append("]");
        return sb.toString();
    }

    public final boolean wasInterrupted() {
        Object obj = this.a;
        return (obj instanceof m) && ((m) obj).a;
    }

    public void afterDone() {
    }

    public void interruptTask() {
    }

    @Override // java.util.concurrent.Future
    public final V get() throws InterruptedException {
        Object obj;
        t tVar = t.c;
        if (!Thread.interrupted()) {
            Object obj2 = this.a;
            if ((obj2 != null) & (!(obj2 instanceof r))) {
                return (V) e(obj2);
            }
            t tVar2 = this.c;
            if (tVar2 != tVar) {
                t tVar3 = new t();
                do {
                    px2 px2Var = f;
                    px2Var.m(tVar3, tVar2);
                    if (px2Var.d(this, tVar2, tVar3)) {
                        do {
                            LockSupport.park(this);
                            if (!Thread.interrupted()) {
                                obj = this.a;
                            } else {
                                g(tVar3);
                                throw new InterruptedException();
                            }
                        } while (!((obj != null) & (!(obj instanceof r))));
                        return (V) e(obj);
                    }
                    tVar2 = this.c;
                } while (tVar2 != tVar);
            }
            return (V) e(this.a);
        }
        throw new InterruptedException();
    }
}
