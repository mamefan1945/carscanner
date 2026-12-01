package defpackage;

import java.util.Locale;
import java.util.concurrent.CancellationException;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.Executor;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;
import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import java.util.concurrent.locks.LockSupport;
import java.util.logging.Level;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class pi3 implements t33 {
    public static final boolean d = Boolean.parseBoolean(System.getProperty("guava.concurrent.generate_cancellation_cause", "false"));
    public static final Logger e = Logger.getLogger(pi3.class.getName());
    public static final wm3 f;
    public static final Object g;
    public static final /* synthetic */ int zzf = 0;
    public volatile Object a;
    public volatile ed3 b;
    public volatile nh3 c;

    static {
        wm3 tg3Var;
        try {
            tg3Var = new hf3(AtomicReferenceFieldUpdater.newUpdater(nh3.class, Thread.class, "a"), AtomicReferenceFieldUpdater.newUpdater(nh3.class, nh3.class, "b"), AtomicReferenceFieldUpdater.newUpdater(pi3.class, nh3.class, "c"), AtomicReferenceFieldUpdater.newUpdater(pi3.class, ed3.class, "b"), AtomicReferenceFieldUpdater.newUpdater(pi3.class, Object.class, "a"));
            th = null;
        } catch (Throwable th) {
            th = th;
            tg3Var = new tg3();
        }
        Throwable th2 = th;
        f = tg3Var;
        if (th2 != null) {
            e.logp(Level.SEVERE, "com.android.billingclient.util.concurrent.AbstractResolvableFuture", "<clinit>", "SafeAtomicHelper is broken!", th2);
        }
        g = new Object();
    }

    public static void c(pi3 pi3Var) {
        nh3 nh3Var;
        wm3 wm3Var;
        ed3 ed3Var;
        ed3 ed3Var2;
        ed3 ed3Var3;
        do {
            nh3Var = pi3Var.c;
            wm3Var = f;
        } while (!wm3Var.u(pi3Var, nh3Var, nh3.c));
        while (true) {
            ed3Var = null;
            if (nh3Var == null) {
                break;
            }
            Thread thread = nh3Var.a;
            if (thread != null) {
                nh3Var.a = null;
                LockSupport.unpark(thread);
            }
            nh3Var = nh3Var.b;
        }
        do {
            ed3Var2 = pi3Var.b;
        } while (!wm3Var.r(pi3Var, ed3Var2, ed3.d));
        while (true) {
            ed3Var3 = ed3Var;
            ed3Var = ed3Var2;
            if (ed3Var == null) {
                break;
            }
            ed3Var2 = ed3Var.c;
            ed3Var.c = ed3Var3;
        }
        while (ed3Var3 != null) {
            Runnable runnable = ed3Var3.a;
            ed3 ed3Var4 = ed3Var3.c;
            e(runnable, ed3Var3.b);
            ed3Var3 = ed3Var4;
        }
    }

    public static void e(Runnable runnable, Executor executor) {
        try {
            executor.execute(runnable);
        } catch (RuntimeException e2) {
            e.logp(Level.SEVERE, "com.android.billingclient.util.concurrent.AbstractResolvableFuture", "executeListener", "RuntimeException while executing runnable " + String.valueOf(runnable) + " with executor " + String.valueOf(executor), (Throwable) e2);
        }
    }

    public static final Object g(Object obj) throws ExecutionException {
        if (obj instanceof n73) {
            Throwable th = ((n73) obj).a;
            CancellationException cancellationException = new CancellationException("Task was cancelled.");
            cancellationException.initCause(th);
            throw cancellationException;
        }
        if (obj instanceof yb3) {
            throw new ExecutionException(((yb3) obj).a);
        }
        if (obj == g) {
            return null;
        }
        return obj;
    }

    @Override // defpackage.t33
    public final void a(Runnable runnable, Executor executor) {
        executor.getClass();
        ed3 ed3Var = this.b;
        ed3 ed3Var2 = ed3.d;
        if (ed3Var != ed3Var2) {
            ed3 ed3Var3 = new ed3(runnable, executor);
            do {
                ed3Var3.c = ed3Var;
                if (f.r(this, ed3Var, ed3Var3)) {
                    return;
                } else {
                    ed3Var = this.b;
                }
            } while (ed3Var != ed3Var2);
        }
        e(runnable, executor);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public String b() {
        if (!(this instanceof ScheduledFuture)) {
            return null;
        }
        return "remaining delay=[" + ((ScheduledFuture) this).getDelay(TimeUnit.MILLISECONDS) + " ms]";
    }

    @Override // java.util.concurrent.Future
    public final boolean cancel(boolean z) {
        n73 n73Var;
        Object obj = this.a;
        if (obj != null) {
            return false;
        }
        if (d) {
            n73Var = new n73(new CancellationException("Future.cancel() was called."));
        } else {
            n73Var = z ? n73.b : n73.c;
        }
        if (!f.t(this, obj, n73Var)) {
            return false;
        }
        c(this);
        return true;
    }

    public final void d(StringBuilder sb) {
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
        sb.append(obj == this ? "this future" : String.valueOf(obj));
        sb.append("]");
    }

    public final void f(nh3 nh3Var) {
        nh3Var.a = null;
        while (true) {
            nh3 nh3Var2 = this.c;
            if (nh3Var2 != nh3.c) {
                nh3 nh3Var3 = null;
                while (nh3Var2 != null) {
                    nh3 nh3Var4 = nh3Var2.b;
                    if (nh3Var2.a != null) {
                        nh3Var3 = nh3Var2;
                    } else if (nh3Var3 != null) {
                        nh3Var3.b = nh3Var4;
                        if (nh3Var3.a == null) {
                        }
                    } else if (!f.u(this, nh3Var2, nh3Var4)) {
                    }
                    nh3Var2 = nh3Var4;
                }
                return;
            }
            return;
        }
    }

    @Override // java.util.concurrent.Future
    public final Object get(long j, TimeUnit timeUnit) throws InterruptedException, TimeoutException {
        long nanos = timeUnit.toNanos(j);
        if (Thread.interrupted()) {
            throw new InterruptedException();
        }
        Object obj = this.a;
        if (obj != null) {
            return g(obj);
        }
        long jNanoTime = nanos > 0 ? System.nanoTime() + nanos : 0L;
        if (nanos >= 1000) {
            nh3 nh3Var = this.c;
            nh3 nh3Var2 = nh3.c;
            if (nh3Var != nh3Var2) {
                nh3 nh3Var3 = new nh3();
                while (true) {
                    wm3 wm3Var = f;
                    wm3Var.o(nh3Var3, nh3Var);
                    if (wm3Var.u(this, nh3Var, nh3Var3)) {
                        do {
                            LockSupport.parkNanos(this, nanos);
                            if (Thread.interrupted()) {
                                f(nh3Var3);
                                throw new InterruptedException();
                            }
                            Object obj2 = this.a;
                            if (obj2 != null) {
                                return g(obj2);
                            }
                            nanos = jNanoTime - System.nanoTime();
                        } while (nanos >= 1000);
                        f(nh3Var3);
                        break;
                    }
                    nh3Var = this.c;
                    if (nh3Var == nh3Var2) {
                    }
                }
            }
            return g(this.a);
        }
        while (nanos > 0) {
            Object obj3 = this.a;
            if (obj3 != null) {
                return g(obj3);
            }
            if (Thread.interrupted()) {
                throw new InterruptedException();
            }
            nanos = jNanoTime - System.nanoTime();
        }
        String string = toString();
        String string2 = timeUnit.toString();
        Locale locale = Locale.ROOT;
        String lowerCase = string2.toLowerCase(locale);
        String strConcat = "Waited " + j + " " + timeUnit.toString().toLowerCase(locale);
        if (nanos + 1000 < 0) {
            String strConcat2 = strConcat.concat(" (plus ");
            long j2 = -nanos;
            long jConvert = timeUnit.convert(j2, TimeUnit.NANOSECONDS);
            long nanos2 = j2 - timeUnit.toNanos(jConvert);
            boolean z = true;
            if (jConvert != 0 && nanos2 <= 1000) {
                z = false;
            }
            if (jConvert > 0) {
                String strConcat3 = strConcat2 + jConvert + " " + lowerCase;
                if (z) {
                    strConcat3 = strConcat3.concat(",");
                }
                strConcat2 = strConcat3.concat(" ");
            }
            if (z) {
                strConcat2 = strConcat2 + nanos2 + " nanoseconds ";
            }
            strConcat = strConcat2.concat("delay)");
        }
        if (isDone()) {
            throw new TimeoutException(strConcat.concat(" but future completed as timeout expired"));
        }
        throw new TimeoutException(b2.q(strConcat, " for ", string));
    }

    @Override // java.util.concurrent.Future
    public final boolean isCancelled() {
        return this.a instanceof n73;
    }

    @Override // java.util.concurrent.Future
    public final boolean isDone() {
        return this.a != null;
    }

    public final String toString() {
        String strConcat;
        StringBuilder sb = new StringBuilder();
        sb.append(super.toString());
        sb.append("[status=");
        if (this.a instanceof n73) {
            sb.append("CANCELLED");
        } else if (isDone()) {
            d(sb);
        } else {
            try {
                strConcat = b();
            } catch (RuntimeException e2) {
                strConcat = "Exception thrown from implementation: ".concat(String.valueOf(e2.getClass()));
            }
            if (strConcat != null && !strConcat.isEmpty()) {
                sb.append("PENDING, info=[");
                sb.append(strConcat);
                sb.append("]");
            } else if (isDone()) {
                d(sb);
            } else {
                sb.append("PENDING");
            }
        }
        sb.append("]");
        return sb.toString();
    }

    @Override // java.util.concurrent.Future
    public final Object get() throws InterruptedException {
        Object obj;
        if (!Thread.interrupted()) {
            Object obj2 = this.a;
            if (obj2 != null) {
                return g(obj2);
            }
            nh3 nh3Var = this.c;
            nh3 nh3Var2 = nh3.c;
            if (nh3Var != nh3Var2) {
                nh3 nh3Var3 = new nh3();
                do {
                    wm3 wm3Var = f;
                    wm3Var.o(nh3Var3, nh3Var);
                    if (wm3Var.u(this, nh3Var, nh3Var3)) {
                        do {
                            LockSupport.park(this);
                            if (!Thread.interrupted()) {
                                obj = this.a;
                            } else {
                                f(nh3Var3);
                                throw new InterruptedException();
                            }
                        } while (obj == null);
                        return g(obj);
                    }
                    nh3Var = this.c;
                } while (nh3Var != nh3Var2);
            }
            return g(this.a);
        }
        throw new InterruptedException();
    }
}
