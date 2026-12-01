package defpackage;

import java.util.HashMap;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u43 {
    public static final zm2 f = new zm2("ExtractorSessionStoreView");
    public final iu2 a;
    public final q23 b;
    public final j23 c;
    public final HashMap d = new HashMap();
    public final ReentrantLock e = new ReentrantLock();

    public u43(iu2 iu2Var, q23 q23Var, j23 j23Var) {
        this.a = iu2Var;
        this.b = q23Var;
        this.c = j23Var;
    }

    public final void a() {
        this.e.unlock();
    }

    public final n43 b(int i) {
        Integer numValueOf = Integer.valueOf(i);
        n43 n43Var = (n43) this.d.get(numValueOf);
        if (n43Var != null) {
            return n43Var;
        }
        throw new t13(String.format("Could not find session %d while trying to get it", numValueOf), i);
    }

    public final Object c(s43 s43Var) {
        ReentrantLock reentrantLock = this.e;
        try {
            reentrantLock.lock();
            return s43Var.a();
        } finally {
            reentrantLock.unlock();
        }
    }
}
