package defpackage;

import java.util.concurrent.atomic.AtomicIntegerFieldUpdater;
import kotlin.coroutines.CoroutineContext;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class js1 extends oq implements e71 {
    public static final /* synthetic */ AtomicIntegerFieldUpdater d = AtomicIntegerFieldUpdater.newUpdater(js1.class, "cleanedAndPointers$volatile");
    public static final /* synthetic */ long e = qb.a.objectFieldOffset(js1.class.getDeclaredField("cleanedAndPointers$volatile"));
    private volatile /* synthetic */ int cleanedAndPointers$volatile;
    public final long id;

    public js1(long j, js1 js1Var, int i) {
        super(js1Var);
        this.id = j;
        this.cleanedAndPointers$volatile = i << 16;
    }

    @Override // defpackage.oq
    public final boolean d() {
        return qb.a.getIntVolatile(this, e) == g() && c() != null;
    }

    public final boolean f() {
        return d.addAndGet(this, oz1.CATEGORY_MASK) == g() && c() != null;
    }

    public abstract int g();

    public abstract void h(int i, CoroutineContext coroutineContext);

    public final void i() {
        if (d.incrementAndGet(this) == g()) {
            e();
        }
    }

    public final boolean j() {
        while (true) {
            Unsafe unsafe = qb.a;
            long j = e;
            int intVolatile = unsafe.getIntVolatile(this, j);
            if (intVolatile == this.g() && this.c() != null) {
                return false;
            }
            js1 js1Var = this;
            if (unsafe.compareAndSwapInt(js1Var, j, intVolatile, intVolatile + 65536)) {
                return true;
            }
            this = js1Var;
        }
    }
}
