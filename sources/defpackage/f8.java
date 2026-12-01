package defpackage;

import java.util.ArrayDeque;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f8 implements Executor {
    public final /* synthetic */ byte a;
    public final ArrayDeque b;
    public Runnable c;
    public final Object d;
    public final Executor e;

    public f8(Executor executor) {
        this.a = (byte) 1;
        executor.getClass();
        this.e = executor;
        this.b = new ArrayDeque();
        this.d = new Object();
    }

    private final void a(Runnable runnable) {
        synchronized (this.d) {
            try {
                this.b.add(new e8((Object) this, (Object) runnable, (byte) 0));
                if (this.c == null) {
                    b();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    private final void c() {
        synchronized (this.d) {
            try {
                Runnable runnable = (Runnable) this.b.poll();
                this.c = runnable;
                if (runnable != null) {
                    ((g8) this.e).execute(runnable);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void b() {
        switch (this.a) {
            case 0:
                c();
                return;
            default:
                synchronized (this.d) {
                    Object objPoll = this.b.poll();
                    Runnable runnable = (Runnable) objPoll;
                    this.c = runnable;
                    if (objPoll != null) {
                        this.e.execute(runnable);
                    }
                    break;
                }
                return;
        }
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        switch (this.a) {
            case 0:
                a(runnable);
                return;
            default:
                runnable.getClass();
                synchronized (this.d) {
                    this.b.offer(new e8(runnable, this));
                    if (this.c == null) {
                        b();
                    }
                    break;
                }
                return;
        }
    }

    public f8(g8 g8Var) {
        this.a = (byte) 0;
        this.d = new Object();
        this.b = new ArrayDeque();
        this.e = g8Var;
    }
}
