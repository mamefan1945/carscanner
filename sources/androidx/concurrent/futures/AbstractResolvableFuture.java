package androidx.concurrent.futures;

import com.google.common.util.concurrent.ListenableFuture;
import defpackage.b2;
import defpackage.d0;
import defpackage.e0;
import defpackage.f0;
import defpackage.g0;
import defpackage.h0;
import defpackage.i0;
import defpackage.j0;
import defpackage.y23;
import java.util.concurrent.CancellationException;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.Executor;
import java.util.concurrent.Future;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import java.util.concurrent.locks.LockSupport;
import java.util.logging.Level;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class AbstractResolvableFuture<V> implements ListenableFuture<V> {
    public static final boolean d = Boolean.parseBoolean(System.getProperty("guava.concurrent.generate_cancellation_cause", "false"));
    public static final Logger e = Logger.getLogger(AbstractResolvableFuture.class.getName());
    public static final y23 f;
    public static final Object g;
    public volatile Object a;
    public volatile f0 b;
    public volatile j0 c;

    static {
        y23 i0Var;
        try {
            i0Var = new g0(AtomicReferenceFieldUpdater.newUpdater(j0.class, Thread.class, "a"), AtomicReferenceFieldUpdater.newUpdater(j0.class, j0.class, "b"), AtomicReferenceFieldUpdater.newUpdater(AbstractResolvableFuture.class, j0.class, "c"), AtomicReferenceFieldUpdater.newUpdater(AbstractResolvableFuture.class, f0.class, "b"), AtomicReferenceFieldUpdater.newUpdater(AbstractResolvableFuture.class, Object.class, "a"));
            th = null;
        } catch (Throwable th) {
            th = th;
            i0Var = new i0();
        }
        f = i0Var;
        if (th != null) {
            e.log(Level.SEVERE, "SafeAtomicHelper is broken!", th);
        }
        g = new Object();
    }

    public static void c(AbstractResolvableFuture abstractResolvableFuture) {
        f0 f0Var;
        f0 f0Var2;
        f0 f0Var3 = null;
        while (true) {
            j0 j0Var = abstractResolvableFuture.c;
            if (f.d(abstractResolvableFuture, j0Var, j0.c)) {
                while (j0Var != null) {
                    Thread thread = j0Var.a;
                    if (thread != null) {
                        j0Var.a = null;
                        LockSupport.unpark(thread);
                    }
                    j0Var = j0Var.b;
                }
                abstractResolvableFuture.afterDone();
                do {
                    f0Var = abstractResolvableFuture.b;
                } while (!f.b(abstractResolvableFuture, f0Var, f0.d));
                while (true) {
                    f0Var2 = f0Var3;
                    f0Var3 = f0Var;
                    if (f0Var3 == null) {
                        break;
                    }
                    f0Var = f0Var3.c;
                    f0Var3.c = f0Var2;
                }
                while (f0Var2 != null) {
                    f0Var3 = f0Var2.c;
                    Runnable runnable = f0Var2.a;
                    if (runnable instanceof h0) {
                        h0 h0Var = (h0) runnable;
                        abstractResolvableFuture = h0Var.a;
                        if (abstractResolvableFuture.a == h0Var) {
                            if (f.c(abstractResolvableFuture, h0Var, f(h0Var.b))) {
                            }
                        } else {
                            continue;
                        }
                    } else {
                        d(runnable, f0Var2.b);
                    }
                    f0Var2 = f0Var3;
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
        if (obj instanceof d0) {
            Throwable th = ((d0) obj).b;
            CancellationException cancellationException = new CancellationException("Task was cancelled.");
            cancellationException.initCause(th);
            throw cancellationException;
        }
        if (obj instanceof e0) {
            throw new ExecutionException(((e0) obj).a);
        }
        if (obj == g) {
            return null;
        }
        return obj;
    }

    public static Object f(ListenableFuture listenableFuture) {
        if (listenableFuture instanceof AbstractResolvableFuture) {
            Object obj = ((AbstractResolvableFuture) listenableFuture).a;
            if (!(obj instanceof d0)) {
                return obj;
            }
            d0 d0Var = (d0) obj;
            if (d0Var.a) {
                return d0Var.b != null ? new d0(d0Var.b, false) : d0.d;
            }
            return obj;
        }
        boolean zIsCancelled = listenableFuture.isCancelled();
        if ((!d) && zIsCancelled) {
            return d0.d;
        }
        try {
            Object objG = g(listenableFuture);
            return objG == null ? g : objG;
        } catch (CancellationException e2) {
            if (zIsCancelled) {
                return new d0(e2, false);
            }
            return new e0(new IllegalArgumentException("get() threw CancellationException, despite reporting isCancelled() == false: " + listenableFuture, e2));
        } catch (ExecutionException e3) {
            return new e0(e3.getCause());
        } catch (Throwable th) {
            return new e0(th);
        }
    }

    public static Object g(Future future) {
        Object obj;
        boolean z = false;
        while (true) {
            try {
                obj = future.get();
                break;
            } catch (InterruptedException unused) {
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
        return obj;
    }

    @Override // com.google.common.util.concurrent.ListenableFuture
    public final void addListener(Runnable runnable, Executor executor) {
        runnable.getClass();
        executor.getClass();
        f0 f0Var = this.b;
        f0 f0Var2 = f0.d;
        if (f0Var != f0Var2) {
            f0 f0Var3 = new f0(runnable, executor);
            do {
                f0Var3.c = f0Var;
                if (f.b(this, f0Var, f0Var3)) {
                    return;
                } else {
                    f0Var = this.b;
                }
            } while (f0Var != f0Var2);
        }
        d(runnable, executor);
    }

    public final void b(StringBuilder sb) {
        try {
            Object objG = g(this);
            sb.append("SUCCESS, result=[");
            sb.append(objG == this ? "this future" : String.valueOf(objG));
            sb.append("]");
        } catch (CancellationException unused) {
            sb.append("CANCELLED");
        } catch (RuntimeException e2) {
            sb.append("UNKNOWN, cause=[");
            sb.append(e2.getClass());
            sb.append(" thrown from get()]");
        } catch (ExecutionException e3) {
            sb.append("FAILURE, cause=[");
            sb.append(e3.getCause());
            sb.append("]");
        }
    }

    @Override // java.util.concurrent.Future
    public final boolean cancel(boolean z) {
        d0 d0Var;
        Object obj = this.a;
        if (!(obj == null) && !(obj instanceof h0)) {
            return false;
        }
        if (d) {
            d0Var = new d0(new CancellationException("Future.cancel() was called."), z);
        } else {
            d0Var = z ? d0.c : d0.d;
        }
        boolean z2 = false;
        while (true) {
            if (f.c(this, obj, d0Var)) {
                if (z) {
                    this.interruptTask();
                }
                c(this);
                if (obj instanceof h0) {
                    ListenableFuture listenableFuture = ((h0) obj).b;
                    if (listenableFuture instanceof AbstractResolvableFuture) {
                        this = (AbstractResolvableFuture) listenableFuture;
                        obj = this.a;
                        if ((obj == null) | (obj instanceof h0)) {
                            z2 = true;
                        }
                    } else {
                        listenableFuture.cancel(z);
                    }
                }
                return true;
            }
            obj = this.a;
            if (!(obj instanceof h0)) {
                return z2;
            }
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
        throw new UnsupportedOperationException("Method not decompiled: androidx.concurrent.futures.AbstractResolvableFuture.get(long, java.util.concurrent.TimeUnit):java.lang.Object");
    }

    public final void h(j0 j0Var) {
        j0Var.a = null;
        while (true) {
            j0 j0Var2 = this.c;
            if (j0Var2 == j0.c) {
                return;
            }
            j0 j0Var3 = null;
            while (j0Var2 != null) {
                j0 j0Var4 = j0Var2.b;
                if (j0Var2.a != null) {
                    j0Var3 = j0Var2;
                } else if (j0Var3 != null) {
                    j0Var3.b = j0Var4;
                    if (j0Var3.a == null) {
                    }
                } else if (!f.d(this, j0Var2, j0Var4)) {
                }
                j0Var2 = j0Var4;
            }
            return;
        }
    }

    @Override // java.util.concurrent.Future
    public final boolean isCancelled() {
        return this.a instanceof d0;
    }

    @Override // java.util.concurrent.Future
    public final boolean isDone() {
        Object obj = this.a;
        return (!(obj instanceof h0)) & (obj != null);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public String pendingToString() {
        Object obj = this.a;
        if (obj instanceof h0) {
            StringBuilder sb = new StringBuilder("setFuture=[");
            ListenableFuture listenableFuture = ((h0) obj).b;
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
        if (!f.c(this, null, new e0(th))) {
            return false;
        }
        c(this);
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:23:0x0048  */
    public boolean setFuture(ListenableFuture<? extends V> listenableFuture) {
        e0 e0Var;
        listenableFuture.getClass();
        Object obj = this.a;
        if (obj != null) {
            if (obj instanceof d0) {
                listenableFuture.cancel(((d0) obj).a);
            }
        } else if (listenableFuture.isDone()) {
            if (f.c(this, null, f(listenableFuture))) {
                c(this);
                return true;
            }
        } else {
            h0 h0Var = new h0(this, listenableFuture);
            if (f.c(this, null, h0Var)) {
                try {
                    listenableFuture.addListener(h0Var, DirectExecutor.INSTANCE);
                    return true;
                } catch (Throwable th) {
                    try {
                        e0Var = new e0(th);
                    } catch (Throwable unused) {
                        e0Var = e0.b;
                    }
                    f.c(this, h0Var, e0Var);
                    return true;
                }
            }
            obj = this.a;
            if (obj instanceof d0) {
                listenableFuture.cancel(((d0) obj).a);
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
        return (obj instanceof d0) && ((d0) obj).a;
    }

    public void afterDone() {
    }

    public void interruptTask() {
    }

    @Override // java.util.concurrent.Future
    public final V get() throws InterruptedException {
        Object obj;
        j0 j0Var = j0.c;
        if (!Thread.interrupted()) {
            Object obj2 = this.a;
            if ((obj2 != null) & (!(obj2 instanceof h0))) {
                return (V) e(obj2);
            }
            j0 j0Var2 = this.c;
            if (j0Var2 != j0Var) {
                j0 j0Var3 = new j0();
                do {
                    y23 y23Var = f;
                    y23Var.n(j0Var3, j0Var2);
                    if (y23Var.d(this, j0Var2, j0Var3)) {
                        do {
                            LockSupport.park(this);
                            if (!Thread.interrupted()) {
                                obj = this.a;
                            } else {
                                h(j0Var3);
                                throw new InterruptedException();
                            }
                        } while (!((obj != null) & (!(obj instanceof h0))));
                        return (V) e(obj);
                    }
                    j0Var2 = this.c;
                } while (j0Var2 != j0Var);
            }
            return (V) e(this.a);
        }
        throw new InterruptedException();
    }
}
