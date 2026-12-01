package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class p60 implements Runnable, Comparable, b00 {
    private volatile Object _heap;
    public int a = -1;
    public long nanoTime;

    public p60(long j) {
        this.nanoTime = j;
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        long j = this.nanoTime - ((p60) obj).nanoTime;
        if (j > 0) {
            return 1;
        }
        return j < 0 ? -1 : 0;
    }

    @Override // defpackage.b00
    public final void e() {
        synchronized (this) {
            try {
                Object obj = this._heap;
                i02 i02Var = d72.a;
                if (obj == i02Var) {
                    return;
                }
                q60 q60Var = obj instanceof q60 ? (q60) obj : null;
                if (q60Var != null) {
                    q60Var.c(this);
                }
                this._heap = i02Var;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final f22 g() {
        Object obj = this._heap;
        if (obj instanceof f22) {
            return (f22) obj;
        }
        return null;
    }

    public final int h(long j, q60 q60Var, r60 r60Var) {
        synchronized (this) {
            if (this._heap == d72.a) {
                return 2;
            }
            synchronized (q60Var) {
                try {
                    p60[] p60VarArr = q60Var.a;
                    p60 p60Var = p60VarArr != null ? p60VarArr[0] : null;
                    int i = r60.i;
                    if (qb.a.getIntVolatile(r60Var, r60.g) == 1) {
                        return 1;
                    }
                    if (p60Var == null) {
                        q60Var.timeNow = j;
                    } else {
                        long j2 = p60Var.nanoTime;
                        if (j2 - j < 0) {
                            j = j2;
                        }
                        long j3 = q60Var.timeNow;
                        if (j - j3 > 0) {
                            q60Var.timeNow = j;
                        } else {
                            j = j3;
                        }
                    }
                    if (this.nanoTime - j < 0) {
                        this.nanoTime = j;
                    }
                    q60Var.a(this);
                    return 0;
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
    }

    public final void i(q60 q60Var) {
        if (this._heap != d72.a) {
            this._heap = q60Var;
        } else {
            jj1.h("Failed requirement.");
        }
    }

    public String toString() {
        return "Delayed[nanos=" + this.nanoTime + ']';
    }
}
