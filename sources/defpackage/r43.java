package defpackage;

import java.util.Objects;
import java.util.concurrent.CancellationException;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.Executor;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.locks.LockSupport;
import java.util.logging.Level;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r43 extends p13 implements t33 {
    public t33 h;
    public ScheduledFuture i;

    public static Object d(Object obj) throws ExecutionException {
        if (obj instanceof a13) {
            Throwable th = ((a13) obj).b;
            CancellationException cancellationException = new CancellationException("Task was cancelled.");
            cancellationException.initCause(th);
            throw cancellationException;
        }
        if (obj instanceof d13) {
            throw new ExecutionException(((d13) obj).a);
        }
        if (obj == p13.d) {
            return null;
        }
        return obj;
    }

    public static boolean f(Object obj) {
        return !(obj instanceof b13);
    }

    public static Object g(t33 t33Var) {
        Object obj;
        Throwable thC;
        if (t33Var instanceof r43) {
            Object a13Var = ((r43) t33Var).a;
            if (a13Var instanceof a13) {
                a13 a13Var2 = (a13) a13Var;
                if (a13Var2.a) {
                    Throwable th = a13Var2.b;
                    a13Var = th != null ? new a13(th, false) : a13.d;
                }
            }
            Objects.requireNonNull(a13Var);
            return a13Var;
        }
        if ((t33Var instanceof p13) && (thC = ((p13) t33Var).c()) != null) {
            return new d13(thC);
        }
        boolean zIsCancelled = t33Var.isCancelled();
        boolean z = true;
        if ((!p13.f) && zIsCancelled) {
            a13 a13Var3 = a13.d;
            Objects.requireNonNull(a13Var3);
            return a13Var3;
        }
        boolean z2 = false;
        while (true) {
            try {
                try {
                    try {
                        obj = t33Var.get();
                        break;
                    } catch (Error | Exception e) {
                        e = e;
                        return new d13(e);
                    } catch (CancellationException e2) {
                        return !zIsCancelled ? new d13(new IllegalArgumentException("get() threw CancellationException, despite reporting isCancelled() == false: ".concat(String.valueOf(t33Var)), e2)) : new a13(e2, false);
                    } catch (ExecutionException e3) {
                        return zIsCancelled ? new a13(new IllegalArgumentException("get() did not throw CancellationException, despite reporting isCancelled() == true: ".concat(String.valueOf(t33Var)), e3), false) : new d13(e3.getCause());
                    }
                } catch (InterruptedException unused) {
                    z2 = z;
                } catch (Throwable th2) {
                    if (z2) {
                        Thread.currentThread().interrupt();
                    }
                    throw th2;
                }
            } catch (Error e4) {
                e = e4;
                return new d13(e);
            }
        }
        if (z2) {
            Thread.currentThread().interrupt();
        }
        if (zIsCancelled) {
            return new a13(new IllegalArgumentException("get() did not throw CancellationException, despite reporting isCancelled() == true: ".concat(String.valueOf(t33Var))), false);
        }
        return obj == null ? p13.d : obj;
    }

    public static void i(r43 r43Var) {
        e13 e13Var = null;
        while (true) {
            r43Var.getClass();
            for (m13 m13VarU = p13.g.u(r43Var); m13VarU != null; m13VarU = m13VarU.b) {
                Thread thread = m13VarU.a;
                if (thread != null) {
                    m13VarU.a = null;
                    LockSupport.unpark(thread);
                }
            }
            t33 t33Var = r43Var.h;
            if ((r43Var.a instanceof a13) & (t33Var != null)) {
                Object obj = r43Var.a;
                t33Var.cancel((obj instanceof a13) && ((a13) obj).a);
            }
            ScheduledFuture scheduledFuture = r43Var.i;
            if (scheduledFuture != null) {
                scheduledFuture.cancel(false);
            }
            r43Var.h = null;
            r43Var.i = null;
            e13 e13Var2 = e13Var;
            e13 e13VarS = p13.g.s(r43Var);
            e13 e13Var3 = e13Var2;
            while (e13VarS != null) {
                e13 e13Var4 = e13VarS.c;
                e13VarS.c = e13Var3;
                e13Var3 = e13VarS;
                e13VarS = e13Var4;
            }
            while (e13Var3 != null) {
                Runnable runnable = e13Var3.a;
                e13 e13Var5 = e13Var3.c;
                Objects.requireNonNull(runnable);
                if (runnable instanceof b13) {
                    b13 b13Var = (b13) runnable;
                    r43Var = b13Var.a;
                    if (r43Var.a != b13Var) {
                        continue;
                    } else if (p13.g.z(r43Var, b13Var, g(b13Var.b))) {
                        e13Var = e13Var5;
                    }
                } else {
                    Executor executor = e13Var3.b;
                    Objects.requireNonNull(executor);
                    j(runnable, executor);
                }
                e13Var3 = e13Var5;
            }
            return;
        }
    }

    public static void j(Runnable runnable, Executor executor) {
        try {
            executor.execute(runnable);
        } catch (Exception e) {
            p13.e.a().logp(Level.SEVERE, "com.google.common.util.concurrent.AbstractFuture", "executeListener", "RuntimeException while executing runnable " + String.valueOf(runnable) + " with executor " + String.valueOf(executor), (Throwable) e);
        }
    }

    @Override // defpackage.t33
    public final void a(Runnable runnable, Executor executor) {
        e13 e13Var;
        e13 e13Var2 = e13.d;
        if (executor == null) {
            cs.h("Executor was null.");
            return;
        }
        if (!isDone() && (e13Var = this.b) != e13Var2) {
            e13 e13Var3 = new e13(runnable, executor);
            do {
                e13Var3.c = e13Var;
                if (p13.g.y(this, e13Var, e13Var3)) {
                    return;
                } else {
                    e13Var = this.b;
                }
            } while (e13Var != e13Var2);
        }
        j(runnable, executor);
    }

    @Override // defpackage.p13
    public final Throwable c() {
        if (!(this instanceof r43)) {
            return null;
        }
        Object obj = this.a;
        if (obj instanceof d13) {
            return ((d13) obj).a;
        }
        return null;
    }

    @Override // java.util.concurrent.Future
    public final boolean cancel(boolean z) {
        a13 a13Var;
        Object obj = this.a;
        if (!(obj instanceof b13) && !(obj == null)) {
            return false;
        }
        if (p13.f) {
            a13Var = new a13(new CancellationException("Future.cancel() was called."), z);
        } else {
            a13Var = z ? a13.c : a13.d;
            Objects.requireNonNull(a13Var);
        }
        boolean z2 = false;
        while (true) {
            if (p13.g.z(this, obj, a13Var)) {
                i(this);
                if (obj instanceof b13) {
                    t33 t33Var = ((b13) obj).b;
                    if (t33Var instanceof r43) {
                        this = (r43) t33Var;
                        obj = this.a;
                        if ((obj == null) | (obj instanceof b13)) {
                            z2 = true;
                        }
                    } else {
                        t33Var.cancel(z);
                    }
                }
                return true;
            }
            obj = this.a;
            if (f(obj)) {
                return z2;
            }
        }
    }

    public final String e() {
        t33 t33Var = this.h;
        ScheduledFuture scheduledFuture = this.i;
        if (t33Var == null) {
            return null;
        }
        String strQ = b2.q("inputFuture=[", t33Var.toString(), "]");
        if (scheduledFuture != null) {
            long delay = scheduledFuture.getDelay(TimeUnit.MILLISECONDS);
            if (delay > 0) {
                return strQ + ", remaining delay=[" + delay + " ms]";
            }
        }
        return strQ;
    }

    /* JADX WARN: Code duplicated, block: B:50:0x00a7  */
    /* JADX WARN: Code duplicated, block: B:52:0x00ab  */
    /* JADX WARN: Code duplicated, block: B:53:0x00ad  */
    /* JADX WARN: Code duplicated, block: B:58:0x00ba  */
    /* JADX WARN: Code duplicated, block: B:60:0x00c0 A[EDGE_INSN: B:60:0x00c0->B:37:0x0080 BREAK  A[LOOP:0: B:21:0x0041->B:44:0x0094]] */
    /* JADX WARN: Code duplicated, block: B:63:0x00cd  */
    /* JADX WARN: Code duplicated, block: B:65:0x00ff  */
    /* JADX WARN: Code duplicated, block: B:67:0x0115  */
    /* JADX WARN: Code duplicated, block: B:69:0x0119  */
    /* JADX WARN: Code duplicated, block: B:72:0x0120  */
    /* JADX WARN: Code duplicated, block: B:74:0x0134  */
    /* JADX WARN: Code duplicated, block: B:77:0x0140  */
    /* JADX WARN: Code duplicated, block: B:81:0x015d  */
    /* JADX WARN: Code duplicated, block: B:83:0x0169  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:60:0x00c0 -> B:37:0x0080). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions stack size limit reached
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    @Override // java.util.concurrent.Future
    public final java.lang.Object get(long r20, java.util.concurrent.TimeUnit r22) {
        /*
            Method dump skipped, instruction units count: 379
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.r43.get(long, java.util.concurrent.TimeUnit):java.lang.Object");
    }

    public final void h(StringBuilder sb) {
        Object obj;
        boolean z = false;
        while (true) {
            try {
                try {
                    obj = get();
                    break;
                } catch (CancellationException unused) {
                    sb.append("CANCELLED");
                    return;
                } catch (ExecutionException e) {
                    sb.append("FAILURE, cause=[");
                    sb.append(e.getCause());
                    sb.append("]");
                    return;
                } catch (Exception e2) {
                    sb.append("UNKNOWN, cause=[");
                    sb.append(e2.getClass());
                    sb.append(" thrown from get()]");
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
        if (obj == null) {
            sb.append("null");
        } else if (obj == this) {
            sb.append("this future");
        } else {
            sb.append(obj.getClass().getName());
            sb.append("@");
            sb.append(Integer.toHexString(System.identityHashCode(obj)));
        }
        sb.append("]");
    }

    @Override // java.util.concurrent.Future
    public final boolean isCancelled() {
        return this.a instanceof a13;
    }

    @Override // java.util.concurrent.Future
    public final boolean isDone() {
        Object obj = this.a;
        return (obj != null) & f(obj);
    }

    public final String toString() {
        String strConcat;
        StringBuilder sb = new StringBuilder();
        if (getClass().getName().startsWith("com.google.common.util.concurrent.")) {
            sb.append(getClass().getSimpleName());
        } else {
            sb.append(getClass().getName());
        }
        sb.append('@');
        sb.append(Integer.toHexString(System.identityHashCode(this)));
        sb.append("[status=");
        if (this.a instanceof a13) {
            sb.append("CANCELLED");
        } else if (isDone()) {
            h(sb);
        } else {
            int length = sb.length();
            sb.append("PENDING");
            Object obj = this.a;
            if (obj instanceof b13) {
                sb.append(", setFuture=[");
                t33 t33Var = ((b13) obj).b;
                try {
                    if (t33Var == this) {
                        sb.append("this future");
                    } else {
                        sb.append(t33Var);
                    }
                } catch (Throwable th) {
                    if ((th instanceof Error) && !(th instanceof StackOverflowError)) {
                        throw th;
                    }
                    sb.append("Exception thrown from implementation: ");
                    sb.append(th.getClass());
                }
                sb.append("]");
            } else {
                try {
                    strConcat = e();
                    if (strConcat == null || strConcat.isEmpty()) {
                        strConcat = null;
                    }
                } catch (Throwable th2) {
                    if ((th2 instanceof Error) && !(th2 instanceof StackOverflowError)) {
                        throw th2;
                    }
                    strConcat = "Exception thrown from implementation: ".concat(String.valueOf(th2.getClass()));
                }
                if (strConcat != null) {
                    sb.append(", info=[");
                    sb.append(strConcat);
                    sb.append("]");
                }
            }
            if (isDone()) {
                sb.delete(length, sb.length());
                h(sb);
            }
        }
        sb.append("]");
        return sb.toString();
    }

    @Override // java.util.concurrent.Future
    public final Object get() throws InterruptedException {
        Object obj;
        m13 m13Var = m13.c;
        if (!Thread.interrupted()) {
            Object obj2 = this.a;
            if ((obj2 != null) & f(obj2)) {
                return d(obj2);
            }
            m13 m13Var2 = this.c;
            if (m13Var2 != m13Var) {
                m13 m13Var3 = new m13();
                do {
                    pw2 pw2Var = p13.g;
                    pw2Var.v(m13Var3, m13Var2);
                    if (pw2Var.A(this, m13Var2, m13Var3)) {
                        do {
                            LockSupport.park(this);
                            if (!Thread.interrupted()) {
                                obj = this.a;
                            } else {
                                b(m13Var3);
                                throw new InterruptedException();
                            }
                        } while (!((obj != null) & f(obj)));
                        return d(obj);
                    }
                    m13Var2 = this.c;
                } while (m13Var2 != m13Var);
            }
            Object obj3 = this.a;
            Objects.requireNonNull(obj3);
            return d(obj3);
        }
        throw new InterruptedException();
    }
}
