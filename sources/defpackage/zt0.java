package defpackage;

import java.util.concurrent.atomic.AtomicReferenceArray;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class zt0 {
    public static final int ADD_CLOSED = 2;
    public static final int ADD_FROZEN = 1;
    public static final int ADD_SUCCESS = 0;
    public static final int CAPACITY_BITS = 30;
    public static final long CLOSED_MASK = 2305843009213693952L;
    public static final int CLOSED_SHIFT = 61;
    public static final xt0 Companion = new xt0();
    public static final long FROZEN_MASK = 1152921504606846976L;
    public static final int FROZEN_SHIFT = 60;
    public static final long HEAD_MASK = 1073741823;
    public static final int HEAD_SHIFT = 0;
    public static final int INITIAL_CAPACITY = 8;
    public static final int MAX_CAPACITY_MASK = 1073741823;
    public static final int MIN_ADD_SPIN_CAPACITY = 1024;
    public static final i02 REMOVE_FROZEN;
    public static final long TAIL_MASK = 1152921503533105152L;
    public static final int TAIL_SHIFT = 30;
    public static final /* synthetic */ long e;
    public static final /* synthetic */ long f;
    private volatile /* synthetic */ Object _next$volatile;
    private volatile /* synthetic */ long _state$volatile;
    public final int a;
    public final boolean b;
    public final int c;
    public final /* synthetic */ AtomicReferenceArray d;

    static {
        Unsafe unsafe = qb.a;
        e = unsafe.objectFieldOffset(zt0.class.getDeclaredField("_next$volatile"));
        f = unsafe.objectFieldOffset(zt0.class.getDeclaredField("_state$volatile"));
        REMOVE_FROZEN = new i02("REMOVE_FROZEN");
    }

    public zt0(int i, boolean z) {
        this.a = i;
        this.b = z;
        int i2 = i - 1;
        this.c = i2;
        this.d = new AtomicReferenceArray(i);
        if (i2 > 1073741823) {
            my1.k("Check failed.");
            throw null;
        }
        if ((i & i2) == 0) {
            return;
        }
        my1.k("Check failed.");
        throw null;
    }

    public final int a(Object obj) {
        zt0 zt0Var = this;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = f;
            long longVolatile = unsafe.getLongVolatile(zt0Var, j);
            if ((3458764513820540928L & longVolatile) != 0) {
                Companion.getClass();
                return (CLOSED_MASK & longVolatile) != 0 ? 2 : 1;
            }
            int i = (int) (HEAD_MASK & longVolatile);
            int i2 = (int) ((TAIL_MASK & longVolatile) >> 30);
            int i3 = zt0Var.c;
            if (((i2 + 2) & i3) == (i & i3)) {
                return 1;
            }
            boolean z = zt0Var.b;
            AtomicReferenceArray atomicReferenceArray = zt0Var.d;
            if (z || atomicReferenceArray.get(i2 & i3) == null) {
                int i4 = (i2 + 1) & MAX_CAPACITY_MASK;
                Companion.getClass();
                if (unsafe.compareAndSwapLong(zt0Var, f, longVolatile, ((-1152921503533105153L) & longVolatile) | (((long) i4) << 30))) {
                    atomicReferenceArray.set(i2 & i3, obj);
                    zt0 zt0VarC = this;
                    while ((qb.a.getLongVolatile(zt0VarC, j) & FROZEN_MASK) != 0) {
                        zt0VarC = zt0VarC.c();
                        AtomicReferenceArray atomicReferenceArray2 = zt0VarC.d;
                        int i5 = zt0VarC.c & i2;
                        Object obj2 = atomicReferenceArray2.get(i5);
                        if ((obj2 instanceof yt0) && ((yt0) obj2).index == i2) {
                            atomicReferenceArray2.set(i5, obj);
                        } else {
                            zt0VarC = null;
                        }
                        if (zt0VarC == null) {
                            return 0;
                        }
                    }
                    return 0;
                }
                zt0Var = this;
            } else {
                int i6 = zt0Var.a;
                if (i6 < 1024 || ((i2 - i) & MAX_CAPACITY_MASK) > (i6 >> 1)) {
                    return 1;
                }
            }
        }
    }

    public final boolean b() {
        while (true) {
            long longVolatile = qb.a.getLongVolatile(this, f);
            if ((longVolatile & CLOSED_MASK) != 0) {
                return true;
            }
            if ((FROZEN_MASK & longVolatile) != 0) {
                return false;
            }
            zt0 zt0Var = this;
            if (qb.a.compareAndSwapLong(zt0Var, f, longVolatile, longVolatile | CLOSED_MASK)) {
                return true;
            }
            this = zt0Var;
        }
    }

    public final zt0 c() {
        Unsafe unsafe;
        long j;
        long longVolatile;
        long j2;
        Unsafe unsafe2;
        do {
            unsafe = qb.a;
            j = f;
            longVolatile = unsafe.getLongVolatile(this, j);
            if ((longVolatile & FROZEN_MASK) != 0) {
                j2 = longVolatile;
                break;
            }
            j2 = FROZEN_MASK | longVolatile;
        } while (!unsafe.compareAndSwapLong(this, j, longVolatile, j2));
        while (true) {
            Unsafe unsafe3 = qb.a;
            long j3 = e;
            zt0 zt0Var = (zt0) unsafe3.getObjectVolatile(this, j3);
            if (zt0Var != null) {
                return zt0Var;
            }
            zt0 zt0Var2 = new zt0(this.a * 2, this.b);
            int i = (int) (HEAD_MASK & j2);
            int i2 = (int) ((TAIL_MASK & j2) >> 30);
            while (true) {
                int i3 = this.c;
                int i4 = i & i3;
                if (i4 == (i3 & i2)) {
                    break;
                }
                Object yt0Var = this.d.get(i4);
                if (yt0Var == null) {
                    yt0Var = new yt0(i);
                }
                zt0Var2.d.set(zt0Var2.c & i, yt0Var);
                i++;
            }
            Companion.getClass();
            qb.a.putLongVolatile(zt0Var2, f, j2 & (-1152921504606846977L));
            do {
                unsafe2 = qb.a;
                if (unsafe2.compareAndSwapObject(this, e, (Object) null, zt0Var2)) {
                    break;
                }
            } while (unsafe2.getObjectVolatile(this, j3) == null);
        }
    }

    public final Object d() {
        zt0 zt0VarC = this;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = f;
            long longVolatile = unsafe.getLongVolatile(zt0VarC, j);
            if ((longVolatile & FROZEN_MASK) != 0) {
                return REMOVE_FROZEN;
            }
            int i = (int) (longVolatile & HEAD_MASK);
            int i2 = (int) ((TAIL_MASK & longVolatile) >> 30);
            int i3 = zt0VarC.c;
            int i4 = i2 & i3;
            int i5 = i3 & i;
            if (i4 != i5) {
                AtomicReferenceArray atomicReferenceArray = zt0VarC.d;
                Object obj = atomicReferenceArray.get(i5);
                boolean z = zt0VarC.b;
                if (obj == null) {
                    if (z) {
                    }
                } else if (!(obj instanceof yt0)) {
                    int i6 = (i + 1) & MAX_CAPACITY_MASK;
                    Companion.getClass();
                    long j2 = i6;
                    if (unsafe.compareAndSwapLong(zt0VarC, j, longVolatile, (longVolatile & (-1073741824)) | j2)) {
                        atomicReferenceArray.set(i5, null);
                        return obj;
                    }
                    zt0VarC = this;
                    if (z) {
                        while (true) {
                            Unsafe unsafe2 = qb.a;
                            long j3 = f;
                            long longVolatile2 = unsafe2.getLongVolatile(zt0VarC, j3);
                            int i7 = (int) (longVolatile2 & HEAD_MASK);
                            if ((longVolatile2 & FROZEN_MASK) != 0) {
                                zt0VarC = zt0VarC.c();
                            } else {
                                Companion.getClass();
                                if (unsafe2.compareAndSwapLong(zt0VarC, j3, longVolatile2, (longVolatile2 & (-1073741824)) | j2)) {
                                    zt0VarC.d.set(zt0VarC.c & i7, null);
                                    zt0VarC = null;
                                } else {
                                    continue;
                                }
                            }
                            if (zt0VarC == null) {
                                return obj;
                            }
                        }
                    }
                }
            }
            return null;
        }
    }
}
