package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class f22 {
    public static final /* synthetic */ long b = qb.a.objectFieldOffset(f22.class.getDeclaredField("_size$volatile"));
    private volatile /* synthetic */ int _size$volatile;
    public p60[] a;

    public final void a(p60 p60Var) {
        p60Var.i((q60) this);
        p60[] p60VarArr = this.a;
        if (p60VarArr == null) {
            p60VarArr = new p60[4];
            this.a = p60VarArr;
        } else if (b() >= p60VarArr.length) {
            p60VarArr = (p60[]) Arrays.copyOf(p60VarArr, b() * 2);
            this.a = p60VarArr;
        }
        int iB = b();
        qb.a.putIntVolatile(this, b, iB + 1);
        p60VarArr[iB] = p60Var;
        p60Var.a = iB;
        e(iB);
    }

    public final int b() {
        return qb.a.getIntVolatile(this, b);
    }

    public final void c(p60 p60Var) {
        synchronized (this) {
            if (p60Var.g() != null) {
                d(p60Var.a);
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:12:0x0047  */
    /* JADX WARN: Code duplicated, block: B:14:0x0054  */
    /* JADX WARN: Code duplicated, block: B:17:0x0065  */
    /* JADX WARN: Code duplicated, block: B:21:0x0077 A[LOOP:0: B:9:0x003c->B:21:0x0077, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:24:0x007c A[EDGE_INSN: B:24:0x007c->B:22:0x007c BREAK  A[LOOP:0: B:9:0x003c->B:21:0x0077], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:25:0x007c A[EDGE_INSN: B:25:0x007c->B:22:0x007c BREAK  A[LOOP:0: B:9:0x003c->B:21:0x0077], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:26:? A[SYNTHETIC] */
    public final p60 d(int i) {
        int i2;
        int i3;
        Object[] objArr;
        int i4;
        Comparable comparable;
        Comparable comparable2;
        Comparable comparable3;
        Object obj;
        Object[] objArr2 = this.a;
        objArr2.getClass();
        qb.a.putIntVolatile(this, b, b() - 1);
        if (i < b()) {
            f(i, b());
            int i5 = (i - 1) / 2;
            if (i > 0) {
                p60 p60Var = objArr2[i];
                p60Var.getClass();
                Object obj2 = objArr2[i5];
                obj2.getClass();
                if (p60Var.compareTo(obj2) < 0) {
                    f(i, i5);
                    e(i5);
                } else {
                    while (true) {
                        i2 = i * 2;
                        i3 = i2 + 1;
                        if (i3 >= b()) {
                            break;
                        }
                        objArr = this.a;
                        objArr.getClass();
                        i4 = i2 + 2;
                        if (i4 < b()) {
                            comparable3 = objArr[i4];
                            comparable3.getClass();
                            obj = objArr[i3];
                            obj.getClass();
                            if (comparable3.compareTo(obj) >= 0) {
                                i4 = i3;
                            }
                        } else {
                            i4 = i3;
                        }
                        comparable = objArr[i];
                        comparable.getClass();
                        comparable2 = objArr[i4];
                        comparable2.getClass();
                        if (comparable.compareTo(comparable2) <= 0) {
                            break;
                        }
                        f(i, i4);
                        i = i4;
                    }
                }
            } else {
                while (true) {
                    i2 = i * 2;
                    i3 = i2 + 1;
                    if (i3 >= b()) {
                        break;
                        break;
                    }
                    objArr = this.a;
                    objArr.getClass();
                    i4 = i2 + 2;
                    if (i4 < b()) {
                        comparable3 = objArr[i4];
                        comparable3.getClass();
                        obj = objArr[i3];
                        obj.getClass();
                        if (comparable3.compareTo(obj) >= 0) {
                            i4 = i3;
                        }
                    } else {
                        i4 = i3;
                    }
                    comparable = objArr[i];
                    comparable.getClass();
                    comparable2 = objArr[i4];
                    comparable2.getClass();
                    if (comparable.compareTo(comparable2) <= 0) {
                        break;
                        break;
                    }
                    f(i, i4);
                    i = i4;
                }
            }
        }
        p60 p60Var2 = objArr2[b()];
        p60Var2.getClass();
        p60Var2.i(null);
        p60Var2.a = -1;
        objArr2[b()] = null;
        return p60Var2;
    }

    public final void e(int i) {
        while (i > 0) {
            p60[] p60VarArr = this.a;
            p60VarArr.getClass();
            int i2 = (i - 1) / 2;
            p60 p60Var = p60VarArr[i2];
            p60Var.getClass();
            p60 p60Var2 = p60VarArr[i];
            p60Var2.getClass();
            if (p60Var.compareTo(p60Var2) <= 0) {
                return;
            }
            f(i, i2);
            i = i2;
        }
    }

    public final void f(int i, int i2) {
        p60[] p60VarArr = this.a;
        p60VarArr.getClass();
        p60 p60Var = p60VarArr[i2];
        p60Var.getClass();
        p60 p60Var2 = p60VarArr[i];
        p60Var2.getClass();
        p60VarArr[i] = p60Var;
        p60VarArr[i2] = p60Var2;
        p60Var.a = i;
        p60Var2.a = i2;
    }
}
