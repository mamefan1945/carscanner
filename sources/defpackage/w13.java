package defpackage;

import java.util.concurrent.atomic.AtomicBoolean;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w13 {
    public static final zm2 k = new zm2("ExtractorLooper");
    public final u43 a;
    public final s03 b;
    public final l93 c;
    public final k63 d;
    public final f73 e;
    public final g83 f;
    public final t83 g;
    public final q23 h;
    public final e53 i;
    public final AtomicBoolean j = new AtomicBoolean(false);

    public w13(u43 u43Var, q23 q23Var, s03 s03Var, l93 l93Var, k63 k63Var, f73 f73Var, g83 g83Var, t83 t83Var, e53 e53Var) {
        this.a = u43Var;
        this.h = q23Var;
        this.b = s03Var;
        this.c = l93Var;
        this.d = k63Var;
        this.e = f73Var;
        this.f = g83Var;
        this.g = t83Var;
        this.i = e53Var;
    }

    public final void a(int i, Exception exc) {
        u43 u43Var = this.a;
        try {
            ReentrantLock reentrantLock = u43Var.e;
            try {
                reentrantLock.lock();
                u43Var.b(i).c.d = 5;
                reentrantLock.unlock();
                u43Var.c(new u23(u43Var, i));
            } catch (Throwable th) {
                reentrantLock.unlock();
                throw th;
            }
        } catch (t13 unused) {
            k.b("Error during error handling: %s", exc.getMessage());
        }
    }
}
